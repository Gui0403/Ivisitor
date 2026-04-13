using IVisitor.Models;
using Microsoft.EntityFrameworkCore;

namespace IVisitor.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options)
            : base(options) { }

        public DbSet<VisitorModel> Visitante { get; set; }
    }
}
