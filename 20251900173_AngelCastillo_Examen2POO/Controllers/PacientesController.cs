using _20251900173_AngelCastillo_Examen2POO.Services.AppServices;
using _20251900173_AngelCastillo_Examen2POO.Entities;
using Microsoft.AspNetCore.Mvc;

namespace _20251900173_AngelCastillo_Examen2POO.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteService _service;

        public PacientesController(PacienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pacientes = await _service.ObtenerTodos();
            return Ok(pacientes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var paciente = await _service.ObtenerPorId(id);
            if (paciente == null)
                return NotFound();

            return Ok(paciente);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Paciente paciente)
        {
            await _service.Crear(paciente);
            return Ok("Paciente creado");
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] Paciente paciente)
        {
            await _service.Actualizar(paciente);
            return Ok("Paciente actualizado");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Eliminar(id);
            return Ok("Paciente eliminado");
        }
    }
}
