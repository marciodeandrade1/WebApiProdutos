using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiProdutos.Models;

namespace WebApiProdutos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        // Dados mockados para exemplo
        private static List<Produto> produtos = new List<Produto>
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3500.00 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 45.90 }
        };

        // GET: api/produtos
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(produtos);
        }

        // GET: api/produtos/{id}
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound();
            return Ok(produto);
        }

        // POST: api/produtos
        [HttpPost]
        public IActionResult Post([FromBody] Produto novoProduto)
        {
            novoProduto.Id = produtos.Max(p => p.Id) + 1;
            produtos.Add(novoProduto);
            return CreatedAtAction(nameof(Get), new { id = novoProduto.Id }, novoProduto);
        }
        // PUT: api/produtos/{id}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Produto produtoAtualizado)
        {
            var produtoExistente = produtos.FirstOrDefault(p => p.Id == id);
            if (produtoExistente == null)
                return NotFound();

            // Atualiza os campos (exceto o Id)
            produtoExistente.Nome = produtoAtualizado.Nome;
            produtoExistente.Preco = produtoAtualizado.Preco;

            return NoContent(); // 204 - Sucesso sem conteúdo
        }
        // DELETE: api/produtos/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
                return NotFound();

            produtos.Remove(produto);
            return NoContent(); // 204 - Sucesso sem conteúdo
        }
    }
}
