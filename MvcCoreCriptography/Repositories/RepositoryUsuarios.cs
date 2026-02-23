using Microsoft.EntityFrameworkCore;
using MvcCoreCriptography.Data;
using MvcCoreCriptography.Helpers;
using MvcCoreCriptography.Models;

namespace MvcCoreCriptography.Repositories
{
    public class RepositoryUsuarios
    {
        private UsuariosContext context;
        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }
        private async Task<int> GetMaxIdUsuarioAsync()
        {
            if(this.context.Usuarios.Count() == 0)
            {
                return 1;
            } else
            {
                return await this.context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
            }
        }
        public async Task RegisterUserAsync(string nombre, string email, string imagen, string password)
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUsuarioAsync();
            user.Nombre = nombre;
            user.Imagen = imagen;
            user.Email = email;
            //CADA USUARIO TENDRA UN SALT DIFERENTE
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }

        //NECESITAMOS UN METODO PARA VALIDAR AL USUARIO
        //MEDIANTE SU LOGIN Y SU PASSWORD.
        //PARA LA VALIDACION DE USUARIOS SIEMPRE DEBEMOS HACERLO 
        //MEDIANTE CAMPOS UNIQUE: (email, username, nif...)
        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            //BUSCAMOS SI EXISTE EL REGISTRO POR SU CAMPO UNICO
            var consulta = from datos in this.context.Usuarios
                           where datos.Email == email
                           select datos;
            Usuario usuario = await consulta.FirstOrDefaultAsync();
            if(usuario == null)
            {
                return null;
            } else
            {
                //NECESITAMOS EL SALT DEL USUARIO
                string salt = usuario.Salt;
                //CIFRAMOS EL PASSWORD CON SU SALT A NIVEL DE BYTE[]
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //RECUPERAMOS LOS BYTES DEL PASSWORD DE LA BBDD
                byte[] passBytes = usuario.Password;
                bool response = HelperTools.CompareArrays(temp, passBytes);
                if(response == true)
                {
                    return usuario;
                } else
                {
                    return null;
                }
            }
        }
    }
}
