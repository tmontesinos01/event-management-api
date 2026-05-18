using EventManagement.Application.DTOs.Perfiles;
using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Requiere autenticación
public class PerfilesController : ControllerBase
{
    private readonly IPerfilService _perfilService;

    public PerfilesController(IPerfilService perfilService)
    {
        _perfilService = perfilService;
    }

    [HttpGet("obtener-todos")]
    public async Task<IActionResult> GetAll()
    {
        var perfiles = await _perfilService.GetAllAsync();
        return Ok(perfiles);
    }

    [HttpGet("obtener/{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var perfil = await _perfilService.GetByIdAsync(id);
        if (perfil == null) return NotFound(new { Message = "Perfil no encontrado." });

        return Ok(perfil);
    }

    [HttpPost("crear")]
    public async Task<IActionResult> Create([FromBody] PerfilCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var result = await _perfilService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPut("actualizar/{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] PerfilUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var result = await _perfilService.UpdateAsync(id, dto);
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
        var result = await _perfilService.DeleteAsync(id);
        if (!result) return NotFound(new { Message = "Perfil no encontrado." });

        return Ok(new { Message = "Perfil eliminado con éxito." });
    }
}
