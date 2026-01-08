using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Todo.Context;
using Todo.Models;

namespace Todo.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TarefaController : ControllerBase
    {
        private readonly TodoDbContext _context;
        public record TarefaData(string nome, string descricao, int listaId, bool isFinished, DateTime expirationDate);
        public record CriarListaTarefaData(string nome, int usuarioId);
        public record ListarTarefaData(int listaId);

        public TarefaController(TodoDbContext context)
        {
            _context = context;
        }

        [HttpPost("criar-tarefa")]
        public async Task<IActionResult> CriarTarefa([FromBody] TarefaData data)
        {
            var novaTarefa = new Tarefa(data.nome, data.descricao, data.listaId, data.isFinished, data.expirationDate);

            await _context.AddAsync(novaTarefa);
            await _context.SaveChangesAsync();

            return Ok(novaTarefa);
        }

        [HttpPost("criar-lista")]
        public async Task<IActionResult> CriarListaTarefa([FromBody] CriarListaTarefaData data)
        {
            var novaLista = new ListaTarefas(data.nome, data.usuarioId);

            await _context.AddAsync(novaLista);
            await _context.SaveChangesAsync();

            return Ok(novaLista);
        }

        [HttpPut("atualizar-tarefa/{id}")]
        public async Task<IActionResult> AtualizarTarefa(int id, [FromBody] TarefaData data)
        {
            var tarefaExistente = await _context.FindAsync<Tarefa>(id);
            if (tarefaExistente == null)
            {
                return NotFound("Tarefa não encontrada.");
            }
            tarefaExistente.Nome = data.nome;
            tarefaExistente.Descricao = data.descricao;
            tarefaExistente.IsFinished = data.isFinished;
            tarefaExistente.ExpirationDate = data.expirationDate;
            _context.Update(tarefaExistente);
            await _context.SaveChangesAsync();
            return Ok(tarefaExistente);
        }

        [HttpGet("listar")]
        public async Task<IActionResult> ListarTarefas([FromQuery] ListarTarefaData data)
        {
            var listarTarefas = await _context.ListasTarefas.Include(l => l.Tarefas).FirstOrDefaultAsync(l => l.Id == data.listaId);
            if (listarTarefas == null)
            {
                return NotFound("Lista de tarefas não encontrada!");
            }

            return Ok(listarTarefas);
        }

        [HttpGet("detalhar-tarefa/{id}")]
        public async Task<IActionResult> DetalharTarefa(int id)
        {
            var detalharTarefa = await _context.FindAsync<Tarefa>(id);
            if (detalharTarefa == null)
            {
                return NotFound("Tarefa não encontrada!");
            }
            return Ok(detalharTarefa);
        }

        [HttpGet("lista-usuario/{usuarioId}")]
        public async Task<IActionResult> ListarTarefasUsuario(int usuarioId)
        {
            var listasUsuario = await _context.ListasTarefas
                .Where(l => l.UsuarioId == usuarioId)
                .Include(l => l.Tarefas)
                .ToListAsync();
            return Ok(listasUsuario);
        }

        [HttpDelete("deletar-tarefa/{id}")]
        public async Task<IActionResult> DeletarTarefa(int id)
        {
            var buscarTarefa = await _context.FindAsync<Tarefa>(id);
            if (buscarTarefa == null)
            {
                return NotFound("Tarefa não encontrada.");
            }
            _context.Remove(buscarTarefa);
            await _context.SaveChangesAsync();
            return Ok("Tarefa deletada com sucesso!");
        }

        [HttpDelete("deletar-lista/{id}")]
        public async Task<IActionResult> DeletarListaTarefa(int id)
        {
            var buscarLista = await _context.ListasTarefas.Include(l => l.Tarefas).FirstOrDefaultAsync(l => l.Id == id);
            if (buscarLista == null)
            {
                return NotFound("Lista de tarefas não encontrada!");
            }
            _context.Tarefas.RemoveRange(buscarLista.Tarefas);
            _context.ListasTarefas.Remove(buscarLista);
            await _context.SaveChangesAsync();
            return Ok("Lista de tarefas deletada com sucesso!");
        }
    }
}
