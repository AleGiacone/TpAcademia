namespace Domain.Model
{
    public class Curso(string descripcion, int idMateria)
    {
        private static int ultimoIdCurso = 1;
        public int IdCurso { get; private set; } = aumentarId();
        public string Descripcion { get; set; } = descripcion;
        public int IdMateria { get; set; } = idMateria;

        public static int aumentarId()
        {
            return ultimoIdCurso++;
        }

    }
}
