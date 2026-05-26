using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp8.Data;
using ConsoleApp8.Models;
using ConsoleApp8.Service.Interface;

namespace ConsoleApp8.Service.İnterface
{
    public class ContactService : IContactService

    {
        public void Add(Contact contact) => AppDbContext.Contacts.Add(contact);
        public bool Delete(string nameOrSurname)
        {
            var contact = AppDbContext.Contacts.FirstOrDefault(c => c.Name.ToLower() == nameOrSurname.ToLower() ||
            c.Surname.ToLower() == nameOrSurname.ToLower());
            if (contact != null) { AppDbContext.Contacts.Remove(contact); return true; }
            return false;
        }
        public List<Contact> GetAll(bool isAscending)
        {
            return isAscending
                ? AppDbContext.Contacts.OrderBy(c => c.Name).ToList()
                : AppDbContext.Contacts.OrderByDescending(c => c.Name).ToList();

        }
        public List<Contact> Search(string keyword)
        {
            return AppDbContext.Contacts.Where(c => c.Name.Contains(keyword) || c.Surname.Contains(keyword) || c.PhoneNumber.Contains(keyword)).ToList();
        }


        public bool Update(string nameOrSurname, string newNumber)
        {
            throw new NotImplementedException();
        }
    }
}
