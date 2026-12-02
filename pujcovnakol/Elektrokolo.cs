public class Elektrokolo : JizdniKolo
{
    public int NabitiBaterie { get; private set; }

    public Elektrokolo(string nazev, int nabitiBaterie) : base(nazev)
    {
        NabitiBaterie = nabitiBaterie;
    }
}