using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp8.Models;

namespace ConsoleApp8.Data
{
    public class AppDbContext
    {
        public static List<Contact> Contacts = new List<Contact>()
        {
            new Contact { Id = 1, Name = "Ferhad", Surname = "Salayev", PhoneNumber = "0505553424"},
            new Contact { Id = 2, Name = "Robert", Surname = "Downey", PhoneNumber = "0504444334"},
            new Contact { Id = 3, Name = "Ishida", Surname = "Sui", PhoneNumber = "0706665576" }
        };
    }
}
