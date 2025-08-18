using DTOs;
using Data;
using Domain.Model;

namespace Application.Services
{
    public class CursoService
    {
        public static CursoDTO? Get(int idCurso)
        {
            var curso = CursoInMemory.Cursos.FirstOrDefault(c => c.IdCurso == idCurso);

            if (curso == null)
                return null;

            return new CursoDTO
            {
                IdCurso =  curso.IdCurso,
                Descripcion = curso.Descripcion,
                IdMateria = curso.IdMateria
    };
        }

        public static List<CursoDTO> GetAll()
        {
            return [.. CursoInMemory.Cursos.Select(c => new CursoDTO
            {
                IdCurso = c.IdCurso,
                Descripcion = c.Descripcion,
                IdMateria = c.IdMateria
            })];
        }

        public static CursoDTO Add(CursoDTO cursoDTO)
        {
            if (string.IsNullOrWhiteSpace(cursoDTO.Descripcion))
                throw new ArgumentException("La descripcion es obligatorio");

            var nuevoCurso = new Curso(
                cursoDTO.Descripcion,
                cursoDTO.IdMateria
            );

            CursoInMemory.Cursos.Add(nuevoCurso);

            // Actualizar el DTO con el ID generado
            cursoDTO.IdCurso = nuevoCurso.IdCurso;

            return cursoDTO;
        }

        public static bool Update(CursoDTO cursoDTO)
        {
            if (cursoDTO.IdCurso <= 0)
                throw new ArgumentException("El ID es obligatorio para actualizar");

            if (string.IsNullOrWhiteSpace(cursoDTO.Descripcion))
                throw new ArgumentException("La descripcion es obligatoria");

            //if (string.IsNullOrWhiteSpace(cursoDTO.IdMateria))
            //    throw new ArgumentException("El id de la materia es obligatoria");


            var curso = CursoInMemory.Cursos.FirstOrDefault(c => c.IdCurso == cursoDTO.IdCurso);
            if (curso == null)
                return false;


            if(CursoInMemory.Cursos.Any(c => c.Descripcion == cursoDTO.Descripcion && c.IdMateria == cursoDTO.IdMateria && c.IdCurso != cursoDTO.IdCurso))
                throw new ArgumentException($"Ya existe un curso con la descripcion {cursoDTO.Descripcion} y materia {cursoDTO.IdMateria}");

            curso.Descripcion = cursoDTO.Descripcion;
            curso.IdMateria = cursoDTO.IdMateria;


            return true;
        }

        public static bool Delete(int idCurso)
        {
            var curso = CursoInMemory.Cursos.FirstOrDefault(c => c.IdCurso == idCurso);

            if (curso == null)
                return false;

            CursoInMemory.Cursos.Remove(curso);
            return true;
        }
    }
}
