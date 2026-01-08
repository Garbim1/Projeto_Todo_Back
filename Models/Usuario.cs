using System.ComponentModel.DataAnnotations;

namespace Todo.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; }

        [Required]
        [MaxLength(50)]
        public string Email { get; set; }

        [Required]
        [MinLength(8), MaxLength(24)]
        public string Senha { get; private set; }

        public virtual ICollection<ListaTarefas> Listas { get; set; }

        public void SetSenha(string senha)
        {
            Senha = senha;
        }

        public Usuario(string nome, string email, string senha)
        {
            Nome = nome;
            Email = email;
            Senha = senha;
        }
    }
}
