using Application.Services;
using Domain.Model;
using DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoController : ControllerBase
    {
 

        // GET: api/Curso
        [HttpGet]
        public ActionResult<List<CursoDTO>> GetAll()
        {
            try
            {
                var cursos = CursoService.GetAll();
                return Ok(cursos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/curso/5
        [HttpGet("{id}")]
        public ActionResult<CursoDTO> Get(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }

                var curso = CursoService.Get(id);

                if (curso == null)
                {
                    return NotFound($"Curso con ID {id} no encontrado");
                }

                return Ok(curso);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpPost]
        public ActionResult<CursoDTO> Add([FromBody] CursoDTO cursoDTO)
        {
            try
            {
                if (cursoDTO == null)
                {
                    return BadRequest("Los datos del persona son requeridos");
                }

                var cursoCreada = CursoService.Add(cursoDTO);

           
                return CreatedAtAction(
                    nameof(Get),
                    new { idCurso = cursoCreada.IdCurso},
                    cursoCreada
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
        public ActionResult Update(int id, [FromBody] CursoDTO cursoDTO)
        {
            try
            {
                if (cursoDTO == null)
                {
                    return BadRequest("Los datos del curso son requeridos");
                }

                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }


                cursoDTO.IdCurso= id;

                bool actualizado = CursoService.Update(cursoDTO);

                if (!actualizado)
                {
                    return NotFound($"Curso con ID {id} no encontrado");
                }

              
                var usuarioActualizado = CursoService.Get(id);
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
        //Cambiar usuario por persona
        // DELETE: api/persona/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            { 
                if (id <= 0)
                {
                    return BadRequest("El ID debe ser mayor a 0");
                }

                bool eliminado = CursoService.Delete(id);

                if (!eliminado)
                {
                    return NotFound($"Curso con ID {id} no encontrado");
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