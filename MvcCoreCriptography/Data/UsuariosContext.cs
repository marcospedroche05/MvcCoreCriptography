using Microsoft.EntityFrameworkCore;
using MvcCoreCriptography.Models;

namespace MvcCoreCriptography.Data
{
    public class UsuariosContext: DbContext
    {
        public UsuariosContext(DbContextOptions<UsuariosContext> options): base(options) 
        {}

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
