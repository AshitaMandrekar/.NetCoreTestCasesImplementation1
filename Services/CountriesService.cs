using Entities;
using ServiceContracts;
using ServiceContracts.DTO;

namespace Services
{
    // this is to implement the interface IServiceContracts
    public class CountriesService : ICountriesService
    {
        private readonly List<Country> _countries;
        public CountriesService()
        {
            _countries = new List<Country>();
        }
        public CountryResponse AddCountry(CountryAddRequest? countryAddRequest)
        {
            // Validation: countryAddRequest parameter cant be null

            if(countryAddRequest == null)
            {
                throw new ArgumentNullException(nameof(countryAddRequest));
            }

            // if countryAddRequest.countryname is null
            if(countryAddRequest.CountryName == null)
            {
                throw new ArgumentException(nameof(countryAddRequest.CountryName));
            }

            // Validation : Duplicate contryName shoudnt be there
            if(_countries.Where(temp=>temp.CountryName == countryAddRequest.CountryName).Count()>0)
            {
                throw new ArgumentException("Country name already exists");
            }

            Country country=  countryAddRequest.ToCountry();
            // generate countryID
            country.CountryID = Guid.NewGuid();
            _countries.Add(country);

            return country.ToCountryResponse();



        }

        public List<CountryResponse> GetAllCountries()
        {
            return _countries.Select(country => country.ToCountryResponse()).ToList();
        }

        public CountryResponse? GetCountryById(Guid? CountryID)
        {
           if(CountryID == null)
            {
                return null;
            }
          Country? response=  _countries.FirstOrDefault(temp => temp.CountryID == CountryID);
            if (response == null)
                return null;
           
                return response.ToCountryResponse();
        }
    }
}
