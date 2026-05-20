using System;
using System.Collections.Generic;
using System.Text;

namespace SSRM.MedicalCoding.Application.DTO
{
    public class CountryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
