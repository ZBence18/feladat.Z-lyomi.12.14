const string FilePath = "..\\..\\..\\data\\tours.csv";
List<Tour> tours = [];
using StreamReader reader = new(FilePath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));

var f03 = tours.MaxBy(t => t.Tav);
Console.WriteLine($"Leghosszabb túra:{f03}");

var f01 = tours.Count();
Console.WriteLine($"Összesen {f01} túrát szerveztek");

var f02 = tours.Sum(t => t.Letszam);
Console.WriteLine($"Eddig {f02} túráztak");

var f04 = tours.Average(t => ((float)t.Tav));
Console.WriteLine($"Túrák átlagos hossza:{f04}km");

var f06 = tours
    .Where(t => t.Tav <= 10)
    .OrderBy(t => t.Tav);
foreach (var tour in f06)
    Console.WriteLine($"A 10km alatti túrák neve{tour.Nev}, és táv:{tour.Tav}km");

var f05 = tours.Count(t => t.Letszam > 30);
Console.WriteLine($"Eddig 30főnél többen {f05} túra volt");

// Hegységenként hány túra volt? Darabszám szerint csökkenő sorrendben írd ki, egyenlő darabszámnál a hegység neve szerint ábécérendben!

var f07 = tours
    .GroupBy(t => t.Hegyseg)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);
foreach (var group in f07)
{
    Console.WriteLine($"Hegységenként túrák \t {group.Key}: {group.Count()}db");
}
//Hegységenként hány résztvevő volt összesen? A résztvevők száma szerint csökkenő sorrendben írd ki!

var f08 = tours
    .GroupBy(t => t.Hegyseg)
    .OrderByDescending(g => g.Sum(t => t.Letszam));
foreach (var group in f07)
{
    Console.WriteLine($"Hegységenként  \t {group.Key}: {group.Sum(t => t.Letszam)}fő");
}
//Túravezetőnként melyik volt a leghosszabb túra? Írd ki a túravezető nevét, a túra nevét és hosszát, a túravezető neve szerint ábécérendben!

var f09 = tours
    .GroupBy(t => t.Vezeto)
    .OrderBy(g => g.Key);
foreach (var group in f09)
{
    var top = group.MaxBy(t => t.Tav)!;
    Console.WriteLine($"Hegységenként  \t {group.Key}: {top.Nev} ({top.Tav:0.0}km)");
}