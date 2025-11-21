public class Player
{
    public Player(string name, DateOnly birthday)
    {
        Name = name;
        Birthday = birthday;
    }

    public string Name {get; set;}
    public DateOnly Birthday {get; set;}
    public long PlayerUid {get; private set;}
    public DateTime PlayerUidvalidUntil {get; set;}

    public bool UpdatePlayerUid(long uidNumber)
    {
        if (uidNumber < 10_000_000 && PlayerUidvalidUntil < DateTime.Now)
        {
            return false;
        }

        PlayerUid = uidNumber;
        return true;
    }

    public void PrintDriverDetails()
    {
        Console.WriteLine(Name, Birthday, PlayerUid, PlayerUidvalidUntil);
    }
}