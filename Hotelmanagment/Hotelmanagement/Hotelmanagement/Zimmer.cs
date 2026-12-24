namespace Hotelmanagement;

public abstract class Zimmer
{
    private readonly List<Buchung> buchungen = new List<Buchung>();
    public int Nummer { get; }
    protected decimal Grundpreis { get; }

    public IReadOnlyList<Buchung> Buchungen
    {
        get {return buchungen.AsReadOnly();}
    }

    protected Zimmer(int nummer, decimal grundpreis)
    {
        Nummer = nummer;
        Grundpreis = grundpreis;
    }

    public abstract int MaxPersonen { get; }

    public abstract decimal BerechneNachtpreis(int personen);

    public virtual string getBeschreibung()
    {
        return $"Zimmer {Nummer} (max. {MaxPersonen} Personen)";
    }


    // TODO B1 c): Antwort als Kommentar
    // Weil maxPersonen eine abstrakte Eigenschaft ist und der Kompiler schon weiß, dass die Unterklasse 
    // diese Eigentschaft überschreiben muss und implementieren muss, also kann man sie in getBeschreibung() verwenden. 
    // Zur Laufzeit wird der Wert geliefert, der in der Unterklasse implementiert wurde. 

    public bool IstFrei(DateTime anreise, int naechte)
    {
        DateTime abreise = anreise.AddDays(naechte);
        foreach (Buchung b in buchungen)
        { 
            if (anreise <= b.Abreise && abreise >= b.Anreise)
            {
                return false;
            }
        }
        return true;
    }

    public Buchung? Buchen(Gast gast, DateTime anreise, int naechte, int personen)
    {
        if (personen <= MaxPersonen && IstFrei(anreise, naechte))
        {            
            Buchung buchung = new Buchung(gast,this, anreise, naechte, personen);
            buchungen.Add(buchung);
            return buchung;
        } 
        else
        {
            return null;
        }
    }

    public bool Stornieren(Buchung buchung)
    {
        // TODO B2 e): implementieren und Frage als Kommentar beantworten
        // Das Zimmer in der Buchung wird nicht auf null gesetzt, weil die Buchung
        // das Zimmer im Konstruktor als Pflicht-Beziehung (1..1) erhält und die
        // Eigenschaft Zimmer nur lesbar ist (kein Setter / nicht veränderbar).
        // Außerdem bleibt die Information, welches Zimmer gebucht war, für die
        // Nachvollziehbarkeit (z. B. Stornohistorie oder Abrechnung) erhalten.
        return buchungen.Remove(buchung);
    }
}
