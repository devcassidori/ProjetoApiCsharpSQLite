using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.Models;
using StoreApi.DTOs;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/produtos
        [HttpGet]
        public async Task<IActionResult> GetProdutos(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var produtos = await _context.Produtos
    .Include(p => p.Categoria)
    .OrderBy(p => p.Nome)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .Select(p => new ProdutoDTO
    {
        Id = p.Id,
        Nome = p.Nome,
        Preco = p.Preco,
        Categoria = p.Categoria != null
            ? p.Categoria.Nome
            : ""
    })
    .ToListAsync();

            return Ok(produtos);
        }

        // GET: api/produtos/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduto(int id)
        {
            var produto = await _context.Produtos
                .FindAsync(id);

            if (produto == null)
                return NotFound();

            return Ok(produto);
        }

        // POST: api/produtos
        [HttpPost]
        public async Task<IActionResult> CriarProduto(Produto produto)
        {
            if (produto.Preco <= 0)
                return BadRequest("Preço deve ser maior que zero.");

            produto.Nome =
                char.ToUpper(produto.Nome[0]) +
                produto.Nome.Substring(1);

            _context.Produtos.Add(produto);

            await _context.SaveChangesAsync();

            return Ok(produto);
        }

        // PUT: api/produtos/1
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarProduto(
            int id,
            Produto produto)
        {
            if (id != produto.Id)
                return BadRequest();

            if (produto.Preco <= 0)
                return BadRequest("Preço inválido.");

            produto.Nome =
                char.ToUpper(produto.Nome[0]) +
                produto.Nome.Substring(1);

            _context.Entry(produto).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/produtos/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarProduto(int id)
        {
            var produto = await _context.Produtos
                .FindAsync(id);

            if (produto == null)
                return NotFound();

            _context.Produtos.Remove(produto);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
