using System.Collections.Generic;
using ModelLibrary.Models;

namespace AppTransform.Services
{
    public interface IPersonService
    {
        List<Person> GetAll();
        Person GetById(int id);
        void Save(Person person);
        void Delete(int id);
    }
}