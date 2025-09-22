using System.Net.Mail;
using System.Runtime.Versioning;
using Taller_HU2.Models;

namespace Taller_HU2.Menus.Services;

public class ClientService
{
    public List<Client> clients = new List<Client>();

    public void createClient(string name, string last_name, string email, string phone)
    {
        clients.Add(new Client { Id = clientCterID.nextID(),  name = name, last_name = last_name, email = email, phone = phone});
    }

    public List<Client> getClients()
    {
        bool showed = false;
        var client = from c in  clients select c;
        foreach (var c in client)
        {
            if (!showed)
            {
                Console.WriteLine("Clients found.");
                Console.WriteLine(
                    "{0,-15} {1,-15} {2,-25} {3,-15}",
                    "Name", "Last name", "Email", "Phone"
                );
                showed = true;
            }
            Console.WriteLine(
                "{0,-15} {1,-15} {2,-25} {3,-15}",
                c.name, c.last_name, c.email, c.phone
            );
        }
        return clients;
    }

    public void getClient(string name, string last_name)
    {
        while (true)
        {
            var client = from c in  clients where (c.name == name && c.last_name == last_name) select c;
            if (!client.Any())
            {
                Console.WriteLine("Client not found");
                
                Console.WriteLine("Would you like to try again?");
                string response = Console.ReadLine()?.Trim().ToLower();

                if (response == "yes" || response == "y")
                {
                    while (true)
                    {
                        Console.WriteLine("Enter Client's name");
                        name = Console.ReadLine().Trim().ToLower();
                        if (name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(name))
                        {
                            break;
                        }
                        Console.WriteLine("Invalid client name, please try again");
                    }
                    while (true)
                    {
                        Console.WriteLine("Enter Client's name");
                        last_name = Console.ReadLine().Trim().ToLower();
                        if (last_name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(last_name))
                        {
                            break;
                        }
                        Console.WriteLine("Invalid client last name, please try again");
                    }
                    continue;
                }
                else if (response == "no" || response == "n")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Incorrect answer, try again");
                    continue;
                }
            }
            else
            {
                bool showed = false;
                foreach (var c in client)
                {
                    if (!showed)
                    {
                        Console.WriteLine("Client found.");
                        Console.WriteLine(
                            "{0,-15} {1,-15} {2,-25} {3,-15}",
                            "Name", "Last name", "Email", "Phone"
                        );
                        showed = true;
                    }
                    Console.WriteLine(
                        "{0,-15} {1,-15} {2,-25} {3,-15}",
                        c.name, c.last_name, c.email, c.phone
                    );
                }

                break;
            }
        }

    }
    
    
    public void updateClient()
    {
        
        while (true)
        {
            string  CurrentlyName, Newname, Newlast_name, Newemail, Newphone, response, option;
            while (true)
            {
                Console.Write("Enter the client's Name that you want to edit: ");
                CurrentlyName = Console.ReadLine()?.Trim().ToLower();
                if (CurrentlyName.All(char.IsLetter) && !String.IsNullOrWhiteSpace(CurrentlyName))
                {
                    break;
                }
                Console.WriteLine("Invalid client name, please try again");
            }
            var client =  clients.FirstOrDefault(x => x.name == CurrentlyName);
            if (client != null)
            {
                Console.WriteLine("client found");
            }
            else
            {
                Console.WriteLine("Client not found, try again");
                continue;
            }
            
            Console.WriteLine("What do you want to edit?");
            Console.WriteLine("1): Name");
            Console.WriteLine("2): Last name");
            Console.WriteLine("3): Email");
            Console.WriteLine("4): Phone Number");
            option = Console.ReadLine()?.Trim().ToLower();
            switch (option)
            {
                case "1" or "Name":
                    while (true)
                    {
                        Console.Write("Enter the new client Name that you want to edit: ");
                        Newname = Console.ReadLine()?.Trim().ToLower();
                        if (Newname.All(char.IsLetter) && !String.IsNullOrWhiteSpace(Newname))
                        {
                            client.name = Newname;
                            Console.WriteLine("Client name has been successfully Edited");
                            break;
                        }
                        Console.WriteLine("Invalid client name, please try again");
                    }
                    break;
                case "2" or "Last name":
                    while (true)
                    {
                        Console.Write("Enter the new Client last name: ");
                        Newlast_name = Console.ReadLine()?.Trim().ToLower();
                        if (Newlast_name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(Newlast_name))
                        {
                            client.last_name = Newlast_name;
                            Console.WriteLine("Client last name has been successfully Edited");
                            break;
                        }
                        Console.WriteLine("Invalid client last name, please try again");
                    }
                    break;
                case "3" or "Email":
                    while (true)
                    {

                        Console.Write("Enter the new Client's email: ");
                        Newemail = Console.ReadLine()?.Trim().ToLower();
                        try
                        {
                            var mail = new MailAddress(Newemail);
                            client.email = Newemail;
                            Console.WriteLine("Client email has been successfully Edited");
                            break;

                        }
                        catch
                        {
                            Console.WriteLine("Invalid email address, please try again");
                        }
                    }
                    break;
                case "4" or "Phone":
                    while (true)
                    {
                        Console.Write("Enter the new Client's Phone number: ");
                        Newphone = Console.ReadLine()?.Trim().ToLower();
                        if (Newphone.All(char.IsDigit) && !String.IsNullOrWhiteSpace(Newphone))
                        {
                            client.phone = Newphone;
                            Console.WriteLine("Client phone has been successfully Edited");
                            break;
                        }
                        Console.WriteLine("Invalid client phone number, please try again");
                    }
                    break;
            }
            while (true)
            {
                Console.WriteLine("Do you want to edit another one? (y/n)");
                response = Console.ReadLine().Trim().ToLower();
                        
                if (response == "y" || response == "yes" && response.Any(char.IsLetter) &&
                    !String.IsNullOrWhiteSpace(response))
                {
                    break;
                }
                else if (response == "n" || response == "no" && response.Any(char.IsLetter) &&
                         !string.IsNullOrWhiteSpace(response))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Incorrect answer, try again");
                }
            }

            if (response == "y" || response == "yes")
            {
                continue;
            }
            else
            {
                break;
            }
        }

    }
    public void deleteClient()
    {
        string currentlyname, response;
        while (true)
        {
            Console.Write("Enter the client's name that you want to delete: ");
            currentlyname = Console.ReadLine()?.Trim().ToLower();
            if (currentlyname.All(char.IsLetter) && !String.IsNullOrWhiteSpace(currentlyname))
            {
                while (true)
                {
                    var client = clients.FirstOrDefault(x => x.name == currentlyname);
                    if (client != null)
                    {
                        clients.Remove(client);
                        Console.WriteLine("Client has been deleted");
                        break;
                    }
                    Console.WriteLine("Client not found, please try again");
                }
                
                while (true)
                {
                    Console.WriteLine("Do you want to delete another one? (y/n)");
                    response = Console.ReadLine().Trim().ToLower();
                        
                    if (response == "y" || response == "yes" && response.Any(char.IsLetter) &&
                        !String.IsNullOrWhiteSpace(response))
                    {
                        break;
                    }
                    else if (response == "n" || response == "no" && response.Any(char.IsLetter) &&
                             !string.IsNullOrWhiteSpace(response))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Incorrect answer, try again");
                    }
                }

                if (response == "y" || response == "yes")
                {
                    continue;
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("Invalid format please try again");
            }

        }
    }
    
}