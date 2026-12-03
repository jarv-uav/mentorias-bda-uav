using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Models;

public partial class MentoriasDbContext : DbContext
{
    public MentoriasDbContext(DbContextOptions<MentoriasDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alumno> Alumnos { get; set; }

    public virtual DbSet<Carrera> Carreras { get; set; }

    public virtual DbSet<Coordinacion> Coordinacions { get; set; }

    public virtual DbSet<Escuela> Escuelas { get; set; }

    public virtual DbSet<EstadoMentorium> EstadoMentoria { get; set; }

    public virtual DbSet<HorarioDisponible> HorarioDisponibles { get; set; }

    public virtual DbSet<Mentor> Mentors { get; set; }

    public virtual DbSet<Mentorium> Mentoria { get; set; }

    public virtual DbSet<Semaforo> Semaforos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasKey(e => e.Idalumno);

            entity.ToTable("Alumno");

            entity.HasIndex(e => e.CorreoInstitucional, "UQ_Alumno_Correo").IsUnique();

            entity.HasIndex(e => e.Telefono, "UQ_Alumno_Telefono").IsUnique();

            entity.Property(e => e.Idalumno).HasColumnName("idalumno");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.Becado).HasColumnName("becado");
            entity.Property(e => e.CorreoInstitucional)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("correo_institucional");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.Foraneo).HasColumnName("foraneo");
            entity.Property(e => e.Idcarrera).HasColumnName("idcarrera");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Semestre)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("semestre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdcarreraNavigation).WithMany(p => p.Alumnos)
                .HasForeignKey(d => d.Idcarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alumno_Carrera");
        });

        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.HasKey(e => e.Idcarrera);

            entity.ToTable("Carrera");

            entity.HasIndex(e => e.Nombre, "UQ_Carrera_Nombre").IsUnique();

            entity.Property(e => e.Idcarrera).HasColumnName("idcarrera");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Idescuela).HasColumnName("idescuela");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdescuelaNavigation).WithMany(p => p.Carreras)
                .HasForeignKey(d => d.Idescuela)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Carrera_Escuela");

            entity.HasMany(d => d.Mentoridmentors).WithMany(p => p.Carreraidcarreras)
                .UsingEntity<Dictionary<string, object>>(
                    "CarreraMentor",
                    r => r.HasOne<Mentor>().WithMany()
                        .HasForeignKey("Mentoridmentor")
                        .HasConstraintName("FK_CM_Mentor"),
                    l => l.HasOne<Carrera>().WithMany()
                        .HasForeignKey("Carreraidcarrera")
                        .HasConstraintName("FK_CM_Carrera"),
                    j =>
                    {
                        j.HasKey("Carreraidcarrera", "Mentoridmentor");
                        j.ToTable("Carrera_Mentor");
                    });
        });

        modelBuilder.Entity<Coordinacion>(entity =>
        {
            entity.HasKey(e => e.Idcoordinador);

            entity.ToTable("Coordinacion");

            entity.HasIndex(e => e.CorreoInstitucional, "UQ_Coordinacion_Correo").IsUnique();

            entity.Property(e => e.Idcoordinador).HasColumnName("idcoordinador");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.CorreoInstitucional)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("correo_institucional");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Escuela>(entity =>
        {
            entity.HasKey(e => e.Idescuela);

            entity.ToTable("Escuela");

            entity.HasIndex(e => e.Nombre, "UQ_Escuela_Nombre").IsUnique();

            entity.Property(e => e.Idescuela).HasColumnName("idescuela");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<EstadoMentorium>(entity =>
        {
            entity.HasKey(e => e.Idestado);

            entity.HasIndex(e => e.Estado, "UQ_EstadoMentoria_Estado").IsUnique();

            entity.Property(e => e.Idestado).HasColumnName("idestado");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Estado)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("estado");
        });

        modelBuilder.Entity<HorarioDisponible>(entity =>
        {
            entity.HasKey(e => e.Idhorario);

            entity.ToTable("HorarioDisponible");

            entity.HasIndex(e => e.Idmentor, "IX_Horario_Mentor");

            entity.Property(e => e.Idhorario).HasColumnName("idhorario");
            entity.Property(e => e.DiaSemana)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("dia_semana");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.HoraFin).HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio).HasColumnName("hora_inicio");
            entity.Property(e => e.Idmentor).HasColumnName("idmentor");
            entity.Property(e => e.Periodo).HasColumnName("periodo");

            entity.HasOne(d => d.IdmentorNavigation).WithMany(p => p.HorarioDisponibles)
                .HasForeignKey(d => d.Idmentor)
                .HasConstraintName("FK_Horario_Mentor");
        });

        modelBuilder.Entity<Mentor>(entity =>
        {
            entity.HasKey(e => e.Idmentor);

            entity.ToTable("Mentor");

            entity.HasIndex(e => e.CorreoInstitucional, "UQ_Mentor_Correo").IsUnique();

            entity.Property(e => e.Idmentor).HasColumnName("idmentor");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.CorreoInstitucional)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("correo_institucional");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");
            entity.Property(e => e.Idcarrera).HasColumnName("idcarrera");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdcarreraNavigation).WithMany(p => p.Mentors)
                .HasForeignKey(d => d.Idcarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mentor_Carrera");
        });

        modelBuilder.Entity<Mentorium>(entity =>
        {
            entity.HasKey(e => e.Idmentoria);

            entity.HasIndex(e => e.Idalumno, "IX_Mentoria_Alumno");

            entity.HasIndex(e => e.Idmentor, "IX_Mentoria_Mentor");

            entity.Property(e => e.Idmentoria).HasColumnName("idmentoria");
            entity.Property(e => e.FechaPropuesta).HasColumnName("fecha_propuesta");
            entity.Property(e => e.HoraPropuesta).HasColumnName("hora_propuesta");
            entity.Property(e => e.Idalumno).HasColumnName("idalumno");
            entity.Property(e => e.Idestado).HasColumnName("idestado");
            entity.Property(e => e.Idmentor).HasColumnName("idmentor");
            entity.Property(e => e.Idsemaforo).HasColumnName("idsemaforo");
            entity.Property(e => e.Motivo).HasColumnName("motivo");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("observaciones");
            entity.Property(e => e.Presencial)
                .HasDefaultValue(true)
                .HasColumnName("presencial");

            entity.HasOne(d => d.IdalumnoNavigation).WithMany(p => p.Mentoria)
                .HasForeignKey(d => d.Idalumno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mentoria_Alumno");

            entity.HasOne(d => d.IdestadoNavigation).WithMany(p => p.Mentoria)
                .HasForeignKey(d => d.Idestado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mentoria_Estado");

            entity.HasOne(d => d.IdmentorNavigation).WithMany(p => p.Mentoria)
                .HasForeignKey(d => d.Idmentor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mentoria_Mentor");

            entity.HasOne(d => d.IdsemaforoNavigation).WithMany(p => p.Mentoria)
                .HasForeignKey(d => d.Idsemaforo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mentoria_Semaforo");
        });

        modelBuilder.Entity<Semaforo>(entity =>
        {
            entity.HasKey(e => e.Idsemaforo);

            entity.ToTable("Semaforo");

            entity.Property(e => e.Idsemaforo).HasColumnName("idsemaforo");
            entity.Property(e => e.Color)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Semaforo1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("semaforo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
