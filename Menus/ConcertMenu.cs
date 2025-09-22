using Taller_HU2.Menus.Services;

namespace Taller_HU2.Menus;

public class ConcertMenu
{
   public ConcertService concertService =  new ConcertService();

    public void showConcertsMenu()
    {
        while (true)
        {
            
            Console.Write("==============================");
            Console.Write("==  Concerts Management Menu  ==");
            Console.Write("==============================\n");
            
            Console.WriteLine("1): Register a concert");
            Console.WriteLine("2): Find a concert");
            Console.WriteLine("3): Show all the concerts");
            Console.WriteLine("4): Update a concert");
            Console.WriteLine("5): Delete a concert");
            String option = Console.ReadLine().Trim().ToLower();

            switch (option)
            {
                case "1" or "Register a concert":

                   concertService.createConcert();
                    break;
                
                case "2" or "Find a concert":

                    while (true)
                    {
                        string CName, response;
                        while (true)
                        {
                            Console.Write("Enter the Client's name: ");
                            CName =  Console.ReadLine().Trim().ToLower();
                            if (CName.All(char.IsLetter) && !String.IsNullOrWhiteSpace(CName))
                            {
                                break;
                            }
                            Console.WriteLine("Invalid Concert name, please try again");
                        }

                       
                        concertService.getConcert(CName);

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
                    concertService.getConcerts();
                    break;
                
                case "4" or "Update a client":
                    concertService.updateConcert();
                    break;
                case "5" or "Delete a client":
                    concertService.deleteConcert();
                    break;
            }
            
            
        }
    }
}