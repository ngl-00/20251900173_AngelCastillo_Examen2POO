namespace _20251900173_AngelCastillo_Examen2POO.Data
{
    using global::_20251900173_AngelCastillo_Examen2POO.Entities;
    using Microsoft.EntityFrameworkCore;

        public class ClinicaDbContext : DbContext
        {
            public ClinicaDbContext(DbContextOptions<ClinicaDbContext> options)
                : base(options)
            {
            }

            public DbSet<Paciente> Pacientes { get; set; }
        }
    
}