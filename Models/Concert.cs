namespace Taller_HU2.Models;

public class Concert
{
    public int Id { get; set; }

    public Concert()
    {
        Id = concertCterID.nextID();
    }
    public string name { get; set; } 
    public string description { get; set; }
    public DateTime date { get; set; }
}

public class concertCterID
{
    public static int counter = 0;

    public static int nextID()
    {
        counter++;
        return counter;
    }
}