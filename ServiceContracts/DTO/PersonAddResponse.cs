using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Entities;
using ServiceContracts.Enums;

namespace ServiceContracts.DTO
{
    public class PersonAddResponse
    {
        public Guid? PersonID { get; set; }
        public string? PersonName { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public GenderOptions? Gender { get; set; }
        public Guid? CountryID { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public bool ReceiveNewsLetters { get; set; }
        public double? Age { get; set; }
        public override bool Equals(object? obj) // to compare values , if not done Assert.equals will check the reference
        {
            if (obj == null)
                return false;
            if (obj.GetType() != typeof(PersonAddResponse))
                return false;
            PersonAddResponse person = (PersonAddResponse)obj;
            return PersonID == person.PersonID && PersonName == person.PersonName
                && Email == person.Email && DateOfBirth == person.DateOfBirth
                && Gender == person.Gender && Address == person.Address &&
                Age == person.Age && ReceiveNewsLetters == person.ReceiveNewsLetters
                && Country == person.Country && CountryID == person.CountryID;
        }

        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }
       
    }
    /// <summary>
    /// 
    /// An extension method to convert person calss into personResponse class
    /// </summary>

    public static class PersonExtension // converting object from person type to personResponse type
    {
        public static PersonAddResponse ToPersonResponse(this Person person)
        {
            return new PersonAddResponse()
            {
                PersonID = person.PersonID,
                PersonName = person.PersonName,
                Address = person.Address,
                Email = person.Email,
                DateOfBirth = person.DateOfBirth,
                //Gender = person.Gender,
                CountryID = person.CountryID,
                ReceiveNewsLetters = person.ReceiveNewsLetters,
                Age = (person.DateOfBirth != null) ? Math.Round((DateTime.Now - person.DateOfBirth.Value).TotalDays / 365.25) : null
            };
        }
    }
}
