using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forms.Model
{
    public class Person
    {
        private string name = string.Empty;
        private string address = string.Empty;
        private string email = string.Empty;
        private string phone = string.Empty;
        public string Name { get => name; set => name=value; }
        public string Address { get => address; set => address = value; }
        public string Email { get => email; set => email=value; }
        public string Phone { get => phone; set => phone=value; }

        public Person()
        {
            Name = string.Empty;
            Address = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
        }

        public Person(string name, string address, string email, string phone)
        {
            Name = name;
            Address = address;
            Email = email;
            Phone = phone;
        }

        public Person(Person person)
        {
            Name = person.Name;
            Address = person.Address;
            Email = person.Email;
            Phone = person.Phone;
        }

        public override string ToString()
        {
            return name+email;
        }
    }
}
