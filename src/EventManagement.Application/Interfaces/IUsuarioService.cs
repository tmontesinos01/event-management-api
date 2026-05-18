using EventManagement.Application.DTOs.Usuarios;

namespace EventManagement.Application.Interfaces;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioResponseDto>> GetAllAsync();
    Task<UsuarioResponseDto?> GetByIdAsync(string id);
    Task<UsuarioResponseDto> UpdateAsync(string id, UsuarioUpdateDto dto);
    Task<bool> DeleteAsync(string id);
}
