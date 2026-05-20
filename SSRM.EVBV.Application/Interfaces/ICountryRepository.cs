using SSRM.EVBV.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.EVBV.Application.Interfaces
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
