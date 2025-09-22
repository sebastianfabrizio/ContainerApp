using ContainerApp.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContainerApp.BusinessLayer.Service
{
    public interface IContainerService
    {
        Task<List<ContainerListDto>> GetAll();
        Task<ContainerDetailsDto> GetDetails(int id);
        Task<ContainerListDto> Add(ContainerCreateDto containerCreateDto);
        Task<ContainerEditDto> Edit(ContainerEditDto containerEditDto);
        Task Delete(int containerId);
    }
}
