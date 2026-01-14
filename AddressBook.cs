using System;
using System.Collections.Generic;

namespace AddressBookSystem
{
    class AddressBook
    {
        // UC-4: Store multiple contacts
        private List<ContactPerson> contacts = new List<ContactPerson>();

        // UC-4: Add contact
        public void AddContact(ContactPerson person)
        {
            contacts.Add(person);
            Console.WriteLine("Contact added successfully!");
        }

        // UC-2: Edit contact using first name
        public void EditContact(string firstName)
        {
            ContactPerson person = null;

            // Simple loop to find contact
            foreach (ContactPerson p in contacts)
            {
                if (p.FirstName == firstName)
                {
                    person = p;
                    break;
                }
            }

            if (person == null)
            {
                Console.WriteLine("Contact not found.");
                return;
            }

            Console.Write("Enter New Address: ");
            person.Address = Console.ReadLine();

            Console.Write("Enter New City: ");
            person.City = Console.ReadLine();

            Console.Write("Enter New State: ");
            person.State = Console.ReadLine();

            Console.Write("Enter New ZIP: ");
            person.Zip = Console.ReadLine();

            Console.Write("Enter New Phone Number: ");
            person.PhoneNumber = Console.ReadLine();

            Console.Write("Enter New Email: ");
            person.Email = Console.ReadLine();

            Console.WriteLine("Contact updated successfully!");
        }

        // UC-3: Delete contact using first name
        public void DeleteContact(string firstName)
        {
            ContactPerson person = null;

            // Simple loop to find contact
            foreach (ContactPerson p in contacts)
            {
                if (p.FirstName == firstName)
                {
                    person = p;
                    break;
                }
            }

            if (person == null)
            {
                Console.WriteLine("Contact not found.");
                return;
            }

            contacts.Remove(person);
            Console.WriteLine("Contact deleted successfully!");
        }

        // UC-4: Display all contacts
        public void DisplayAllContacts()
        {
            if (contacts.Count == 0)
            {
                Console.WriteLine("No contacts available.");
                return;
            }

            Console.WriteLine("\n--- Address Book Contacts ---");

            foreach (ContactPerson person in contacts)
            {
                Console.WriteLine(
                    person.FirstName + " " + person.LastName +
                    " | " + person.PhoneNumber +
                    " | " + person.Email
                );
            }
        }
    }
}
