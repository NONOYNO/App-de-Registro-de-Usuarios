using App_de_Registro_de_Usuarios.Models;

namespace App_de_Registro_de_Usuarios.Services
{
    public class UsuarioService
    {
        private readonly List<Usuario> _usuarios = new();
        private int _nextId = 1;

        public List<Usuario> ObtenerTodos()
        {
            return _usuarios.ToList();
        }

        public Usuario? ObtenerPorId(int id)
        {
            return _usuarios.FirstOrDefault(u => u.Id == id);
        }

        public Usuario? ObtenerPorEmail(string email)
        {
            return _usuarios.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public Usuario Guardar(Usuario usuario)
        {
            usuario.Id = _nextId++;
            usuario.FechaRegistro = DateTime.Now;
            _usuarios.Add(usuario);
            return usuario;
        }

        public bool ExisteEmail(string email)
        {
            return _usuarios.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public int Contar()
        {
            return _usuarios.Count;
        }

        public bool Eliminar(int id)
        {
            var usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                _usuarios.Remove(usuario);
                return true;
            }
            return false;
        }
    }
}

