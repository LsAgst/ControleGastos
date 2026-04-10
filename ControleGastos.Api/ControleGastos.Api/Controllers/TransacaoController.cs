using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Data;
using ControleGastos.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Controllers
{
    // API para gerenciar transações financeiras (receitas e despesas)
    [ApiController]
    [Route("api/[controller]")]
    public class TransacaoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransacaoController(AppDbContext context)
        {
            _context = context;
        }

        // Lista todas as transações
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var transacoes = await _context.Transacoes.ToListAsync();

            return Ok(transacoes);
        }

        // Cria uma nova transação com validações de regra de negócio
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Transacao transacao)
        {
            try
            {
                // Verifica se a pessoa existe
                var pessoa = await _context.Pessoas.FindAsync(transacao.PessoaId);
                if (pessoa == null)
                    return NotFound("Pessoa não encontrada");

                // Verifica se a categoria existe
                var categoria = await _context.Categorias.FindAsync(transacao.CategoriaId);
                if (categoria == null)
                    return NotFound("Categoria não encontrada");

                // Regra: despesa não pode usar categoria de receita
                if (transacao.Tipo == TipoTransacao.Despesa && categoria.Finalidade == Finalidade.Receita)
                    return BadRequest("Transação do tipo 'Despesa' não pode usar categoria com finalidade 'Receita'");

                // Regra: receita não pode usar categoria de despesa
                if (transacao.Tipo == TipoTransacao.Receita && categoria.Finalidade == Finalidade.Despesa)
                    return BadRequest("Transação do tipo 'Receita' não pode usar categoria com finalidade 'Despesa'");

                // Regra: menor de 18 anos só pode ter despesas
                if (pessoa.Idade < 18 && transacao.Tipo == TipoTransacao.Receita)
                    return BadRequest("Menor de idade só pode ter despesas");

                // Limpa as propriedades de navegação antes de salvar (evita erro do EF)
                transacao.Pessoa = null;
                transacao.Categoria = null;

                _context.Transacoes.Add(transacao);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(Get), new { id = transacao.Id }, transacao);
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += $" | Inner Exception: {ex.InnerException.Message}";
                }
                return BadRequest($"Erro ao salvar transação: {errorMessage}");
            }
        }
    }
}