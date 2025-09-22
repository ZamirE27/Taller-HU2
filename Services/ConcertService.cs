using System.Net.Mail;
using Taller_HU2.Models;

namespace Taller_HU2.Menus.Services;

public class ConcertService
{
    public List<Concert> concerts = new List<Concert>();

    public void createConcert()
    {
        string name, description, validDate, response;
        DateTime date;
        while (true)
        {
            while (true)
            {
                Console.Write("Enter the Concert's Name: ");
                name = Console.ReadLine()?.Trim().ToLower();
                if (name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(name))
                {
                    break;
                }

                Console.WriteLine("Invalid Concert's Name, please try again");
            }

            while (true)
            {
                Console.Write("Enter the Concert description: ");
                description = Console.ReadLine()?.Trim().ToLower();
                if (description.All(char.IsLetter) && !String.IsNullOrWhiteSpace(description))
                {
                    break;
                }

                Console.WriteLine("Invalid Concert description, please try again");
            }

            while (true)
            {

                Console.Write("Enter the Concert's date: (YYYY-MM-DD) ");
                validDate = Console.ReadLine()?.Trim();

                if (DateTime.TryParse(validDate, out date))
                {
                    break;
                }

                Console.WriteLine("Invalid Concert's date, please try again");
            }

            concerts.Add(new Concert
                { Id = concertCterID.nextID(), name = name, description = description, date = date });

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

    }

    public List<Concert> getConcerts()
    {
        bool showed = false;
        var concert = from c in concerts select c;
        foreach (var c in concert)
        {
            if (!showed)
            {
                Console.WriteLine("concerts found.");
                Console.WriteLine(
                    "{0,-15} {1,-15} {2,-25}",
                    "Name", "Description", "Date"
                );
                showed = true;
            }

            Console.WriteLine(
                "{0,-15} {1,-15} {2,-25}",
                c.name, c.description, c.date
            );
        }

        return concerts;
    }

    public void getConcert(string name)
    {
        while (true)
        {
            var concert = from c in concerts where (c.name == name) select c;
            if (!concert.Any())
            {
                Console.WriteLine("Concert not found");

                Console.WriteLine("Would you like to try again?");
                string response = Console.ReadLine()?.Trim().ToLower();

                if (response == "yes" || response == "y")
                {
                    while (true)
                    {
                        Console.WriteLine("Enter Concert's name");
                        name = Console.ReadLine().Trim().ToLower();
                        if (name.All(char.IsLetter) && !String.IsNullOrWhiteSpace(name))
                        {
                            break;
                        }

                        Console.WriteLine("Invalid client name, please try again");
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
                foreach (var c in concert)
                {
                    if (!showed)
                    {
                        Console.WriteLine("Concert found.");
                        Console.WriteLine(
                            "{0,-15} {1,-15} {2,-25}",
                            "Name", "Description", "Date"
                        );
                        showed = true;
                    }

                    Console.WriteLine(
                        "{0,-15} {1,-55} {2,-15}",
                        c.name, c.description, c.date
                    );
                }

                break;
            }
        }

    }

    public void updateConcert()
    {

        while (true)
        {
            string CurrentlyName, Newname, Newdescription, NewValidDate, response, option;
            DateTime newDate;
            while (true)
            {
                Console.Write("Enter the concerts's Name that you want to edit: ");
                CurrentlyName = Console.ReadLine()?.Trim().ToLower();
                if (CurrentlyName.All(char.IsLetter) && !String.IsNullOrWhiteSpace(CurrentlyName))
                {
                    break;
                }

                Console.WriteLine("Invalid concerts name, please try again");
            }

            var concert = concerts.FirstOrDefault(x => x.name == CurrentlyName);
            if (concert != null)
            {
                Console.WriteLine("concert found");
            }
            else
            {
                Console.WriteLine("Concert not found, try again");
                continue;
            }

            Console.WriteLine("What do you want to edit?");
            Console.WriteLine("1): Name");
            Console.WriteLine("2): Description");
            Console.WriteLine("3): Date");
            option = Console.ReadLine()?.Trim().ToLower();
            switch (option)
            {
                case "1" or "Name":
                    while (true)
                    {
                        Console.Write("Enter the new concerts Name that you want to edit: ");
                        Newname = Console.ReadLine()?.Trim().ToLower();
                        if (Newname.All(char.IsLetter) && !String.IsNullOrWhiteSpace(Newname))
                        {
                            concert.name = Newname;
                            Console.WriteLine("Concert name has been successfully Edited");
                            break;
                        }

                        Console.WriteLine("Invalid concerts name, please try again");
                    }

                    break;
                case "2" or "Description":
                    while (true)
                    {
                        Console.Write("Enter the new Concert last name: ");
                        Newdescription = Console.ReadLine()?.Trim().ToLower();
                        if (Newdescription.All(char.IsLetter) && !String.IsNullOrWhiteSpace(Newdescription))
                        {
                            concert.description = Newdescription;
                            Console.WriteLine("Concert description has been successfully Edited");
                            break;
                        }

                        Console.WriteLine("Invalid Concert description please try again");
                    }

                    break;
                case "3" or "Date":
                    while (true)
                    {
                        Console.Write("Enter the Concert's date: (YYYY-MM-DD) ");
                        NewValidDate = Console.ReadLine()?.Trim();

                        if (DateTime.TryParse(NewValidDate, out newDate))
                        {
                            break;
                        }

                        Console.WriteLine("Invalid Concert's date, please try again");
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

    public void deleteConcert()
    {
        string currentlyname, response;
        while (true)
        {
            Console.Write("Enter the concert's name that you want to delete: ");
            currentlyname = Console.ReadLine()?.Trim().ToLower();
            if (currentlyname.All(char.IsLetter) && !String.IsNullOrWhiteSpace(currentlyname))
            {
                while (true)
                {
                    var concert = concerts.FirstOrDefault(x => x.name == currentlyname);
                    if (concert != null)
                    {
                        concerts.Remove(concert);
                        Console.WriteLine("Concert has been deleted");
                        break;
                    }

                    Console.WriteLine("Concert not found, please try again");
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