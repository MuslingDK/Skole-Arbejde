using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestDB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Insert name:");
            string userInput = Console.ReadLine();
            Random rand = new Random();

            PersonModel Person = new PersonModel();
            Person.Name = userInput;
            Person.Age = rand.Next(1, 100);
            DataAccess.savePerson(Person);
            List<PersonModel> result = DataAccess.loadPeople();
            for (int i = 0; i < result.Count; i++)
            {
                Console.WriteLine(result[i].Name + " " + result[i].Age);
            }
        }
    }
}
