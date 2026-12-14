

using System.Globalization;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Tour
{

    public string Nev { get; set; }
    public string Hegyseg { get; set; }
    public DateTime Datum { get; set; }
    public double Tav { get; set; }
    public int Szint { get; set; }
    public int Letszam { get; set; }
    public string Vezeto { get; set; }

    public Tour(string line)
    {
        string[] parts = line.Split(',');

        Nev = parts[0];
        Hegyseg = parts[1];
        Datum = DateTime.Parse(parts[2]);
        Tav = double.Parse(parts[3], CultureInfo.InvariantCulture);
        Szint = int.Parse(parts[4]);
        Letszam = int.Parse(parts[5]);
        Vezeto = parts[6];
    }
    public override string ToString()
    {
        return $"{Nev} ({Hegyseg}), {Datum:yyyy.MM.dd.}, {Tav:0.0} km, {Szint} m szint, {Letszam} fő, túravezető: {Vezeto}";
    }
}