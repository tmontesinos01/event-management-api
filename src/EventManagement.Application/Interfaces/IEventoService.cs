using EventManagement.Application.DTOs.Eventos;

namespace EventManagement.Application.Interfaces;

public interface IEventoService
{
    Task<IEnumerable<EventoResponseDto>> GetAllAsync();
    Task<IEnumerable<EventoResponseDto>> GetByDislikesAsync();
    Task<EventoResponseDto?> GetByIdAsync(int id);
    Task<EventoResponseDto> CreateAsync(EventoCreateDto dto, int usuarioId);
    Task<EventoResponseDto> UpdateAsync(int id, EventoUpdateDto dto, int usuarioId, bool isAdmin);
    Task<bool> DeleteAsync(int id, int usuarioId, bool isAdmin);
    Task<IEnumerable<EventoResponseDto>> GetByCreatorAsync(int usuarioId);
    Task<string> RemoveMediaAsync(int id, string url, int usuarioId, bool isAdmin);
}
