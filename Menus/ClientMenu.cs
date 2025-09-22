using System.Net.Mail;
using Taller_HU2.Menus.Services;

namespace Taller_HU2.Menus;

public class ClientMenu
{
    public ClientService clientService =  new ClientService();

    public void showClientsMenu()
    {
        while (true)
        {
            
            Console.Write("==============================");
            Console.Write("==  Client Management Menu  ==");
            Console.Write("==============================\n");
            
            Console.WriteLine("1): Register a client");
            Console.WriteLine("2): Find a client");
            Console.WriteLine("3): Show all the clients");
            Console.WriteLine("4): Update a client");
            Console.WriteLine("5): Delete a client");
            String option = Console.ReadLine().Trim().ToLower();

            switch (option)
            {
                case "1" or "Register a client":

                    while (true)
                    {
                        string name, last_name, email, phone_number, response;
                        while (true)
                        {
                            Console.Write("Enter the client Name: ");
                            name = Console.ReadLine()?.Trim().ToLower();
                            if (name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(name))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid client name, please try again");
                        }

                        while (true)
                        {
                            Console.Write("Enter the Client last name: ");
                            last_name = Console.ReadLine()?.Trim().ToLower();
                            if (last_name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(last_name))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid client last name, please try again");
                        }

                        while (true)
                        {

                            Console.Write("Enter the Client's email: ");
                            email = Console.ReadLine()?.Trim().ToLower();
                            try
                            {
                                var mail = new MailAddress(email);
                                break;

                            }
                            catch
                            {
                                Console.WriteLine("Invalid email address, please try again");
                            }
                        }

                        while (true)
                        {
                            Console.Write("Enter the Client's Phone number: ");
                            phone_number = Console.ReadLine()?.Trim().ToLower();
                            if (phone_number.All(char.IsDigit) && !String.IsNullOrWhiteSpace(phone_number))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid client phone number, please try again");
                        }
                        
                        clientService.createClient(name, last_name, email, phone_number);
                        Console.WriteLine("User has been successfully created");

                        while (true)
                        {
                            Console.WriteLine("Do you want to add another one? (y/n)");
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
                    break;
                
                case "2" or "Find a client":

                    while (true)
                    {
                        string fName, lName, response;
                        while (true)
                        {
                            Console.Write("Enter the Client's name: ");
                            fName =  Console.ReadLine().Trim().ToLower();
                            if (fName.All(char.IsLetter) && !String.IsNullOrWhiteSpace(fName))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid client name, please try again");
                        }

                        while (true)
                        {
                            Console.Write("Enter the Client's last name: ");
                            lName = Console.ReadLine().Trim().ToLower();
                            if (lName.All(char.IsLetter) && !String.IsNullOrWhiteSpace(lName))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid client last name, please try again");
                        }
                        clientService.getClient(fName, lName);

                        while (true)
                        {
                            Console.WriteLine("Do you want to look for another one? (y/n)");
                            response = Console.ReadLine().Trim().ToLower();
                            if (response == "y" || response == "yes" && response.Any(char.IsLetter))
                            {
                                break;
                            }else if (response == "n" || response == "no" && response.Any(char.IsLetter))
                            {
                                Console.Clear();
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
                    break;
                
                case "3" or "Show all the clients":
                    clientService.getClients();
                    break;
                
                case "4" or "Update a client":
                    clientService.updateClient();
                    break;
                case "5" or "Delete a client":
                    clientService.deleteClient();
                    break;
            }
            
            
        }
    }
}