using EventManagement.Application.DTOs.Eventos;

namespace EventManagement.Application.Interfaces;

public interface IEventoService
{
    Task<IEnumerable<EventoResponseDto>> GetAllAsync();
    Task<IEnumerable<EventoResponseDto>> GetByDislikesAsync();
    Task<EventoResponseDto?> GetByIdAsync(string id);
    Task<EventoResponseDto> CreateAsync(EventoCreateDto dto, string usuarioId);
    Task<EventoResponseDto> UpdateAsync(string id, EventoUpdateDto dto, string usuarioId);
    Task<bool> DeleteAsync(string id);
}
