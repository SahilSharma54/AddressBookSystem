using System;

namespace AddressBookSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Address Book Program");

            AddressBook addressBook = new AddressBook();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nMenu");
                Console.WriteLine("1. Add Contact");
                Console.WriteLine("2. Exit");
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddContactMenu(addressBook);
                        break;

                    case 2:
                        exit = true;
                        Console.WriteLine("Exiting Address Book...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        // Method to take contact details from console
        static void AddContactMenu(AddressBook addressBook)
        {
            Console.Write("Enter First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Enter Address: ");
            string address = Console.ReadLine();

            Console.Write("Enter City: ");
            string city = Console.ReadLine();

            Console.Write("Enter State: ");
            string state = Console.ReadLine();

            Console.Write("Enter ZIP: ");
            string zip = Console.ReadLine();

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            ContactPerson person = new ContactPerson(
                firstName, lastName, address,
                city, state, zip, phone, email
            );

            addressBook.AddContact(person);
        }
    }
}
