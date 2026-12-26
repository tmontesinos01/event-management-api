using System.Security.Claims;
using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventManagement.API.DTOs;
using EventManagement.API.Services;
using EventManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.RateLimiting;

namespace EventManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Autenticación obligatoria
public class EventosController : ControllerBase
{
    private readonly IEventoService _eventoService;
    private readonly IEventoVoteService _eventoVoteService;

    public EventosController(IEventoService eventoService, IEventoVoteService eventoVoteService)
    {
        _eventoService = eventoService;
        _eventoVoteService = eventoVoteService;
    }

    [HttpGet("obtener-todos")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var eventos = await _eventoService.GetAllAsync();
        return Ok(eventos);
    }

    [HttpGet("obtener-dislike")]
    [Authorize(Roles = "Admin")] // Ejemplo: Solo admins pueden ver los más odiados para moderación
    public async Task<IActionResult> GetByDislikes()
    {
        var eventos = await _eventoService.GetByDislikesAsync();
        return Ok(eventos);
    }

    [HttpGet("obtener/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var evento = await _eventoService.GetByIdAsync(id);
        if (evento == null) return NotFound(new { Message = "Evento no encontrado." });

        return Ok(evento);
    }

    [HttpGet("obtener-por-usuario/{idUsuario}")]
    public async Task<IActionResult> GetByUser(int idUsuario)
    {
        var eventos = await _eventoService.GetByCreatorAsync(idUsuario);
        return Ok(eventos);
    }

    [HttpDelete("{id}/media")]
    public async Task<IActionResult> RemoveMedia(
        int id,
        [FromQuery] string url,
        [FromServices] IFileStorageService fileStorageService,
        [FromServices] ILogger<EventosController> logger)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();

        var storedUrl = await _eventoService.RemoveMediaAsync(id, url, actorId, User.IsInRole("Admin"));
        var objectName = Uri.UnescapeDataString(storedUrl[(storedUrl.LastIndexOf('/') + 1)..]);
        try
        {
            await fileStorageService.DeleteFileAsync(objectName, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning("Media file cleanup failed with {ExceptionType}; object {ObjectName}",
                ex.GetType().Name, objectName);
        }

        return Ok(new { Message = "Archivo eliminado con éxito." });
    }

    [HttpPost("crear")]
    public async Task<IActionResult> Create([FromBody] EventoCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();
        var result = await _eventoService.CreateAsync(dto, actorId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("actualizar/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EventoUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();
        var result = await _eventoService.UpdateAsync(id, dto, actorId, User.IsInRole("Admin"));
        return Ok(result);
    }

    [HttpDelete("eliminar/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();

        var result = await _eventoService.DeleteAsync(id, actorId, User.IsInRole("Admin"));
        if (!result) return NotFound(new { Message = "Evento no encontrado." });

        return Ok(new { Message = "Evento eliminado con éxito." });
    }

    [HttpPost("{id}/like")]
    public async Task<IActionResult> Like(int id)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();
        await _eventoVoteService.VoteLikeAsync(id, actorId);
        return Ok(new { Message = "Voto Me Gusta registrado exitosamente." });
    }

    [HttpPost("{id}/dislike")]
    public async Task<IActionResult> Dislike(int id)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        if (!int.TryParse(usuarioId, out var actorId)) return Unauthorized();
        await _eventoVoteService.VoteDislikeAsync(id, actorId);
        return Ok(new { Message = "Voto No Me Gusta registrado exitosamente." });
    }

    [HttpPost("reset-votes")]
    [Authorize(Roles = "Admin")] // Funcionalidad administrativa
    public async Task<IActionResult> ResetVotes()
    {
        await _eventoVoteService.ResetAllVotesAsync();
        return Ok(new { Message = "Todos los votos han sido reiniciados a cero." });
    }
    [HttpPost("{id}/upload-image")]
    [HttpPost("{id}/upload-media")]
    [EnableRateLimiting("Upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(
        int id,
        [FromForm] UploadImageRequest request,
        [FromServices] IFileStorageService fileStorageService,
        [FromServices] EventManagement.Domain.Interfaces.IUnitOfWork unitOfWork,
        [FromServices] IOptions<FileStorageSettings> fileStorageSettings)
    {
        if (request == null || request.File == null || request.File.Length == 0)
        {
            return BadRequest(new { Message = "El archivo es requerido y no puede estar vacío." });
        }
        if (request.File.Length > fileStorageSettings.Value.MaxFileSizeBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new { Message = "El archivo excede el tamaño máximo permitido." });

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        var evento = await _eventoService.GetByIdAsync(id);
        if (evento == null) return NotFound(new { Message = "Evento no encontrado." });

        if (evento.CreatedBy != Convert.ToInt32(usuarioId) && !User.IsInRole("Admin")) return Forbid();

        ValidatedMedia media;
        await using var stream = request.File.OpenReadStream();
        try
        {
            media = await MediaFileValidator.ValidateAsync(
                stream,
                request.File.ContentType,
                fileStorageSettings.Value.MaxFileSizeBytes,
                HttpContext.RequestAborted);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { Message = "El contenido o tipo del archivo no está permitido." });
        }

        stream.Position = 0;
        EventManagement.Application.DTOs.StoredFile? storedFile = null;
        try
        {
            storedFile = await fileStorageService.SaveFileAsync(
                stream,
                request.File.FileName,
                media.ContentType,
                HttpContext.RequestAborted);
            var eventoImage = new EventManagement.Domain.Entities.EventoImage
            {
                EventoId = id,
                Url = storedFile.Url,
                MediaKind = media.Kind,
                CreatedAt = DateTime.UtcNow
            };

            await unitOfWork.EventoImages.AddAsync(eventoImage);
            await unitOfWork.SaveChangesAsync();

            return Ok(new { Url = storedFile.Url, MediaType = media.Kind, Message = "Archivo subido exitosamente." });
        }
        catch
        {
            if (storedFile != null)
            {
                try
                {
                    await fileStorageService.DeleteFileAsync(storedFile.ObjectName, CancellationToken.None);
                }
                catch
                {
                    // Preserve the database error; cleanup can be reconciled operationally.
                }
            }
            throw;
        }
    }
}
