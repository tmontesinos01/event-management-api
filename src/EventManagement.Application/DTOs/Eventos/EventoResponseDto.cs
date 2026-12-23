namespace EventManagement.Application.DTOs.Eventos;

public class EventoResponseDto
{
    public int Id { get; set; } = 0;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CreatedBy { get; set; } = 0;
    public int CategoryId { get; set; } = 0;
    
    // Geolocalización
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Address { get; set; }
    
    // Fechas
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    
    // Métricas
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Opcional: Para devolver URLs de imágenes si existen
    public List<string> ImageUrls { get; set; } = new List<string>();
    public List<string> AudioUrls { get; set; } = new();
}
