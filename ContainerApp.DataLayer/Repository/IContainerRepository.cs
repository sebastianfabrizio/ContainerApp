using ContainerApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContainerApp.DataLayer.Repository
{
    public interface IContainerRepository
    {
        Task<List<Container>> GetAll();
        Task Add(Container container);
        Task Edit(Container container);
        Task Delete(Container container);
        Task<Container> GetById(int containerId);
        Task<bool> ExistsByName(string name);
        Task<bool> ExistsByIdAndName(int containerId, string name);
    }
}
