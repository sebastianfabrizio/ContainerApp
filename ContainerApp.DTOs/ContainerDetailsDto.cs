using System.ComponentModel.DataAnnotations;
namespace ContainerApp.DTOs
{
    public class ContainerDetailsDto
    {
        public int ContainerId { get; set; }
        public string Name { get; set; } = null!;

        public decimal Capacity { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
