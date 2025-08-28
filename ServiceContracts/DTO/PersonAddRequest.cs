using System;
using ServiceContracts.Enums; // using genderOptions enums class
using Entities;
using System.ComponentModel.DataAnnotations;
namespace ServiceContracts.DTO
{
    /// <summary>
    /// Act as DTO for inserting a request data
    /// </summary>
    public class PersonAddRequest
    {
        [Required(ErrorMessage ="Person Name cannot be blank")]
        public string? PersonName { get; set; }
        [Required(ErrorMessage = "Email cannot be blank")]
        [EmailAddress]
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public GenderOptions? Gender { get; set; }
        public Guid? CountryID { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetters { get; set; }

        // now convert PersonAddRequest object to Person type while
        // converting to data store
        // here Person is class which is imported from Entities(Person)
        // its like mapping of Addrequest object to entity class
        public Person ToPerson()
        {
            return new Person
            {
                PersonName = PersonName,
                Email = Email,
                DateOfBirth = DateOfBirth,
                Gender = Gender.ToString(),
                Address = Address,
                CountryID = CountryID,
                ReceiveNewsLetters = ReceiveNewsLetters
            };
        }
    }
}
