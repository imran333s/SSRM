using Microsoft.EntityFrameworkCore;
using SSRM.IdentityServer.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.IdentityServer.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}
        public DbSet<Country> Countries { get; set; }
    }
}
