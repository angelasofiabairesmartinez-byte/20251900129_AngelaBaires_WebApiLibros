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
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var libro = _service.GetById(id);
            if (libro == null) return NotFound();
            return Ok(libro);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Libro libro)
        {
            return Ok(_service.Add(libro));
        }

        [HttpPut]
        public IActionResult Put([FromBody] Libro libro)
        {
            return Ok(_service.Update(libro));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok(_service.Delete(id));
        }
    }
}