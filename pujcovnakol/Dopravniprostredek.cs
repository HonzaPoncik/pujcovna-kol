public abstract class DopravniProstredek : IVypujcitelne, IOcenitelne
{
    public string Nazev { get; }
    public bool JeVypujceny { get; private set; }

    protected DopravniProstredek(string nazev)
    {
        Nazev = nazev;
        JeVypujceny = false;
    }

    public bool Vypujcit()
    {
        if (JeVypujceny)
        {
            return false;
        }
        JeVypujceny = true;
        return true;
    }
    {
        
        
    }
    } 