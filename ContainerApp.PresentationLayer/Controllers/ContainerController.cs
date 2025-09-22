using ContainerApp.BusinessLayer.Service;
using ContainerApp.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ContainerApp.PresentationLayer.Controllers
{
    public class ContainerController : Controller
    {
        private readonly IContainerService _containerService;
        public ContainerController(IContainerService containerService)
        {
            _containerService = containerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<ActionResult<List<ContainerListDto>>> Lista()
        {
            return Ok(await _containerService.GetAll());
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] ContainerCreateDto containerCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var createdContainer = await _containerService.Add(containerCreateDto);
                return CreatedAtAction(nameof(Lista), new {id = createdContainer.ContainerId}, createdContainer);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new {error = ex.Message});
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }


        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var cont = await _containerService.GetDetails(id);
                return Ok(cont);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }


        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] ContainerEditDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _containerService.Edit(dto);
                return Ok(updated);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _containerService.Delete(id);
                return Ok(new { message = "Contenedor eliminado correctamente" });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { error = "Error interno del servidor." });
            }
        }


    }
}
