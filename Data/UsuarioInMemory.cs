using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public static class UsuarioInMemory
    {
        public static List<Usuario> Usuarios = new List<Usuario>();

        static UsuarioInMemory()
        {
            Usuarios = new List<Usuario>
            {
            new Usuario("Pilar", "Zabalatra", 123, "password1"),
            new Usuario("Tomas", "Ribotardo", 456, "password2"),
            new Usuario("Santiago", "Pachekovsky", 789, "password3")
            };
        }


    }
}
