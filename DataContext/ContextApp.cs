using API_Test.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace API_Test.DataContext
{
    public class ContextApp : DbContext
    {
        public ContextApp(DbContextOptions<ContextApp> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }

    }


}
