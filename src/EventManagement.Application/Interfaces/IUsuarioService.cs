using EventManagement.Application.DTOs.Usuarios;

namespace EventManagement.Application.Interfaces;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();
    Task<UsuarioResponseDto?> GetByIdAsync(int id);
    Task<UsuarioResponseDto> UpdateAsync(int id, UsuarioUpdateDto dto, int actorId, bool isAdmin);
    Task<bool> DeleteAsync(int id);
}
