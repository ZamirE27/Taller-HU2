namespace Taller_HU2.Models;

public class Client
{
    public int Id { get; set; }

    public Client()
    {
        Id = clientCterID.nextID();
    }
    public string name { get; set; }
    public string last_name { get; set; }
    public string email { get; set; }
    public string phone { get; set; }
    
    
    
}
public class clientCterID
{
    public static int counter = 0;

    public static int nextID()
    {
        counter++;
        return counter;
    }
}