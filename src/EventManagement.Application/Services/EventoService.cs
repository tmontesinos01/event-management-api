using EventManagement.Application.DTOs.Eventos;
using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;

namespace EventManagement.Application.Services;

public class EventoService : IEventoService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<EventoResponseDto>> GetAllAsync()
    {
        var eventos = await _unitOfWork.Eventos.GetActiveEventosAsync();
        
        return eventos.Select(MapToResponseDto);
    }

    public async Task<IEnumerable<EventoResponseDto>> GetByDislikesAsync()
    {
        var eventos = await _unitOfWork.Eventos.GetActiveEventosAsync();
        
        return eventos
            .Where(e => e.Dislikes > 0)
            .OrderByDescending(e => e.Dislikes)
            .Select(MapToResponseDto);
    }

    public async Task<EventoResponseDto?> GetByIdAsync(string id)
    {
        var evento = await _unitOfWork.Eventos.GetByIdWithDetailsAsync(id);
        if (evento == null) return null;

        return MapToResponseDto(evento);
    }

    public async Task<EventoResponseDto> CreateAsync(EventoCreateDto dto, string usuarioId)
    {
        // Validar si la categoría existe y no está eliminada
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(dto.CategoryId);
        if (categoria == null || categoria.IsDeleted)
            throw new Exception("Categoría no válida o eliminada.");

        var evento = new Evento
        {
            Id = Guid.NewGuid().ToString(),
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            CreatedBy = usuarioId,
            CreatorId = usuarioId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Address = dto.Address,
            DateFrom = dto.DateFrom,
            DateTo = dto.DateTo,
            CreatedAt = DateTime.UtcNow,
            Likes = 0,
            Dislikes = 0,
            IsDeleted = false
        };

        await _unitOfWork.Eventos.AddAsync(evento);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponseDto(evento);
    }

    public async Task<EventoResponseDto> UpdateAsync(string id, EventoUpdateDto dto, string usuarioId)
    {
        var evento = await _unitOfWork.Eventos.GetByIdAsync(id);
        if (evento == null || evento.IsDeleted)
            throw new Exception("Evento no encontrado.");

        // (Opcional) Validar permisos si solo el creador o un admin puede editar
        // if (evento.CreatedBy != usuarioId) throw new UnauthorizedAccessException("Solo el creador puede editar este evento.");

        var categoria = await _unitOfWork.Categorias.GetByIdAsync(dto.CategoryId);
        if (categoria == null || categoria.IsDeleted)
            throw new Exception("Categoría no válida o eliminada.");

        evento.Title = dto.Title;
        evento.Description = dto.Description;
        evento.CategoryId = dto.CategoryId;
        evento.Latitude = dto.Latitude;
        evento.Longitude = dto.Longitude;
        evento.Address = dto.Address;
        evento.DateFrom = dto.DateFrom;
        evento.DateTo = dto.DateTo;
        evento.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Eventos.Update(evento);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponseDto(evento);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var evento = await _unitOfWork.Eventos.GetByIdAsync(id);
        if (evento == null || evento.IsDeleted) return false;

        // Soft delete
        evento.IsDeleted = true;
        evento.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Eventos.Update(evento);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static EventoResponseDto MapToResponseDto(Evento evento)
    {
        return new EventoResponseDto
        {
            Id = evento.Id,
            Title = evento.Title,
            Description = evento.Description,
            CategoryId = evento.CategoryId,
            CreatedBy = evento.CreatedBy,
            Latitude = evento.Latitude,
            Longitude = evento.Longitude,
            Address = evento.Address,
            DateFrom = evento.DateFrom,
            DateTo = evento.DateTo,
            Likes = evento.Likes,
            Dislikes = evento.Dislikes,
            CreatedAt = evento.CreatedAt,
            UpdatedAt = evento.UpdatedAt,
            ImageUrls = evento.Images?.Select(i => i.Url).ToList() ?? new List<string>()
        };
    }
}
