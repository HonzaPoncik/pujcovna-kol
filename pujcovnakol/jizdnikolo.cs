class JizdniKolo(string nazev) : DopravniProstredek(nazev)
{
    public override decimal SpocitejCenu(int pocetHodin) => pocetHodin > 0 ? pocetHodin * 50m : 0m;
}