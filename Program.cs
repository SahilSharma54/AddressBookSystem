using System;

namespace AddressBookSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            AddressBook addressBook = new AddressBook();
            bool exit = false;

            Console.WriteLine("Welcome to Address Book Program");

            while (!exit)
            {
                Console.WriteLine("\nMenu");
                Console.WriteLine("1. Add Contact");
                Console.WriteLine("2. Edit Contact");
                Console.WriteLine("3. Delete Contact");
                Console.WriteLine("4. Display All Contacts");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddContactMenu(addressBook);
                        break;

                    case 2:
                        Console.Write("Enter First Name to Edit: ");
                        addressBook.EditContact(Console.ReadLine());
                        break;

                    case 3:
                        Console.Write("Enter First Name to Delete: ");
                        addressBook.DeleteContact(Console.ReadLine());
                        break;

                    case 4:
                        addressBook.DisplayAllContacts();
                        break;

                    case 5:
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void AddContactMenu(AddressBook addressBook)
        {
            Console.Write("First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("State: ");
            string state = Console.ReadLine();

            Console.Write("ZIP: ");
            string zip = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            ContactPerson person = new ContactPerson(
                firstName, lastName, address, city,
                state, zip, phone, email
            );

            addressBook.AddContact(person);
        }
    }
}
