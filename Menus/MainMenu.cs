namespace Taller_HU2.Menus;

public class MainMenu
{
 
    public void Load()
    {
        ClientMenu clientMenu = new ClientMenu();
        ConcertMenu concertMenu = new ConcertMenu();
        Console.Write("==============================");
        Console.Write("==  Main Menu ==");
        Console.Write("==============================\n");
            
        Console.WriteLine("1): Clients Management");
        Console.WriteLine("2): Concerts Management");
        Console.WriteLine("3): Ticket Management");
        Console.WriteLine("4): Queries");
        Console.WriteLine("5): Exit");
        
        string userInput = Console.ReadLine().Trim().ToLower();
        switch (userInput)
        {
            case "1" or "Clients Management":
                clientMenu.showClientsMenu();
                break;
            case "2" or "Concerts Management":
                concertMenu.showConcertsMenu();
                break;
        }
    }
}