namespace Hotelmanagement;

public class Buchung : IVerrechenbar
{
    private readonly Zimmer zimmer;
    private readonly Gast gast;
    public DateTime Anreise { get; }
    public int Naechte { get; }
    public int Personen { get; }

    public DateTime Abreise
    {
        get { return Anreise.AddDays(Naechte); }
    }

    public Gast Gast
    {
        get { return gast; }
    }

    public Zimmer Zimmer
    {
        get { return zimmer; }
    }

    public Buchung(Gast gast, Zimmer zimmer, DateTime anreise, int naechte, int personen)
    {
        if (gast == null)
        {
            throw new ArgumentNullException("Sie müssen die Gast-Anzahl angeben!");
        }
        if (zimmer == null)
        {
            throw new ArgumentNullException("Sie müssen das Zimmer angeben!");
        }

        Anreise = anreise;
        Naechte = naechte;
        Personen = personen;
    }

    public string Bezeichnung
    {
        get { return $"{Naechte} Nächte, Zimmer {Zimmer.Nummer}"; }
    }

    public decimal BerechneBetrag()
    {
        decimal betrag = Naechte * Zimmer.BerechneNachtpreis(Personen);
        if (Naechte >= 7)
        {
            betrag *= 0.9m; 
        }
        return betrag;
    }
    interface IVerrechenbar
    {
        string Bezeichnung { get; }
        decimal BerechneBetrag();   
    }
    
    
}
