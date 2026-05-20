using Microsoft.EntityFrameworkCore;
using SSRM.IdentityServer.Application.Interfaces;
using SSRM.IdentityServer.Domain.Entities;
using SSRM.IdentityServer.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.IdentityServer.Infrastructure.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly AppDbContext _context;
    

    public CountryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async  Task<List<Country>> GetAllAsync()
        {
            return await _context.Countries.ToListAsync();
        }

        public async Task<Country?> GetByIdAsync(int id)
        { 
            return await _context.Countries.FindAsync(id);
        }

        public async Task<Country> AddAsync(Country country)
        {
            await _context.Countries.AddAsync(country);
            await _context.SaveChangesAsync();
            return country;
        }

        public async Task<Country?> UpdateAsync(Country country)
        {
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();
            return country;
        }

        public async Task<bool> DeleteAsync(int id)
         {
            var country = await _context.Countries.FindAsync(id);
            if (country == null)
                return false;
            _context.Countries.Remove(country);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
