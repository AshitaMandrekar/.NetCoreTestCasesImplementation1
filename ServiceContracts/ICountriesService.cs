using Entities;
using ServiceContracts.DTO;
namespace ServiceContracts
{
    public interface ICountriesService
    {
        ///// <summary>
        ///// DTO class for adding new country
        ///// </summary>
        //public string? CountryName { get; set; }
        //public Country ToCountry()
        //{
        //    return new Country()
        //    {
        //        CountryName = CountryName
        //    };
        //}
        /// <summary>
        /// Add country object to the list of countries
        /// </summary>
        /// <param name="countryAddRequest"></param>
        /// returns the country object after adding it and returns the id
        /// <returns></returns>

        CountryResponse AddCountry(CountryAddRequest? countryAddRequest);

        List<CountryResponse> GetAllCountries(); // get all countries

        CountryResponse? GetCountryById(Guid? CountryID);
    }
    
}
