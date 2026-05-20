using Microsoft.EntityFrameworkCore;
using SSRM.AR.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.AR.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<Country> Countries { get; set; }
    }
}
