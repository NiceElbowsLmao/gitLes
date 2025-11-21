public class Warrior
{
    public Warrior(string naam, int hp, int kracht)
    {
        Naam = naam;
        Hp = hp;
        Kracht = kracht;
    }

    public required string Naam {get; set;}
    public int Hp {get; set;}
    public int Kracht {get; set;}
    public bool Leven {get; private set;}

    public int TakeDamage(int damage)
    {
        int newHp = Hp - damage;

        while (newHp < 0)
        {
            newHp++;
        }

        return Hp = newHp;
    }

    public int healing(int heal)
    {
        int healedHp = Hp + heal;

        while (healedHp > 100)
        {
            healedHp--;
        }

        return Hp = healedHp;
    }

    public bool IsAlive()
    {
        if (Hp <= 0)
        {
            return Leven = false;
        }
        else
        {
            return Leven = true;
        }
    }
}