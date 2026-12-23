using EventManagement.Application.DTOs.Usuarios;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Application.Exceptions;

namespace EventManagement.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UsuarioResponseDto>> GetAllAsync()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
        
        // Filtramos solo los usuarios activos
        return usuarios.Where(u => u.Activo).Select(MapToResponseDto);
    }

    public async Task<UsuarioResponseDto?> GetByIdAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null || !usuario.Activo) return null;

        return MapToResponseDto(usuario);
    }

    public async Task<UsuarioResponseDto> UpdateAsync(int id, UsuarioUpdateDto dto, int actorId, bool isAdmin)
    {
        if (actorId != id && !isAdmin)
            throw AppException.Forbidden();

        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null || !usuario.Activo)
            throw AppException.NotFound("Usuario", id);

        usuario.Nombre = dto.Nombre;
        
        if (dto.IdPerfil != null)
        {
            if (!isAdmin)
                throw AppException.Forbidden("Solo un administrador puede cambiar perfiles.");

            var perfilActual = await _unitOfWork.Perfiles.GetByIdAsync(usuario.IdPerfil);
            // Validar que el perfil exista
            var perfil = await _unitOfWork.Perfiles.GetByIdAsync((int)dto.IdPerfil);
            if (perfil == null)
                throw AppException.NotFound("Perfil", (int)dto.IdPerfil);

            if (actorId == id && usuario.IdPerfil != perfil.Id &&
                await _unitOfWork.Usuarios.CountActiveByPerfilAsync(usuario.IdPerfil) <= 1 &&
                string.Equals(perfilActual?.Nombre, "Admin", StringComparison.OrdinalIgnoreCase))
                throw AppException.Conflict("No puedes retirar el último perfil administrador de tu propia cuenta.");
                
            usuario.IdPerfil = (int)dto.IdPerfil;
        }

        if (dto.IsLike.HasValue) usuario.IsLike = dto.IsLike.Value;
        if (dto.GiveLike.HasValue) usuario.GiveLike = dto.GiveLike.Value;

        usuario.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Usuarios.Update(usuario);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponseDto(usuario);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null || !usuario.Activo) return false;

        // Soft delete
        usuario.Activo = false;
        usuario.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Usuarios.Update(usuario);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static UsuarioResponseDto MapToResponseDto(Usuario usuario)
    {
        return new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            IdPerfil = usuario.IdPerfil,
            Activo = usuario.Activo,
            IsLike = usuario.IsLike,
            GiveLike = usuario.GiveLike,
            CreatedAt = usuario.CreatedAt,
            UpdatedAt = usuario.UpdatedAt
        };
    }
}
