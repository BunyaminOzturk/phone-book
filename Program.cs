namespace phone_book;

class Program
{
    static void Main(string[] args)
    {
     ContactService service = new ContactService();

        while (true)
        {
            Console.WriteLine("Please select the action you would like to perform:");
            Console.WriteLine("(1) Add new number");
            Console.WriteLine("(2) Delete existing number");
            Console.WriteLine("(3) Update existing number");
            Console.WriteLine("(4) List phonebook");
            Console.WriteLine("(5) Seach phonebook");
            Console.WriteLine("(0) Exit");

            Console.Write("Selection: ");
            string selection = Console.ReadLine();

            switch (selection)
            {
                case "1":
                    service.AddContact();
                    break;
                case "2":
                    service.DeleteContact();
                    break;
                case "3":
                    service.UpdateContact();
                    break;
                case "4":
                    service.ListContacts();
                    break;
                case "5":
                    service.SearchContacts();
                    break;
                case "0":
                    return; 
                default:
                    Console.WriteLine("Invalid selection!");
                    break;
            }
            Console.WriteLine(); 
        }
   
    }
}
