namespace phone_book;
public class Contact
{
    public string? Name { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }

    public Contact(string name, string lastname, string phonenumber)
    {
        Name = name;
        LastName = lastname;
        PhoneNumber = phonenumber;
    }

}
