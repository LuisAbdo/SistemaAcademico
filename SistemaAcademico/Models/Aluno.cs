using System.ComponentModel.DataAnnotations;

namespace SistemaAcademico.Models
{
    public class Aluno
    {
        public int AlunoID { get; set; }
        // para deixar o Ra em maiusculo na tabela usaos o Display
        [Display(Name  = "RA")]
        //Para retornar um erro com o campo não preenchido utilizamos o Required
        [Required(ErrorMessage = "O Campo precisa ser preenchido!")]
        //estipular minimo e maximo de caracteres usamos o StringLength
        [StringLength(10,MinimumLength = 4, ErrorMessage ="O RA deve conter entre 4 a a 10 caracteres")]

        public int  Ra { get; set; }
        //recebendo a chave estrangeira
        public int UsuarioId{ get; set; }
        public Usuario? Usuario { get; set; }
    }
}
