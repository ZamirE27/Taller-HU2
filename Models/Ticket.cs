namespace Taller_HU2.Models;

public class Ticket
{
    public int Id { get; set; }

    public Ticket()
    {
        Id = ticketCterID.nextID();
    }
    public int ClientId { get; set; }
    public int ConcertId { get; set; }
    public double price { get; set; }
    
}

public class ticketCterID
{
    public static int counter = 0;

    public static int nextID()
    {
        counter++;
        return counter;
    }
}

