using System;
using ServiceContracts;
using Xunit;
using Entities;
using ServiceContracts.DTO;
using Services;
namespace CRUDTest
{
    public class PersonsServiceTest
    {
        private readonly IPersonService _personService;
        public PersonsServiceTest()
        {
            _personService = new PersonService();
        }
        #region Add Person
        /// <summary>
        ///   Wen we supply null value as person, it should return argumentNullexception
        /// </summary>
        [Fact]
        public void AddPerson_NullRequest()
        {
            //arrange
            PersonAddRequest? personAddRequest = null;

            Assert.Throws<ArgumentNullException>(() =>
            {
                _personService.AddPerson(personAddRequest);
            });
        }
        /// <summary>
        /// Personname is null
        /// </summary>
        [Fact]
        public void AddPerson_PersonNameNull()
        {
            PersonAddRequest personAddRequest = new PersonAddRequest()
            {
                PersonName = null
            };
            Assert.Throws<ArgumentException>(() =>
            {
                _personService.AddPerson(personAddRequest);
            });
        }
        /// <summary>
        /// Supply proper details
        /// </summary>
        [Fact]
        public void AddPersonDetails_ProperPersonDetails()
        {
            // arrange
            PersonAddRequest personrequest = new PersonAddRequest()
            {
                PersonName = "Ashish",
                Address = "Oregon",
                Email = "ash@gmail.com",
                Gender = ServiceContracts.Enums.GenderOptions.male,
                ReceiveNewsLetters = true
            };

            // act
          PersonAddResponse response =  _personService.AddPerson(personrequest);
            List<PersonAddResponse> personAddedList = _personService.GetAllPersons();

            //assert 
            Assert.True(response.PersonID != Guid.Empty); // checking that 
            // response personID should not be empty 
            Assert.Contains(response, personAddedList); // checking if list fetched is present in the response. 
        }
        

        #endregion
    }
}
