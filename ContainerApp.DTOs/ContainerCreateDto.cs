
using System.ComponentModel.DataAnnotations;

namespace ContainerApp.DTOs
{
    public class ContainerCreateDto
    {
        [Display(Name= "Nombre del container")]
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        public string Name { get; set; } = null!;

        [Display(Name = "Capacidad del container")]
        [Required(ErrorMessage = "La capacidad es obligatoria")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La capacidad debe ser un valor positivo")]
        public decimal Capacity { get; set; }
    }
}
