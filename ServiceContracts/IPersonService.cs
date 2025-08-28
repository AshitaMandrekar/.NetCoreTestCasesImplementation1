using System;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IPersonService
    {
        PersonAddResponse AddPerson(PersonAddRequest? personAddRequest);
        List<PersonAddResponse> GetAllPersons();
    }
}
