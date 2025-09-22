using AutoMapper;
using ContainerApp.DataLayer.Repository;
using ContainerApp.DTOs;
using ContainerApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContainerApp.BusinessLayer.Service
{
    public class ContainerService : IContainerService
    {
        private readonly IContainerRepository _containerRepository;
        private readonly IMapper _mapper;
        public ContainerService(IContainerRepository containerRepository, IMapper mapper)
        {
            _containerRepository = containerRepository;
            _mapper = mapper;
        }

        public async Task<ContainerListDto> Add(ContainerCreateDto containerCreateDto)
        {
            if(await _containerRepository.ExistsByName(containerCreateDto.Name))
            {
                throw new ArgumentException("Ya existe un contenedor con ese nombre");
            }
            var entity = _mapper.Map<Container>(containerCreateDto);
            await _containerRepository.Add(entity);
            return _mapper.Map<ContainerListDto>(entity);
        }

        public async Task Delete(int containerId)
        {
            var entity =  await _containerRepository.GetById(containerId);
            if (entity == null)
            {
                throw new ArgumentException("No se encontró el contenedor");
            }
            await _containerRepository.Delete(entity);
        }

        public async Task<ContainerEditDto> Edit(ContainerEditDto containerEditDto)
        {
            if (await _containerRepository.ExistsByIdAndName(containerEditDto.ContainerId, containerEditDto.Name))
            {
                throw new ArgumentException("Ya existe un contenedor con ese nombre");
            }

            var entity = await _containerRepository.GetById(containerEditDto.ContainerId);
            if (entity == null)
            {
                throw new ArgumentException("No se encontró el contenedor");
            }
            _mapper.Map(containerEditDto, entity);
            await _containerRepository.Edit(entity);
            return _mapper.Map<ContainerEditDto>(entity);
        }


        public async Task<List<ContainerListDto>> GetAll()
        {
            var containers = await _containerRepository.GetAll();
            return _mapper.Map<List<ContainerListDto>>(containers);
        }

        public async Task<ContainerDetailsDto> GetDetails(int id)
        {
            var entity = await _containerRepository.GetById(id);
            if (entity == null)
            {
                throw new ArgumentException("No se encontró el contenedor");
            }

            return _mapper.Map<ContainerDetailsDto>(entity);
        }
    }
}
