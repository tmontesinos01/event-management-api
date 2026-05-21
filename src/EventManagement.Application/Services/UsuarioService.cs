using EventManagement.Application.DTOs.Usuarios;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;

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

    public async Task<UsuarioResponseDto?> GetByIdAsync(string id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null || !usuario.Activo) return null;

        return MapToResponseDto(usuario);
    }

    public async Task<UsuarioResponseDto> UpdateAsync(string id, UsuarioUpdateDto dto)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null || !usuario.Activo)
            throw new Exception("Usuario no encontrado.");

        usuario.Nombre = dto.Nombre;
        
        if (dto.IdPerfil != null)
        {
            // Validar que el perfil exista
            var perfil = await _unitOfWork.Perfiles.GetByIdAsync(dto.IdPerfil);
            if (perfil == null)
                throw new Exception("Perfil asignado no válido.");
                
            usuario.IdPerfil = dto.IdPerfil;
            usuario.PerfilId = dto.IdPerfil;
        }

        if (dto.IsLike.HasValue) usuario.IsLike = dto.IsLike.Value;
        if (dto.GiveLike.HasValue) usuario.GiveLike = dto.GiveLike.Value;

        usuario.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Usuarios.Update(usuario);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponseDto(usuario);
    }

    public async Task<bool> DeleteAsync(string id)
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
