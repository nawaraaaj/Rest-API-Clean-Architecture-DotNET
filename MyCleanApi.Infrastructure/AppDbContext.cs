using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyCleanApi.Core.Entities;

namespace MyCleanApi.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Student { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options) { }
    }
}
