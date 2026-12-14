using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using protien_bar_api.Models;

namespace protien_bar_api.Data
{
    public class AppDbContext : DbContext
    {
          public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
      
        public DbSet<Bar> Bars {get; set;}
     
    }
}