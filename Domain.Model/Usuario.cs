using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public class Usuario(string nombre, string apellido, int legajo, string password)
    {
        private static int ultimoId = 0;
        private int Id { get; set; } = AumentarId();
        public string Apellido { get; set; } = apellido;
        public string Nombre { get; set; } = nombre;
        public int Legajo { get; set; } = legajo;
        public string Password { get; set; } = password;

        // Método público para devolver el Id privado
        public int DevolverId()
        {

            return Id;
        }

        public static int AumentarId()
        {
            ultimoId++;
            return ultimoId;
        }


    }
}
