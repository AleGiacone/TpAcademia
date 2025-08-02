using System.Diagnostics.Contracts;


namespace Academia.Usuario
{
    public class Usuario
    {
        private static int ultimoId = 0;
        private int Id { get; set; }
        public string Apellido { get; set; }
        public string Nombre { get; set; }
        public int Legajo { get; set; }
        private string Password { get; set; }

        // Método público para devolver el Id privado
        public int DevolverId()
        {

            return Id;
        }
        public Usuario(string nombre, string apellido, int legajo, string password)
        {
            this.Id = aumentarId();
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Legajo = legajo;
            this.Password = password;
        }
        public static int aumentarId()
        {
            ultimoId++;
            return ultimoId;
        }

        public string nombre()
        {
            return Nombre;
        }
    }
       
    }