using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnniversitySystem_EF_Core.Models;

namespace UnniversitySystem_EF_Core
{
    public class UniversityDbContext : DbContext
    {
        //to override the OnConfiguring method to set the connection string ...
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-OGTF9QH;Initial Catalog=UniversityDB;Integrated Security=True;TrustServerCertificate=True");
        }
        // DbSet properties for each entity type ...
        public DbSet<Student> Students { get; set; }
    }
}
