using CRUDMaui.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Esta es mi clase conntext
namespace CRUDMaui.Data
{
    public class appContext: DbContext
    {
        // ← Constructor con opciones (necesario para DI)
        public appContext(DbContextOptions<appContext> options)
            : base(options) { }

        public DbSet<Producto> productos { get; set; }

    }
}
