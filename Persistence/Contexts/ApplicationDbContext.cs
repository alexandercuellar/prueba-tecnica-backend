using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace Persistence.Contexts
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IDateTimeService _dateTime;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDateTimeService dateTime) : base(options)
        {
            _dateTime = dateTime;
        }
        public DbSet<AcademicProgram> AcademicPrograms { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentSubject> StudentSubjects { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<AuditableBaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.Created = _dateTime.NowUTC;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModified = _dateTime.NowUTC;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("TEST");
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Professor>().HasData(
                new Professor { Id = 1, FirstName = "Alexander", FirstLastName = "Cuellar", ContractNumber = "N001", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
                new Professor { Id = 2, FirstName = "Pedro", FirstLastName = "Martinez", ContractNumber = "N002", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
                new Professor { Id = 3, FirstName = "Juan", FirstLastName = "Lopez", ContractNumber = "N003", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
                new Professor { Id = 4, FirstName = "Camilo", FirstLastName = "Perez", ContractNumber = "N005", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
                new Professor { Id = 5, FirstName = "Fernando", FirstLastName = "Jimenez", ContractNumber = "N00177", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) }
            );

            modelBuilder.Entity<Subject>().HasData(
              new Subject { Id = 1, Name = "Matemáticas discretas", Code = "INGM0112", ProfessorId = 1, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 2, Name = "Cálculo Integral", Code = "INGM0122", ProfessorId = 1, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 3, Name = "Álgebra lineal", Code = "INGM0132", ProfessorId = 2, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 4, Name = "Fisíca Matemática", Code = "INGM0142", ProfessorId = 2, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 5, Name = "Bases de datos", Code = "INGM0152", ProfessorId = 3, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 6, Name = "Estructura de Datos", Code = "INGM0162", ProfessorId = 3, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 7, Name = "Redes", Code = "INGM01552", ProfessorId = 4, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 8, Name = "Lógica I", Code = "INGM01672", ProfessorId = 4, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 9, Name = "Lógica II", Code = "INGM0172", ProfessorId = 5, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) },
              new Subject { Id = 10, Name = "Lógica III", Code = "INGM0182", ProfessorId = 5, Credits = 3, Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) }
          );

            modelBuilder.Entity<AcademicProgram>().HasData(
                new AcademicProgram { Id = 1, Credits = 9, Name = "Sistemas", Status = 1, RegisteredBy = "0214", Created = new DateTime(2026, 11, 4) }
                );
        }
    }
}
