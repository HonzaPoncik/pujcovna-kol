class Elektrokolo : JizdniKolo
{
    public int NabitiBaterie { get; private set; }

    public Elektrokolo(string nazev, int nabitiBaterie) : base(nazev) =>
        NabitiBaterie = nabitiBaterie is >= 0 and <= 100 ? nabitiBaterie : throw new ArgumentOutOfRangeException();

    public override bool Vypujcit() => NabitiBaterie >= 20 && base.Vypujcit();
    public override decimal SpocitejCenu(int pocetHodin) => pocetHodin > 0 ? base.SpocitejCenu(pocetHodin) + 80m : 0m;
    public bool Dobij(int procentniBody) => procentniBody > 0 && !JeVypujceny && NabitiBaterie + procentniBody <= 100 && (NabitiBaterie += procentniBody) > 0;
}