using System.ComponentModel.DataAnnotations;

namespace TaskMaster.Application.DTOs
{
    public class UpdateProjectRequest
    {
        [Required(ErrorMessage = "El título es requerido.")]
        [StringLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres.")]
        public string? Name { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres.")]
        public string? Description { get; set; }
    }
}
