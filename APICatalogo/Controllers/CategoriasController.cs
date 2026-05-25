using APICatalogo.Context;
using APICatalogo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        /// <summary>
        /// Controller responsável por gerenciar categorias do catálogo.
        /// </summary>
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retorna todas as categorias com os produtos associados.
        /// </summary>
        /// <returns>Lista de categorias com coleção de produtos em cada item.</returns>
        [HttpGet("produtos")]
        public ActionResult<IEnumerable<Categoria>> GetCategoriasProdutos()
        {
            try
            {
                var categorias = _context.Categorias
                    .Include(p => p.Produtos)
                    .AsNoTracking()
                    .ToList();

                return Ok(categorias);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }

        /// <summary>
        /// Retorna até 10 categorias (sem produtos).
        /// </summary>
        /// <returns>Lista de categorias.</returns>
        [HttpGet]
        public ActionResult<IEnumerable<Categoria>> Get()
        {
            try
            {
                var categorias = _context.Categorias
                    .AsNoTracking()
                    .Take(10)
                    .ToList();

                if (categorias is null)
                {
                    return NotFound("Categorias não encontradas");
                }

                return Ok(categorias);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }

        /// <summary>
        /// Retorna os detalhes de uma categoria por identificador.
        /// </summary>
        /// <param name="id">Identificador da categoria</param>
        /// <returns>Objeto Categoria quando encontrado.</returns>
        [HttpGet("{id:int}", Name ="ObterCategoria")]
        public ActionResult<Categoria> Get(int id)
        {
            try
            {
                var categoria = _context.Categorias
                    .FirstOrDefault(c => c.CategoriaId == id);

                if (categoria is null)
                {
                    return NotFound("Categoria não encontrada");
                }

                return Ok(categoria);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }

        /// <summary>
        /// Cria uma nova categoria.
        /// </summary>
        /// <param name="categoria">Objeto Categoria a ser criado</param>
        /// <returns>CreatedAtRoute apontando para o novo recurso</returns>
        [HttpPost]
        public ActionResult Post(Categoria categoria)
        {
            try
            {
                if (categoria is null)
                {
                    return BadRequest();
                }

                _context.Categorias.Add(categoria);
                _context.SaveChanges();

                return new CreatedAtRouteResult("ObterCategoria",
                    new { id = categoria.CategoriaId }, categoria);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }

        /// <summary>
        /// Atualiza uma categoria existente.
        /// </summary>
        /// <param name="id">Identificador da categoria a atualizar</param>
        /// <param name="categoria">Objeto Categoria com os novos dados</param>
        /// <returns>Objeto atualizado em caso de sucesso</returns>
        [HttpPut]
        public ActionResult Put(int id, Categoria categoria)
        {
            try
            {
                if (categoria.CategoriaId != id)
                {
                    return BadRequest();
                }

                _context.Entry(categoria).State = EntityState.Modified;
                _context.SaveChanges();

                return Ok(categoria);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }

        /// <summary>
        /// Remove a categoria especificada pelo identificador.
        /// </summary>
        /// <param name="id">Identificador da categoria a remover</param>
        /// <returns>Objeto removido em caso de sucesso</returns>
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            try
            {
                var categoria = _context.Categorias.FirstOrDefault(c => c.CategoriaId == id);

                if (categoria is null)
                {
                    return NotFound("Categoria não localizada");
                }

                _context.Categorias.Remove(categoria);
                _context.SaveChanges();

                return Ok(categoria);
            }
            catch(Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "Ocorreu um problema ao tratar a sua solicitação.");
            }
        }
    }
}
