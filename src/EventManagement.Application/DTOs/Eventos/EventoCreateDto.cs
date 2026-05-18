using System.ComponentModel.DataAnnotations;

namespace EventManagement.Application.DTOs.Eventos;

public class EventoCreateDto
{
    [Required(ErrorMessage = "El título es requerido.")]
    [StringLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres.")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "La categoría es requerida.")]
    public string CategoryId { get; set; } = string.Empty;

    [Required]
    public double Latitude { get; set; }

    [Required]
    public double Longitude { get; set; }

    public string? Address { get; set; }

    [Required]
    public DateTime DateFrom { get; set; }

    [Required]
    public DateTime DateTo { get; set; }

    // Por ahora omitimos IFormFile para las imágenes hasta que se implemente ImagenService
    // public List<IFormFile>? Images { get; set; }
}
