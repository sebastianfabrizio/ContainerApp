using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContainerApp.DTOs
{
    public class ContainerListDto
    {
        public int ContainerId { get; set; }
        public string Name { get; set; } = null!;

        public decimal Capacity { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
