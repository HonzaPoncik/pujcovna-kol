var kolo = new JizdniKolo("Kolo");
var ekolo = new Elektrokolo("E-kolo", 15);
IVypujcitelne vk = kolo, ve = ekolo;
IOcenitelne ck = kolo, ce = ekolo;

Console.WriteLine($"{ck.SpocitejCenu(3)}, {ce.SpocitejCenu(3)}, {!kolo.JeVypujceny && !ekolo.JeVypujceny}");
Console.WriteLine($"{ve.Vypujcit()}, {!ekolo.JeVypujceny}");
Console.WriteLine($"{ekolo.Dobij(5)}, {ve.Vypujcit()}");
Console.WriteLine($"{ve.Vypujcit()}, {ekolo.Dobij(10)}, {ekolo.NabitiBaterie}");
Console.WriteLine($"{ve.Vratit()}, {ve.Vratit()}");
Console.WriteLine($"{ekolo.Dobij(81)}, {ekolo.Dobij(80)}, {ekolo.NabitiBaterie}");