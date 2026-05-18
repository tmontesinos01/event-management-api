using EventManagement.Application.DTOs.Categorias;
using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Requiere autenticación para todos los endpoints por defecto
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet("obtener-todos")]
    [AllowAnonymous] // Permitir listar categorías sin estar logueado, según el caso de uso
    public async Task<IActionResult> GetAll()
    {
        var categorias = await _categoriaService.GetAllAsync();
        return Ok(categorias);
    }

    [HttpGet("obtener/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(string id)
    {
        var categoria = await _categoriaService.GetByIdAsync(id);
        if (categoria == null) return NotFound(new { Message = "Categoría no encontrada." });

        return Ok(categoria);
    }

    [HttpPost("crear")]
    public async Task<IActionResult> Create([FromBody] CategoriaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var result = await _categoriaService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPut("actualizar/{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] CategoriaUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var result = await _categoriaService.UpdateAsync(id, dto);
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
        var result = await _categoriaService.DeleteAsync(id);
        if (!result) return NotFound(new { Message = "Categoría no encontrada." });

        return Ok(new { Message = "Categoría eliminada con éxito." });
    }
}
