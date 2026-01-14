using System;

namespace AddressBookSystem
{
    // Utility class for Address Book operations
    class AddressBook
    {
        // UC-1: Add a new contact
        public void AddContact(ContactPerson person)
        {
            Console.WriteLine("\nContact added successfully!");
            DisplayContact(person);
        }

        // Display contact details
        private void DisplayContact(ContactPerson person)
        {
            Console.WriteLine("\n--- Contact Details ---");
            Console.WriteLine($"Name   : {person.FirstName} {person.LastName}");
            Console.WriteLine($"Address: {person.Address}");
            Console.WriteLine($"City   : {person.City}");
            Console.WriteLine($"State  : {person.State}");
            Console.WriteLine($"ZIP    : {person.Zip}");
            Console.WriteLine($"Phone  : {person.PhoneNumber}");
            Console.WriteLine($"Email  : {person.Email}");
        }
    }
}
