using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Todo.Models
{
    public class Tarefa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        [Required]
        [MaxLength(160)]
        public string Descricao { get; set; }

        [Required]
        public int ListaId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now.ToLocalTime();

        [Required]
        public bool IsFinished { get; set; }

        // [Required] ??
        public DateTime ExpirationDate { get; set; }


        [ForeignKey("ListaId")]
        [JsonIgnore]
        public virtual ListaTarefas Lista { get; set; }

        public Tarefa( string nome, string descricao, int listaId, bool isFinished, DateTime expirationDate)
        {
            Nome = nome;
            Descricao = descricao;
            ListaId = listaId;
            IsFinished = isFinished;
            ExpirationDate = expirationDate;
        }
    }
}
