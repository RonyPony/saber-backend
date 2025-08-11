using Microsoft.EntityFrameworkCore;
using saberMas.Models;

namespace saberMas.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CorreoElectronico).IsRequired().HasMaxLength(255);
                entity.Property(e => e.NumeroTelefonico).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Clave).IsRequired();
                entity.HasIndex(e => e.CorreoElectronico).IsUnique();
            });

            // Configuración de Categoria
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ImagenBase64).IsRequired();
            });

            // Configuración de Pregunta
            modelBuilder.Entity<Pregunta>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TextoPregunta).IsRequired();
                entity.HasOne(e => e.Categoria)
                      .WithMany(e => e.Preguntas)
                      .HasForeignKey(e => e.CategoriaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Respuesta
            modelBuilder.Entity<Respuesta>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TextoRespuesta).IsRequired();
                entity.HasOne(e => e.Pregunta)
                      .WithMany(e => e.Respuestas)
                      .HasForeignKey(e => e.PreguntaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
