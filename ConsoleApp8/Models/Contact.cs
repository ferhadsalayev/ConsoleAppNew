using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8.Models
{
  
    public class Contact : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PhoneNumber { get; set; }

        
        public Contact(string name, string surname, string phoneNum)
        {
            Name = name;
            Surname = surname;
            PhoneNumber = phoneNum;
        }

        
        public Contact() { }
    }
}
