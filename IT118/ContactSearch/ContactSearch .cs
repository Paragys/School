using System;
using System.Collections.Generic;

namespace ContactSearch
{
    internal class Contact
    {
        public string Name { get; private set; }
        public string Phone { get; private set; }

        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Contact> contacts = new List<Contact>
            {
                new Contact("Jamie", "123-456-7890"),
                new Contact("Brenden", "098-765-4321"),
                new Contact("Kevin", "111-222-333")
            };

            string[] namesToSearch = { "Jamie", "Micah" };

            foreach (string name in namesToSearch)
            {
                Contact? found = FindContact(contacts, name);

                if (found is null)
                {
                    Console.WriteLine($"Contact \"{name}\" not found.");
                }
                else
                {
                    Console.WriteLine($"{found.Name}: {found.Phone}");
                }
            }
        }

        static Contact? FindContact(List<Contact> contacts, string name)
        {
            foreach (Contact c in contacts)
            {
                if (c.Name.ToLower() == name.ToLower())
                {
                    return c;
                }
            }

            return null;
        }
    }
}