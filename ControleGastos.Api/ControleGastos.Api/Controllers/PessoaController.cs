using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Data;
using ControleGastos.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Controllers
{
    // API para gerenciar pessoas do núcleo familiar
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PessoaController(AppDbContext context)
        {
            _context = context;
        }

        // Lista todas as pessoas
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var pessoas = await _context.Pessoas.ToListAsync();
            return Ok(pessoas);
        }

        // Busca uma pessoa por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);

            if (pessoa == null)
                return NotFound("Pessoa não encontrada");

            return Ok(pessoa);
        }

        // Cria uma nova pessoa
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Pessoa pessoa)
        {
            if (string.IsNullOrWhiteSpace(pessoa.Nome))
                return BadRequest("Nome é obrigatório");

            if (pessoa.Nome.Length > 200)
                return BadRequest("Nome deve ter no máximo 200 caracteres");

            if (pessoa.Idade < 0)
                return BadRequest("Idade inválida");

            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = pessoa.Id }, pessoa);
        }

        // Atualiza dados de uma pessoa
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Pessoa pessoa)
        {
            if (id != pessoa.Id)
                return BadRequest("ID inválido");

            if (string.IsNullOrWhiteSpace(pessoa.Nome))
                return BadRequest("Nome é obrigatório");

            if (pessoa.Nome.Length > 200)
                return BadRequest("Nome deve ter no máximo 200 caracteres");

            if (pessoa.Idade < 0)
                return BadRequest("Idade inválida");

            var pessoaExistente = await _context.Pessoas.FindAsync(id);

            if (pessoaExistente == null)
                return NotFound("Pessoa não encontrada");

            pessoaExistente.Nome = pessoa.Nome;
            pessoaExistente.Idade = pessoa.Idade;

            await _context.SaveChangesAsync();

            return Ok(pessoaExistente);
        }

        // Remove uma pessoa e todas as suas transações (cascade)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pessoa = await _context.Pessoas
                .Include(p => p.Transacoes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pessoa == null)
                return NotFound("Pessoa não encontrada");

            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return Ok("Pessoa removida com sucesso");
        }
    }
}