using MasterNet.Domain;
using MasterNet.Persistence.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace MasterNet.Persistence;


public class MasteNetDbContext : IdentityDbContext<AppUser>
{

    
public DbSet<Curso>? Cursos { get; set; }
public DbSet<Instructor>? Instructores  { get; set; }
public DbSet<Precio>? Precios  { get; set; }
public DbSet<Calificacion>? Calificaciones  { get; set; }

public MasteNetDbContext(){}
public MasteNetDbContext(DbContextOptions<MasteNetDbContext> options) : base(options){}
   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Curso>().ToTable("cursos");
        modelBuilder.Entity<Instructor>().ToTable("instructores");  
        modelBuilder.Entity<CursoInstructor>().ToTable("curso_nstructores");
        modelBuilder.Entity<Precio>().ToTable("precios");


        modelBuilder.Entity<CursoPrecio>().ToTable("curso_precios");
        modelBuilder.Entity<Calificacion>().ToTable("calificaciones");  
        modelBuilder.Entity<Photo>().ToTable("imagenes");  

         modelBuilder.Entity<Precio>()
        .Property(p => p.PrecioActual)
        .HasPrecision(10,2);

        modelBuilder.Entity<Precio>()
        .Property(p => p.PrecioPromocional)
        .HasPrecision(10,2);

        modelBuilder.Entity<Precio>()
        .Property(p => p.nombre)
        .HasColumnType("VARCHAR")
        .HasMaxLength(250);


        modelBuilder.Entity<Curso>()
        .HasMany(c => c.Photos)
        .WithOne(c => c.Curso)
        .HasForeignKey(c => c.CursoId)
       .IsRequired()
        .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Curso>()
        .HasMany(c => c.Calificaciones)
        .WithOne(c => c.Curso)
        .HasForeignKey(c => c.CursoId)
        .OnDelete(DeleteBehavior.Restrict);

        
        modelBuilder.Entity<Curso>()
        .HasMany(m => m.Precios)
        .WithMany(m => m.Cursos)
        .UsingEntity<CursoPrecio>(
            j => j
                .HasOne(p => p.Precio)
                .WithMany(p => p.CursoPrecios)
                .HasForeignKey(p => p.PrecioId),
            j => j
                .HasOne(p => p.Curso)
                .WithMany(p => p.CursoPrecios)
                .HasForeignKey(p => p.CursoId),
            j =>
            {
                j.HasKey(t => new { t.PrecioId, t.CursoId });
                
            }
            );

        modelBuilder.Entity<Curso>()
        .HasMany(m => m.Instructores)
        .WithMany(m => m.Cursos)
        .UsingEntity<CursoInstructor>(
            j => j
                .HasOne(p => p.Instructor)
                .WithMany(p => p.CursoInstructores)
                .HasForeignKey(p => p.InstructorId),
            j => j
                .HasOne(p => p.Curso)
                .WithMany(p => p.CursoInstructores)
                .HasForeignKey(p => p.CursoId),
            j =>
            {
                j.HasKey(t => new { t.InstructorId, t.CursoId });
                
            }
            );

            

    }
    


}
