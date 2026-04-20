using System.Security.Cryptography.X509Certificates;

namespace phone_book;
public class ContactService
{
    private List<Contact> _contacts =  new List<Contact>();
    public ContactService()
    {
        _contacts.Add(new Contact("Ali", "Çavuş", "055553434343"));
        _contacts.Add(new Contact("Emel", "Işık", "05543434003"));
        _contacts.Add(new Contact("Ahmet", "Kır", "055411111111"));
        _contacts.Add(new Contact("Duru", "Kırmızı", "05556666666"));
        _contacts.Add(new Contact("Teoman", "Bilge", "055203333000"));
    }
    
    public void AddContact()
    {
        Console.WriteLine("Please enter name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Please enter lastname: ");
        string lastName = Console.ReadLine();

        Console.WriteLine("Please enter phone number: ");
        string phoneNumber = Console.ReadLine();

        Contact newContact = new Contact(name, lastName, phoneNumber);
        _contacts.Add(newContact);
        Console.WriteLine("Contact added successfully");
    }
    public void DeleteContact()
    {
        Console.WriteLine("Enter the name or lastname of the person to delete");
        string searchingContact = Console.ReadLine();

        var person = _contacts.FirstOrDefault(x => 
        x.Name.Equals(searchingContact, StringComparison.OrdinalIgnoreCase) || 
        x.LastName.Equals(searchingContact, StringComparison.OrdinalIgnoreCase));

        if(person == null)
        {
            Console.WriteLine("User not found.");
            Console.WriteLine("1) Cancel");
            Console.WriteLine("2) Try again");

            string selection = Console.ReadLine();
            if(selection == "2")
            {
                DeleteContact();
            }
            return;
        }
        Console.WriteLine($"Are you sure you want to delete {person.Name} {person.LastName}? (Y/N)");
        string answer = Console.ReadLine();
        if(answer.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            _contacts.Remove(person);
            Console.WriteLine("Contact deleted successfully.");
        } else
        {
            Console.WriteLine("Deletion cancelled.");
        }

        
    }
    public void UpdateContact()
    {
        Console.WriteLine("Enter the name or lastname of the person to update:");
        string searchingContact = Console.ReadLine();

        var person = _contacts.FirstOrDefault(x => x.Name.Equals(searchingContact, StringComparison.OrdinalIgnoreCase) ||
        x.LastName.Equals(searchingContact, StringComparison.OrdinalIgnoreCase));
        if(person == null)
        {
            Console.WriteLine("User not found.");
            Console.WriteLine("(1) Cancel");
            Console.WriteLine("(2) Try again");

            string selection = Console.ReadLine();
            if(selection == "2")
            {
                UpdateContact();
            }
            return;
        }
        Console.WriteLine($"Updating: {person.Name} {person.LastName}");

        Console.WriteLine("Enter new name (leave empty to keep current):");
        string newName = Console.ReadLine();

        Console.WriteLine("Enter new lastname (leave empty to keep current):");
        string newLastName = Console.ReadLine();

        Console.WriteLine("Enter new phone number (leave empty to keep current):");
        string newPhone = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(newName))
            person.Name = newName;

        if (!string.IsNullOrWhiteSpace(newLastName))
            person.LastName = newLastName;

        if (!string.IsNullOrWhiteSpace(newPhone))
            person.PhoneNumber = newPhone;

        Console.WriteLine("Contact updated successfully.");


    }
    public void ListContacts()
    {
        if (_contacts.Count == 0)
    {
        Console.WriteLine("There are no contacts.");
        return;
    }

    Console.WriteLine("Select sorting option:");
    Console.WriteLine("(1) A-Z");
    Console.WriteLine("(2) Z-A");

    string choice = Console.ReadLine();

    var sortedList = new List<Contact>();

    if (choice == "1")
    {
        sortedList = _contacts
            .OrderBy(x => x.Name)
            .ThenBy(x => x.LastName)
            .ToList();
    }
    else if (choice == "2")
    {
        sortedList = _contacts
            .OrderByDescending(x => x.Name)
            .ThenByDescending(x => x.LastName)
            .ToList();
    }
    else
    {
        Console.WriteLine("Invalid selection.");
        return;
    }

    Console.WriteLine("----- CONTACT LIST -----");

    foreach (var c in sortedList)
    {
        Console.WriteLine($"Name: {c.Name}");
        Console.WriteLine($"Lastname: {c.LastName}");
        Console.WriteLine($"Phone: {c.PhoneNumber}");
        Console.WriteLine("------------------------");
    }
    }
    public void SearchContacts()
    {
        Console.WriteLine("Enter name or lastname:");
        string keyword = Console.ReadLine();

        List<Contact> results = new List<Contact>();
        results = _contacts
        .Where(x => 
            x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            x.LastName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("No matching contacts found.");
            return;
        }

        Console.WriteLine("----- SEARCH RESULTS -----");

        foreach (var c in results)
        {
            Console.WriteLine($"Name: {c.Name}");
            Console.WriteLine($"Lastname: {c.LastName}");
            Console.WriteLine($"Phone: {c.PhoneNumber}");
            Console.WriteLine("--------------------------");
        }
    }
}