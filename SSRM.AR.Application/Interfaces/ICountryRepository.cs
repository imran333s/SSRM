using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using SSRM.AR.Domain.Entities;
namespace SSRM.AR.Application.Interfaces
{
    public interface ICountryRepository
    {
        Task<List<Country>> GetAllAsync();
        Task<Country> GetByIdAsync(int id);
        Task<Country> AddAsync(Country country);
        Task<Country> UpdateAsync(Country country);
        Task<bool> DeleteAsync(int id);
    }
}
