using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaAcademico.Models;

namespace SistemaAcademico.Data
{
   //linkamos com o banco de dados aqui, ele bvai herdar de DbCONTEXT 
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
            public DbSet <Usuario> Usuarios { get; set; }
        public DbSet<Aluno> Alunos{ get; set; }
        public DbSet<Curso> Disciplina{ get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<Curso> Cursos{ get; set; }
    }
}

