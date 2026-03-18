using _20251900173_AngelCastillo_Examen2POO.Data;
using _20251900173_AngelCastillo_Examen2POO.Entities;
using _20251900173_AngelCastillo_Examen2POO.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace _20251900173_AngelCastillo_Examen2POO.Repositories
{



        public class PacienteRepository : IPacienteRepository
        {
            private readonly ClinicaDbContext _context;

            public PacienteRepository(ClinicaDbContext context)
            {
                _context = context;
            }

            public async Task<List<Paciente>> ObtenerTodos()
            {
                return await _context.Pacientes.ToListAsync();
            }

            public async Task<Paciente> ObtenerPorId(int id)
            {
                return await _context.Pacientes.FindAsync(id);
            }

            public async Task Agregar(Paciente paciente)
            {
                await _context.Pacientes.AddAsync(paciente);
                await _context.SaveChangesAsync();
            }

            public async Task Actualizar(Paciente paciente)
            {
                _context.Pacientes.Update(paciente);
                await _context.SaveChangesAsync();
            }

            public async Task Eliminar(int id)
            {
                var paciente = await _context.Pacientes.FindAsync(id);
                if (paciente != null)
                {
                    paciente.Activo = false;
                    await _context.SaveChangesAsync();
                }
            }
        }
}
