using global::_20251900173_AngelCastillo_Examen2POO.Entities;
namespace _20251900173_AngelCastillo_Examen2POO.Interfaces
    {
        public interface IPacienteRepository
        {
            Task<List<Paciente>> ObtenerTodos();
            Task<Paciente> ObtenerPorId(int id);
            Task Agregar(Paciente paciente);
            Task Actualizar(Paciente paciente);
            Task Eliminar(int id);
        }
    }

