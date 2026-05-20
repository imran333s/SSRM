using SSRM.IdentityServer.Application.DTOs;
using SSRM.IdentityServer.Application.Interfaces;
using SSRM.IdentityServer.Domain.Entities;

using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.IdentityServer.Application.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepository;
        public CountryService(ICountryRepository countryRepository)
        {
            _countryRepository = countryRepository;
        }

        public async Task<List<CountryDto>> GetAllAsync()
        {
            var countries = await _countryRepository.GetAllAsync();
            return countries.Select(c => new CountryDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code
            }).ToList();
                
        }

        public async Task<CountryDto?> GetByIdAsync(int id)
        {
            var country= await _countryRepository.GetByIdAsync(id);
            if (country == null)
                return null;
            return new CountryDto
            {
                Id = country.Id,
                Name = country.Name,
                Code = country.Code
            };
        }

        public async Task<CountryDto> AddAsync(CountryDto countryDto)
        {
            var country = new Country
            {
                Name = countryDto.Name,
                Code = countryDto.Code
            };
            var result = await _countryRepository.AddAsync(country);
            return new CountryDto
            {
                Id = result.Id,
                Name = result.Name,
                Code = result.Code
            };
        }

        public async Task<CountryDto?> UpdateAsync(int id, CountryDto countryDto)
        {
            var existingCountry = await _countryRepository.GetByIdAsync(id);

            if (existingCountry == null)
                return null;

            existingCountry.Name = countryDto.Name;
            existingCountry.Code = countryDto.Code;
           

            var updatedCountry = await _countryRepository.UpdateAsync(existingCountry);

            return new CountryDto
            {
                Id = updatedCountry!.Id,
                Name = updatedCountry.Name,
                Code = updatedCountry.Code,
                
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _countryRepository.DeleteAsync(id);
        }

    }
}
