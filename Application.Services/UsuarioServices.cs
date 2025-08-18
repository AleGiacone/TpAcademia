using Data;
using Domain.Model;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UsuarioService
    {
        public static UsuarioDTO? Get(int id)
        {
            var usuario = UsuarioInMemory.Usuarios.FirstOrDefault(u => u.DevolverId() == id);

            if (usuario == null)
                return null;

            return new UsuarioDTO
            {
                Id = usuario.DevolverId(),
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Legajo = usuario.Legajo,
                Password = usuario.Password
            };
        }

        public static List<UsuarioDTO> GetAll()
        {
            return [.. UsuarioInMemory.Usuarios.Select(u => new UsuarioDTO
            {
                Id = u.DevolverId(),
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Legajo = u.Legajo,
                Password = u.Password
            })];
        }

        public static UsuarioDTO Add(UsuarioDTO usuarioDTO)
        {
            if (string.IsNullOrWhiteSpace(usuarioDTO.Nombre))
                throw new ArgumentException("El nombre es obligatorio");

            if (string.IsNullOrWhiteSpace(usuarioDTO.Apellido))
                throw new ArgumentException("El apellido es obligatorio");

            if (usuarioDTO.Legajo <= 0)
                throw new ArgumentException("El legajo debe ser mayor a 0");

            if (string.IsNullOrWhiteSpace(usuarioDTO.Password))
                throw new ArgumentException("La contraseña es obligatoria");

            
            if (UsuarioInMemory.Usuarios.Any(u => u.Legajo == usuarioDTO.Legajo))
                throw new ArgumentException($"Ya existe un usuario con el legajo {usuarioDTO.Legajo}");

            var nuevoUsuario = new Usuario(usuarioDTO.Nombre, usuarioDTO.Apellido, usuarioDTO.Legajo, usuarioDTO.Password);
            UsuarioInMemory.Usuarios.Add(nuevoUsuario);

            usuarioDTO.Id = nuevoUsuario.DevolverId();
            return usuarioDTO;
        }

        public static bool Update(UsuarioDTO usuarioDTO)
        {
            if (usuarioDTO.Id <= 0)
                throw new ArgumentException("El ID es obligatorio para actualizar");

            if (string.IsNullOrWhiteSpace(usuarioDTO.Nombre))
                throw new ArgumentException("El nombre es obligatorio");

            if (string.IsNullOrWhiteSpace(usuarioDTO.Apellido))
                throw new ArgumentException("El apellido es obligatorio");

            if (usuarioDTO.Legajo <= 0)
                throw new ArgumentException("El legajo debe ser mayor a 0");

            var usuario = UsuarioInMemory.Usuarios.FirstOrDefault(u => u.DevolverId() == usuarioDTO.Id);

            if (usuario == null)
                return false;

            
            if (UsuarioInMemory.Usuarios.Any(u => u.Legajo == usuarioDTO.Legajo && u.DevolverId() != usuarioDTO.Id))
                throw new ArgumentException($"Ya existe otro usuario con el legajo {usuarioDTO.Legajo}");

            usuario.Nombre = usuarioDTO.Nombre;
            usuario.Apellido = usuarioDTO.Apellido;
            usuario.Legajo = usuarioDTO.Legajo;

            if (!string.IsNullOrWhiteSpace(usuarioDTO.Password))
                usuario.Password = usuarioDTO.Password;

            return true;
        }

        public static bool Delete(int id)
        {
            var usuario = UsuarioInMemory.Usuarios.FirstOrDefault(u => u.DevolverId() == id);

            if (usuario == null)
                return false;

            UsuarioInMemory.Usuarios.Remove(usuario);
            return true;
        }
    }
}