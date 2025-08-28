using System;
using Entities;

namespace ServiceContracts.DTO
{
    public class CountryAddRequest
    {
        public string CountryName { get; set; }
        public Country ToCountry() // converting current AddRequest object to country class
            // DTO class for adding new country
        {
            return new Country { CountryName = CountryName };
        }
    }
}
