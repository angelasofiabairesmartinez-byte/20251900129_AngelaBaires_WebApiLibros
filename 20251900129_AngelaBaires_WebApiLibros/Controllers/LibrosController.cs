using Microsoft.AspNetCore.Mvc;
using _20251900129_AngelaBaires_WebApiLibros.Application.Services;
using _20251900129_AngelaBaires_WebApiLibros.Domain.Entities;

namespace _20251900129_AngelaBaires_WebApiLibros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly LibroAppService _service;

        public LibrosController(LibroAppService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Libro>> Get()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<Libro> GetById(int id)
        {
            var libro = _service.ObtenerPorId(id);

            if (libro == null)
                return NotFound();

            return Ok(libro);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Libro libro)
        {
            _service.Agregar(libro);
            return Ok();
        }

        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Libro libro)
        {
            _service.Modificar(id, libro);
            return Ok();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            _service.Eliminar(id);
            return Ok();
        }
    }
}