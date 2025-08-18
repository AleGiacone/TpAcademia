using Domain.Model;
using System.Diagnostics;

namespace Data
{
    public static class CursoInMemory
    {
        public static List<Curso> Cursos = new List<Curso>
        {
            new Curso(".net", 301)
        };
    }
}
