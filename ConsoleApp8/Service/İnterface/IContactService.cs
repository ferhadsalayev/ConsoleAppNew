using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp8.Models;

namespace ConsoleApp8.Service.Interface
{
    public interface IContactService
    {
        void Add(Contact contact);
        bool Delete(string nameOrSurname);
        bool Update(string nameOrSurname, string newNumber);
        List<Contact> GetAll(bool isAscending);
        List<Contact> Search(string keyword);
       
    }
}
