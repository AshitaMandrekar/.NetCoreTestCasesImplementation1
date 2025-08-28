using System;
using System.Diagnostics.Metrics;
using Entities;
using ServiceContracts;
using ServiceContracts.DTO;
using Services;
using Xunit;
// this is for testing the serviceContracts and service for countries
namespace CRUDTest
{
   
    public class CountriesServiceTest
    {
        private readonly ICountriesService _countriesServices;

        public CountriesServiceTest()
        {
            _countriesServices = new CountriesService(); // object of countriesService from Services
        }
        #region Add country
        // when CountryAddRequest is null, it should throw ArgumentNullreference
        [Fact]
        public void AddCountry_nullCountry()
        {
            // Arrange 
            CountryAddRequest? request = null;

            //Assert
            Assert.Throws<ArgumentNullException>(() =>
            {
                //Act
                _countriesServices.AddCountry(request);
            });
        }
        // when Countryname is null, should throw Argument exception

        [Fact]
        public void AddCountry_CountryNameIsNull()
        {
            // Assign
            CountryAddRequest? request = new CountryAddRequest()
            {
                CountryName = null
            };

            Assert.Throws<ArgumentException>(() =>
            {
                _countriesServices.AddCountry(request);
            });
        }
        // when country =Name is duplicate , iit will should argument exception

        [Fact]
        public void AddCountry_DuplicateCountryName()
        {
            CountryAddRequest? request1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };
            CountryAddRequest? request2 = new CountryAddRequest()
            {
                CountryName = "USA"
            };

            Assert.Throws<ArgumentException>(() =>
            {
                _countriesServices.AddCountry(request1);
                _countriesServices.AddCountry(request2);
            });
        }

        // when you supply proper CountryName, it should insert properly.
        [Fact]
        public void AddCountry_AddCountryName()
        {
            // Arrange
            CountryAddRequest? request1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };

            //Act
              CountryResponse response =  _countriesServices.AddCountry(request1);

            List<CountryResponse> added_countryList = _countriesServices.GetAllCountries();

            // Assert
            Assert.True(response.CountryId != Guid.Empty);
            Assert.Contains(response, added_countryList);
        }
        #endregion Add country

        #region GetAllCountries
        [Fact]
        public void GetAllCountries_EmptyList()
        {
            // Acts
           List<CountryResponse> actual_country_list = _countriesServices.GetAllCountries();
            //Assert
            Assert.Empty(actual_country_list);
        }
        #endregion
        [Fact]
        public void GetAllCountries_AddFewCountries()
        {
            List<CountryAddRequest> request = new List<CountryAddRequest>
            {
                new CountryAddRequest
                {
                    CountryName = "USA"
                },
                new CountryAddRequest
                {
                    CountryName = "UK"
                },new CountryAddRequest
                {
                    CountryName = "INDIA"
                }
            };
            //Act
            List<CountryResponse> added_country_list = new List<CountryResponse>();
            foreach(CountryAddRequest country in request)
            {
                added_country_list.Add(_countriesServices.AddCountry(country));
            }

           List<CountryResponse> list = _countriesServices.GetAllCountries();

            // read each element from the above list
            foreach(CountryResponse country in list)
            {
                Assert.Contains(country, list); 
                // checks the override equals for equal values here 
                // if u dont use that or write override equal function
                // then only references are compared

            }
        }
        #region GetCountryByCountryID
        [Fact]
        public void GetCountryByCountryID_NullCountryID()
        {
            // if country Id is null, following test cases will be used(start)
            //Arrange
            Guid? countryId = null;

            ////Act 
            //Assert.Throws<ArgumentNullException>(() =>
            //{
            //    _countriesServices.GetCountryById(countryId);
            //});

            // Act
            CountryResponse reponseCountryData =
                _countriesServices.GetCountryById(countryId);

            //Assert
            Assert.Null(reponseCountryData);
            // if country Id is null, following test cases will be used(end)

        }
        // if valid CountryId is provided , then return result(start) 
        [Fact]
        public void GetCountryByCountryId_ProperCountryID()
        {
            //Arrange
            CountryAddRequest? countryData1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };
            //CountryAddRequest? countryData2 = new CountryAddRequest()
            //{
            //    CountryName = "China"
            //};
            CountryResponse AddedCountries =  _countriesServices.AddCountry(countryData1);
           // AddedCountries= _countriesServices.AddCountry(countryData2);

            //Act
           CountryResponse? CountryNameById= _countriesServices.GetCountryById(AddedCountries.CountryId);

            //Assert
            Assert.Equal(AddedCountries, CountryNameById);

        }

        // if valid CountryId is provided , then return result(end)


        #endregion
    }
}
