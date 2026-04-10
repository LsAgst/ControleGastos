using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Data;
using ControleGastos.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Controllers
{
    // API para gerenciar categorias de transações
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriaController(AppDbContext context)
        {
            _context = context;
        }

        // Lista todas as categorias
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return Ok(categorias);
        }

        // Busca uma categoria por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
                return NotFound("Categoria não encontrada");

            return Ok(categoria);
        }

        // Cria uma nova categoria (evita duplicação)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Descricao))
                return BadRequest("Descrição é obrigatória");

            if (categoria.Descricao.Length > 400)
                return BadRequest("Descrição deve ter no máximo 400 caracteres");

            // Verifica se já existe categoria com mesma descrição e finalidade
            var categoriaExistente = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Descricao == categoria.Descricao && c.Finalidade == categoria.Finalidade);

            if (categoriaExistente != null)
                return BadRequest("Já existe uma categoria com essa descrição e finalidade");

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
        }
    }
}