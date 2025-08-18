using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        // No necesitamos constructor ni inyección de dependencias
        // porque los métodos son estáticos

        // GET: api/usuario
        [HttpGet]
        public ActionResult<List<UsuarioDTO>> GetAll()
        {
            try
            {
                var usuarios = UsuarioService.GetAll();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/usuario/5
        [HttpGet("{id}")]
        public ActionResult<UsuarioDTO> Get(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }

                var usuario = UsuarioService.Get(id);

                if (usuario == null)
                {
                    return NotFound($"Usuario con ID {id} no encontrado");
                }

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPost]
        public ActionResult<UsuarioDTO> Add([FromBody] UsuarioDTO usuarioDTO)
        {
            try
            {
                if (usuarioDTO == null)
                {
                    return BadRequest("Los datos del usuario son requeridos");
                }

                var usuarioCreado = UsuarioService.Add(usuarioDTO);

                
                return CreatedAtAction(
                    nameof(Get),
                    new { id = usuarioCreado.Id },
                    usuarioCreado
                );
            }
            catch (ArgumentException ex)
            {
                
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, [FromBody] UsuarioDTO usuarioDTO)
        {
            try
            {
                if (usuarioDTO == null)
                {
                    return BadRequest("Los datos del usuario son requeridos");
                }

                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }

                
                usuarioDTO.Id = id;

                bool actualizado = UsuarioService.Update(usuarioDTO);

                if (!actualizado)
                {
                    return NotFound($"Usuario con ID {id} no encontrado");
                }

                
                var usuarioActualizado = UsuarioService.Get(id);
                return Ok(usuarioActualizado);
            }
            catch (ArgumentException ex)
            {
                
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // DELETE: api/usuario/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }

                bool eliminado = UsuarioService.Delete(id);

                if (!eliminado)
                {
                    return NotFound($"Usuario con ID {id} no encontrado");
                }

                return NoContent(); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}