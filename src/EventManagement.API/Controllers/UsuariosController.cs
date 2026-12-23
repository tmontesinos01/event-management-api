using EventManagement.Application.DTOs.Usuarios;
using EventManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Autenticación obligatoria
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet("obtener-todos")]
    [Authorize(Roles = "Admin")] // Ejemplo: Solo admins pueden listar todos los usuarios
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync();
        return Ok(usuarios);
    }

    [HttpGet("obtener/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        // Validación de permisos: un usuario normal solo debería poder ver su propio perfil
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(currentUserId, out var actorId)) return Unauthorized();
        if (actorId != id && !User.IsInRole("Admin")) return Forbid();

        var usuario = await _usuarioService.GetByIdAsync(id);
        if (usuario == null) return NotFound(new { Message = "Usuario no encontrado." });

        return Ok(usuario);
    }

    [HttpGet("perfil-actual")]
    public async Task<IActionResult> GetCurrentProfile()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId)) return Unauthorized();

        var usuario = await _usuarioService.GetByIdAsync(int.Parse(currentUserId));
        if (usuario == null) return NotFound(new { Message = "Usuario no encontrado." });

        return Ok(usuario);
    }

    [HttpPut("actualizar/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UsuarioUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Solo el propio usuario o un admin puede editar
        if (!int.TryParse(currentUserId, out var actorId)) return Unauthorized();
        var isAdmin = User.IsInRole("Admin");
        if (actorId != id && !isAdmin)
            return Forbid();

        var result = await _usuarioService.UpdateAsync(id, dto, actorId, isAdmin);
        return Ok(result);
    }

    [HttpDelete("eliminar/{id}")]
    [Authorize(Roles = "Admin")] // Ejemplo: Solo admins eliminan cuentas
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _usuarioService.DeleteAsync(id);
        if (!result) return NotFound(new { Message = "Usuario no encontrado o ya estaba inactivo." });

        return Ok(new { Message = "Usuario eliminado (desactivado) con éxito." });
    }
}
