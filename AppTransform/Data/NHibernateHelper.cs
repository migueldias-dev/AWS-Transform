using System.IO;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Mapping.ByCode;

namespace AppTransform.Data
{
    public static class NHibernateHelper
    {
        private static ISessionFactory _sessionFactory;

        public static ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                {
                    var configuration = new Configuration();
                    var databasePath = Path.Combine(Directory.GetCurrentDirectory(),"app.db");
                    
                    configuration.DataBaseIntegration(db =>
                    {
                        db.ConnectionString = $"Data Source={databasePath}";
                        db.Dialect<SQLiteDialect>();
                        db.Driver<NHibernate.Driver.SQLite20Driver>();
                    });

                    var mapper = new ModelMapper();
                    mapper.AddMapping<Mappings.PersonMap>();
                    configuration.AddMapping(mapper.CompileMappingForAllExplicitlyAddedEntities());
                    _sessionFactory = configuration.BuildSessionFactory();
                }
                return _sessionFactory;
            }
        }

        public static ISession OpenSession()
        {
            return SessionFactory.OpenSession();
        }
    }
}