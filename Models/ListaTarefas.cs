using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Todo.Models
{
    public class ListaTarefas
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        [JsonIgnore]
        public virtual Usuario Usuario { get; set; }

        private readonly List<Tarefa> _tarefas = new();
        public virtual IReadOnlyCollection<Tarefa> Tarefas => _tarefas.AsReadOnly();

        public ListaTarefas(string nome, int usuarioId)
        {
            Nome = nome;
            UsuarioId = usuarioId;
        }
    }
}
