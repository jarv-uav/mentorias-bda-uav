using Microsoft.EntityFrameworkCore;
using Mentorias.Domain;

namespace Mentorias.Data
{
    public class MentoriasDbContext : DbContext
    {
        public MentoriasDbContext(DbContextOptions<MentoriasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Escuela> Escuelas => Set<Escuela>();
        public DbSet<Carrera> Carreras => Set<Carrera>();
        public DbSet<Alumno> Alumnos => Set<Alumno>();
        public DbSet<Mentor> Mentores => Set<Mentor>();
        public DbSet<CarreraMentor> CarreraMentores => Set<CarreraMentor>();
        public DbSet<Coordinacion> Coordinaciones => Set<Coordinacion>();
        public DbSet<EstadoMentoria> EstadosMentoria => Set<EstadoMentoria>();
        public DbSet<Semaforo> Semaforos => Set<Semaforo>();
        public DbSet<HorarioDisponible> HorariosDisponibles => Set<HorarioDisponible>();
        public DbSet<Mentoria> Mentorias => Set<Mentoria>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Escuela>(e =>
            {
                e.ToTable("Escuela", "dbo");
                e.HasKey(x => x.IdEscuela);
                e.Property(x => x.IdEscuela).HasColumnName("idescuela");
                e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
            });

            modelBuilder.Entity<Carrera>(e =>
            {
                e.ToTable("Carrera", "dbo");
                e.HasKey(x => x.IdCarrera);
                e.Property(x => x.IdCarrera).HasColumnName("idcarrera");
                e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(80).IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
                e.Property(x => x.IdEscuela).HasColumnName("idescuela").IsRequired();
                e.HasOne(x => x.Escuela).WithMany(x => x.Carreras).HasForeignKey(x => x.IdEscuela).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Alumno>(e =>
            {
                e.ToTable("Alumno", "dbo");
                e.HasKey(x => x.IdAlumno);
                e.Property(x => x.IdAlumno).HasColumnName("idalumno").HasMaxLength(10).IsUnicode(false);
                e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(20).IsUnicode(false).IsRequired();
                e.Property(x => x.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(20).IsUnicode(false).IsRequired();
                e.Property(x => x.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(20).IsUnicode(false).IsRequired();
                e.Property(x => x.FechaNacimiento).HasColumnName("fecha_nacimiento").HasColumnType("date").IsRequired();
                e.Property(x => x.Telefono).HasColumnName("telefono").HasMaxLength(15).IsUnicode(false).IsRequired();
                e.Property(x => x.CorreoInstitucional).HasColumnName("correo_institucional").HasMaxLength(30).IsUnicode(false).IsRequired();
                e.Property(x => x.Semestre).HasColumnName("semestre").IsRequired();
                e.Property(x => x.Foraneo).HasColumnName("foraneo").IsRequired();
                e.Property(x => x.Becado).HasColumnName("becado").IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
                e.Property(x => x.IdCarrera).HasColumnName("idcarrera").IsRequired();
                e.HasOne(x => x.Carrera).WithMany(x => x.Alumnos).HasForeignKey(x => x.IdCarrera).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Mentor>(e =>
            {
                e.ToTable("Mentor", "dbo");
                e.HasKey(x => x.IdMentor);
                e.Property(x => x.IdMentor).HasColumnName("idmentor").HasMaxLength(10);
                e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(20).IsRequired();
                e.Property(x => x.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(20).IsRequired();
                e.Property(x => x.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(20).IsRequired();
                e.Property(x => x.CorreoInstitucional).HasColumnName("correo_institucional").HasMaxLength(30).IsRequired();
                e.Property(x => x.Telefono).HasColumnName("telefono").HasMaxLength(15).IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
            });

            modelBuilder.Entity<CarreraMentor>(e =>
            {
                e.ToTable("Carrera_Mentor", "dbo");
                e.HasKey(x => new { x.CarreraIdCarrera, x.MentorIdMentor });
                e.Property(x => x.CarreraIdCarrera).HasColumnName("Carreraidcarrera");
                e.Property(x => x.MentorIdMentor).HasColumnName("Mentoridmentor").HasMaxLength(10);
                e.HasOne(x => x.Carrera).WithMany(x => x.CarreraMentores).HasForeignKey(x => x.CarreraIdCarrera).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Mentor).WithMany(x => x.CarreraMentores).HasForeignKey(x => x.MentorIdMentor).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Coordinacion>(e =>
            {
                e.ToTable("Coordinacion", "dbo");
                e.HasKey(x => x.IdCoordinador);
                e.Property(x => x.IdCoordinador).HasColumnName("idcoordinador").HasMaxLength(10);
                e.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(20).IsRequired();
                e.Property(x => x.ApellidoPaterno).HasColumnName("apellido_paterno").HasMaxLength(20).IsRequired();
                e.Property(x => x.ApellidoMaterno).HasColumnName("apellido_materno").HasMaxLength(20);
                e.Property(x => x.CorreoInstitucional).HasColumnName("correo_institucional").HasMaxLength(20).IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
            });

            modelBuilder.Entity<EstadoMentoria>(e =>
            {
                e.ToTable("EstadoMentoria", "dbo");
                e.HasKey(x => x.IdEstado);
                e.Property(x => x.IdEstado).HasColumnName("idestado").ValueGeneratedNever();
                e.Property(x => x.Estado).HasColumnName("estado").HasMaxLength(15).IsUnicode(false).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(50).IsUnicode(false).IsRequired();
                e.HasIndex(x => x.Estado).IsUnique();
            });

            modelBuilder.Entity<Semaforo>(e =>
            {
                e.ToTable("Semaforo", "dbo");
                e.HasKey(x => x.IdSemaforo);
                e.Property(x => x.IdSemaforo).HasColumnName("idsemaforo");
                e.Property(x => x.SemaforoNombre).HasColumnName("semaforo").HasMaxLength(10).IsUnicode(false).IsRequired();
                e.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(50).IsUnicode(false);
                e.Property(x => x.Color).HasColumnName("color").HasMaxLength(6).IsUnicode(false);
            });

            modelBuilder.Entity<HorarioDisponible>(e =>
            {
                e.ToTable("HorarioDisponible", "dbo");
                e.HasKey(x => x.IdHorario);
                e.Property(x => x.IdHorario).HasColumnName("idhorario").ValueGeneratedNever();
                e.Property(x => x.DiaSemana).HasColumnName("dia_semana").HasMaxLength(3).IsRequired();
                e.Property(x => x.HoraInicio).HasColumnName("hora_inicio").HasColumnType("time(7)").IsRequired();
                e.Property(x => x.HoraFin).HasColumnName("hora_fin").HasColumnType("time(7)").IsRequired();
                e.Property(x => x.Fecha).HasColumnName("fecha").HasColumnType("date").IsRequired();
                e.Property(x => x.Periodo).HasColumnName("periodo").IsRequired();
                e.Property(x => x.Estado).HasColumnName("estado").IsRequired();
                e.Property(x => x.IdMentor).HasColumnName("idmentor").HasMaxLength(10).IsRequired();
                e.HasOne(x => x.Mentor).WithMany(x => x.HorariosDisponibles).HasForeignKey(x => x.IdMentor).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Mentoria>(e =>
            {
                e.ToTable("Mentoria", "dbo");
                e.HasKey(x => x.IdMentoria);
                e.Property(x => x.IdMentoria).HasColumnName("idmentoria");
                e.Property(x => x.FechaPropuesta).HasColumnName("fecha_propuesta").HasColumnType("date").IsRequired();
                e.Property(x => x.HoraPropuesta).HasColumnName("hora_propuesta").HasColumnType("time(7)").IsRequired();
                e.Property(x => x.Motivo).HasColumnName("motivo");
                e.Property(x => x.Presencial).HasColumnName("presencial").HasDefaultValue(true).IsRequired();
                e.Property(x => x.Observaciones).HasColumnName("observaciones").HasMaxLength(500).IsUnicode(false);
                e.Property(x => x.IdEstado).HasColumnName("idestado").IsRequired();
                e.Property(x => x.IdSemaforo).HasColumnName("idsemaforo").IsRequired();
                e.Property(x => x.IdAlumno).HasColumnName("idalumno").HasMaxLength(10).IsUnicode(false).IsRequired();
                e.Property(x => x.IdMentor).HasColumnName("idmentor").HasMaxLength(10).IsRequired();
                e.HasOne(x => x.EstadoMentoria).WithMany(x => x.Mentorias).HasForeignKey(x => x.IdEstado).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Semaforo).WithMany(x => x.Mentorias).HasForeignKey(x => x.IdSemaforo).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Alumno).WithMany(x => x.Mentorias).HasForeignKey(x => x.IdAlumno).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Mentor).WithMany(x => x.Mentorias).HasForeignKey(x => x.IdMentor).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
