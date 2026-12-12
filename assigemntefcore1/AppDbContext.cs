using assigemntefcore1.moldels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigemntefcore1
{
    internal class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-EH7CR07\\SQLEXPRESS;Database=assigemnt1efcore;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<book> books { get; set; }
        public DbSet<author> authors { get; set; }
        public DbSet<catogry> catogries { get; set; }

    }
}
