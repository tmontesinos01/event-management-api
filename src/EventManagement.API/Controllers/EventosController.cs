using System.Security.Claims;
using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> GetById(string id)
    {
        var evento = await _eventoService.GetByIdAsync(id);
        if (evento == null) return NotFound(new { Message = "Evento no encontrado." });

        return Ok(evento);
    }

    [HttpPost("crear")]
    public async Task<IActionResult> Create([FromBody] EventoCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        try
        {
            var result = await _eventoService.CreateAsync(dto, usuarioId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPut("actualizar/{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] EventoUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        try
        {
            var result = await _eventoService.UpdateAsync(id, dto, usuarioId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpDelete("eliminar/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _eventoService.DeleteAsync(id);
        if (!result) return NotFound(new { Message = "Evento no encontrado." });

        return Ok(new { Message = "Evento eliminado con éxito." });
    }

    [HttpPost("{id}/like")]
    public async Task<IActionResult> Like(string id)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        try
        {
            await _eventoVoteService.VoteLikeAsync(id, usuarioId);
            return Ok(new { Message = "Voto Me Gusta registrado exitosamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("{id}/dislike")]
    public async Task<IActionResult> Dislike(string id)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        try
        {
            await _eventoVoteService.VoteDislikeAsync(id, usuarioId);
            return Ok(new { Message = "Voto No Me Gusta registrado exitosamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("reset-votes")]
    [Authorize(Roles = "Admin")] // Funcionalidad administrativa
    public async Task<IActionResult> ResetVotes()
    {
        try
        {
            await _eventoVoteService.ResetAllVotesAsync();
            return Ok(new { Message = "Todos los votos han sido reiniciados a cero." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
