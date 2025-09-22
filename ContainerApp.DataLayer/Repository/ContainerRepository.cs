using ContainerApp.DataLayer.Data;
using ContainerApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
namespace ContainerApp.DataLayer.Repository
{
    public class ContainerRepository:IContainerRepository
    {
        private readonly EmpresaContainerContext _context;
        public ContainerRepository(EmpresaContainerContext context)
        {
            _context = context;
        }

        public async Task Add(Container container)
        {
            await _context.Container.AddAsync(container);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Container container)
        {
                _context.Container.Remove(container);
                await _context.SaveChangesAsync();
        }

        public async Task Edit(Container container)
        {
            _context.Container.Update(container);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExistsByIdAndName(int containerId, string name)
        {
            return _context.Container.AnyAsync(c => c.ContainerId != containerId && c.Name == name);
        }

        public async Task<bool> ExistsByName(string name)
        {
            return await _context.Container.AnyAsync(c => c.Name == name);
        }

        public async Task<List<Container>> GetAll()
        {
            return await _context.Container.ToListAsync();
        }

        public async Task<Container> GetById(int containerId)
        {
            return await _context.Container.FirstOrDefaultAsync(c => c.ContainerId == containerId);
        }
    }
}
