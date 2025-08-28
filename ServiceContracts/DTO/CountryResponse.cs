using System;
using Entities;

namespace ServiceContracts.DTO
{
    /// <summary>
    /// DTO class that is used a return type for most of the 
    /// CountriesService method.
    /// </summary>
    public class CountryResponse
    {
        public Guid CountryId { get; set; }
        public string? CountryName { get; set; }

        // it compares 2 objects with each other and returns false if doesnt match
        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;
            if(obj.GetType() != typeof(CountryResponse))
            {
                return false;
            }
            CountryResponse countryResponse = ((CountryResponse)obj);
            return this.CountryId == countryResponse.CountryId && 
                this.CountryName == countryResponse.CountryName;
        }

        public override int GetHashCode()  // since we have implemented equal override , this u need to just implement but not compulsory
        {
            return base.GetHashCode();
        }
    }
    // converting the data from country object to country response
    public static class CountryExtensions
    {
        public static CountryResponse ToCountryResponse
            (this Country country)
        {
            return new CountryResponse()
            {
                CountryId = country.CountryID,
                CountryName = country.CountryName
            };
        }
    }

}
