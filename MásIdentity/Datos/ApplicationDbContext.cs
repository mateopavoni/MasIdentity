using MásIdentity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MásIdentity.Datos
{
    public class ApplicationDbContext: IdentityDbContext<AppUsuarios>
    {
        public ApplicationDbContext(DbContextOptions options): base(options)
        {
            
        }


    }
}
