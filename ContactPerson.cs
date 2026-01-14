using System;

namespace AddressBookSystem
{
    // Model class to store contact details
    class ContactPerson
    {
        // Properties (Encapsulation)
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        // Constructor
        public ContactPerson(string firstName, string lastName,
                             string address, string city,
                             string state, string zip,
                             string phoneNumber, string email)
        {
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            City = city;
            State = state;
            Zip = zip;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }
}
