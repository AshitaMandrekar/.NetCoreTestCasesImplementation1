using System;
using Entities;
using ServiceContracts.DTO;
using ServiceContracts;
using Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceContracts
{
    public class PersonService : IPersonService
    {
        private readonly List<Person> _person;
        private readonly ICountriesService _countriesService;
        public PersonService()
        {
            _person = new List<Person>();
            _countriesService = new CountriesService();
        }

        private PersonAddResponse ConvertPersonToPersonresponse(Person person)
        {
            PersonAddResponse personresponse = person.ToPersonResponse();
            // get country name based on countryID 
            personresponse.Country = _countriesService.GetCountryById(personresponse.CountryID)?.CountryName;
            return personresponse;
        }

        public PersonAddResponse AddPerson(PersonAddRequest? personAddRequest)
        {
           if(personAddRequest == null)
           {
                throw new ArgumentNullException(nameof(personAddRequest));
            }
            //if(string.IsNullOrEmpty(personAddRequest.PersonName))
            // {
            //     throw new ArgumentException("PersonName is cannot be null");
            // }



           // below code is to check validation .
            // use proper model validations
            ValidationContext Personvalidation = new ValidationContext(personAddRequest); // validating personAddRequest object
            // if errors , store it in list
            List<ValidationResult> errors = new List<ValidationResult>();
            bool isValid =Validator.TryValidateObject(personAddRequest, Personvalidation, errors, true);// validate all validation attributes
            // returns boolean value if t/f ... checks all validation attributes 
            // like rangeValidator, compareValidation, Required and so on even the customValidation
            // if any of the validation fails it reponse false




            Person person = personAddRequest.ToPerson();
            person.PersonID = Guid.NewGuid();
            person.PersonName = personAddRequest.PersonName;
            _person.Add(person);

            // convert person object into person response type
            return ConvertPersonToPersonresponse(person);
        }

        public List<PersonAddResponse> GetAllPersons()
        {
            throw new NotImplementedException();
        }
    }
}
