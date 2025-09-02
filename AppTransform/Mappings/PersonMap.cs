using AppTransform.Models;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace AppTransform.Mappings
{
    public class PersonMap : ClassMapping<Person>
    {
        public PersonMap()
        {
            Table("People");
            Id(x => x.Id, m => m.Generator(Generators.Identity));
            Property(x => x.Name, m => { m.NotNullable(true); m.Length(100); });
            Property(x => x.Email, m => { m.NotNullable(true); m.Length(150); });
            Property(x => x.Phone, m => m.Length(20));
            Property(x => x.City, m => m.Length(50));
        }
    }
}