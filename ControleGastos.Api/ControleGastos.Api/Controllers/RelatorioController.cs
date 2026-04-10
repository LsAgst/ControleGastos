using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Data;
using ControleGastos.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Controllers
{
    // API para gerar relatórios consolidados de receitas e despesas
    [ApiController]
    [Route("api/[controller]")]
    public class RelatorioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RelatorioController(AppDbContext context)
        {
            _context = context;
        }

        // Gera relatório de totais agrupados por pessoa
        [HttpGet("por-pessoa")]
        public async Task<IActionResult> GetTotaisPorPessoa()
        {
            // Carrega pessoas com suas transações e categorias
            var pessoas = await _context.Pessoas
                .Include(p => p.Transacoes)
                    .ThenInclude(t => t.Categoria)
                .ToListAsync();

            // Calcula totais de receitas e despesas para cada pessoa
            var resultado = pessoas.Select(p => new
            {
                PessoaId = p.Id,
                Nome = p.Nome,

                // Soma apenas transações com categoria de receita
                TotalReceitas = p.Transacoes
                    .Where(t => t.Categoria != null && t.Categoria.Finalidade == Finalidade.Receita)
                    .Sum(t => (decimal?)t.Valor) ?? 0,

                // Soma apenas transações com categoria de despesa
                TotalDespesas = p.Transacoes
                    .Where(t => t.Categoria != null && t.Categoria.Finalidade == Finalidade.Despesa)
                    .Sum(t => (decimal?)t.Valor) ?? 0,
            })
            .Select(p => new
            {
                p.PessoaId,
                p.Nome,
                p.TotalReceitas,
                p.TotalDespesas,
                Saldo = p.TotalReceitas - p.TotalDespesas  // Saldo líquido
            })
            .ToList();

            // Totaliza geral de toda a família
            var totalGeral = new
            {
                TotalReceitas = resultado.Sum(r => r.TotalReceitas),
                TotalDespesas = resultado.Sum(r => r.TotalDespesas),
                SaldoLiquido = resultado.Sum(r => r.Saldo)
            };

            return Ok(new
            {
                Pessoas = resultado,
                TotalGeral = totalGeral
            });
        }
    }
}