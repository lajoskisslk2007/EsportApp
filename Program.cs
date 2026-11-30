using EsportApp;
using System.Globalization;

List<Jatekos> jatekosok = new List<Jatekos>();

foreach(string sor in File.ReadAllLines("jatekos.txt").Skip(1))
{
    string[] adatok = sor.Split('|');
    string azonosito = adatok[0];
    string jatekosnev = adatok[1];
    string csapat = adatok[2];
    string jatek = adatok[3];
    int pontszam =int.Parse( adatok[4]);
    int gyozelmek= int.Parse(adatok[5]);
    bool aktiv = adatok[6] == "true";
    Jatekos jatekos = new Jatekos(azonosito, jatekosnev, csapat, jatek, pontszam, gyozelmek, aktiv);
    jatekosok.Add(jatekos);
}
int aktivjatekosokszama = jatekosok.Where(j => j.Aktiv && j.Pontszam >=2500).Count();
Console.WriteLine($"1.aktiv játékosok száma: {aktivjatekosokszama}");
var egyedijatekok = jatekosok.Select(j => j.Jatek).Distinct();
Console.WriteLine($"Egyedi játékok:{string.Join(",",egyedijatekok)}");
var top3jatekosok = jatekosok.OrderByDescending(j => j.Pontszam).Take(3);
foreach(var jatekos in top3jatekosok)
{
    Console.WriteLine(jatekos);
}

Console.WriteLine();
