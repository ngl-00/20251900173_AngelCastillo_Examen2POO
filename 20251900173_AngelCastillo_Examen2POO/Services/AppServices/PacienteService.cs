using _20251900173_AngelCastillo_Examen2POO.Entities;
using _20251900173_AngelCastillo_Examen2POO.Interfaces;
using _20251900173_AngelCastillo_Examen2POO.Services.DomainServices;

namespace _20251900173_AngelCastillo_Examen2POO.Services.AppServices
{
    public class PacienteService
    {
        private readonly IPacienteRepository _repository;
        private readonly PacienteDomainService _domain;

        public PacienteService(IPacienteRepository repository, PacienteDomainService domain)
        {
            _repository = repository;
            _domain = domain;
        }

        public async Task<List<Paciente>> ObtenerTodos()
        {
            return await _repository.ObtenerTodos();
        }

        public async Task<Paciente> ObtenerPorId(int id)
        {
            return await _repository.ObtenerPorId(id);
        }

        public async Task Crear(Paciente paciente)
        {
            _domain.Validar(paciente);
            paciente.Activo = true;
            await _repository.Agregar(paciente);
        }

        public async Task Actualizar(Paciente paciente)
        {
            _domain.Validar(paciente);
            await _repository.Actualizar(paciente);
        }

        public async Task Eliminar(int id)
        {
            await _repository.Eliminar(id);
        }
    }
}