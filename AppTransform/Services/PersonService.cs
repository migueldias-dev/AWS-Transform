using System.Collections.Generic;
using System.Linq;
using DataBridge.Context;
using ModelLibrary.Models;
using NHibernate;

namespace AppTransform.Services
{
    public class PersonService : IPersonService
    {
        public List<Person> GetAll()
        {
            using var session = NHibernateHelper.OpenSession();
            return session.Query<Person>().ToList();
        }

        public Person GetById(int id)
        {
            using var session = NHibernateHelper.OpenSession();
            return session.Get<Person>(id);
        }

        public void Save(Person person)
        {
            using var session = NHibernateHelper.OpenSession();
            using var transaction = session.BeginTransaction();
            session.SaveOrUpdate(person);
            transaction.Commit();
        }

        public void Delete(int id)
        {
            using var session = NHibernateHelper.OpenSession();
            using var transaction = session.BeginTransaction();
            var person = session.Get<Person>(id);
            if (person != null)
            {
                session.Delete(person);
                transaction.Commit();
            }
        }
    }
}