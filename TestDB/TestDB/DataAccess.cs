using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace TestDB
{
    internal class DataAccess
    {
        public static List<PersonModel> loadPeople()
        {
            using(IDbConnection connection = new SQLiteConnection(loadConnectionString()))
            {
                List<PersonModel> resultSet = connection.Query<PersonModel>("SELECT * FROM Person").ToList();
                return resultSet;
            }
        }


        public static void savePerson(PersonModel newPerson)
        {
            using (IDbConnection connection = new SQLiteConnection(loadConnectionString()))
            {
                connection.Execute("INSERT INTO Person (Name, Age) VALUES (@Name, @Age)", newPerson);
            }
        }

        private static string loadConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["Default"].ConnectionString;
        }
    }
}
