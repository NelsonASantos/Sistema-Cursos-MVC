
// using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sistema_de_Cursos_MVC.Models;
// using Sistema_de_Cursos_MVC.Models;

namespace Sistema_de_Cursos_MVC.Data
{
    public class AppDbContext : DbContext
    {
        // recebendo as opções de configuraçao do banco

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // direciona a classe curso para TabelaCurso no banco de dados.

        public DbSet<Curso> TabelaCurso { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            modelBuilder.Entity<Curso>()
            .HasDiscriminator<string>("Tipo")
            .HasValue<Tecnico>("Tecnico")
            .HasValue<Superior>("Superior");
        }
    
    }
}