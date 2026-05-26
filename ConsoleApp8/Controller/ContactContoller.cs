using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ConsoleApp8.Models;
using ConsoleApp8.Service.İnterface;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp8.Controller
{
    public class ContactContoller
    {
        private readonly ContactService _service = new ContactService();
        public void Add()
        {
            Console.WriteLine("Name: "); string name = Console.ReadLine();
            Console.WriteLine("Surname: "); string surname = Console.ReadLine();
            Console.WriteLine("PhoneNum: "); string phonenum = Console.ReadLine();
            _service.Add(new Contact(name, surname, phonenum));
            Console.WriteLine("success: ");

        }
        public void ListAll()
        {
            Console.WriteLine("1: A-Z, 2: Z-A");
            var list = _service.GetAll(Console.ReadLine() == "1");
            foreach (var c in list) Console.WriteLine($"{c.Name} {c.Surname} {c.PhoneNumber}");
        }

        public void Delete()
        {
            Console.WriteLine("Name/surname to be deleted");

            if (_service.Delete(Console.ReadLine()!))
                Console.WriteLine("Deleted");
            else
                Console.WriteLine("Not Found");

        }

    }

} 
