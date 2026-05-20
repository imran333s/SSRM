using System;
using System.Collections.Generic;
using System.Text;
using SSRM.IdentityServer.Application.DTOs;
namespace SSRM.IdentityServer.Application.Interfaces
{
    public  interface ICountryService
    {
        Task<List<CountryDto>> GetAllAsync();
        Task<CountryDto> GetByIdAsync(int id);
        Task<CountryDto> AddAsync(CountryDto countryDto);
        Task<CountryDto?> UpdateAsync(int id, CountryDto countryDto);
        Task<bool> DeleteAsync(int id);
    }
}
