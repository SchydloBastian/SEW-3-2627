namespace Paketdienst;

public class Tour
{
    private readonly List<Sendung> sendungen = new();

    public string Bezeichnung { get; }
    public int MaxSendungen { get; }

    public Tour(string bezeichnung, int maxSendungen)
    {
        Bezeichnung = bezeichnung;
        MaxSendungen = maxSendungen;
    }

    public IReadOnlyList<Sendung> Sendungen
    {
        get { return sendungen.AsReadOnly(); }
    }

    public bool Einladen(Sendung sendung)
    {
        if (sendung.IstZugeteilt || sendungen.Count >= MaxSendungen)
        {
            return false;
        }

        sendungen.Add(sendung);
        sendung.Tour = this;
        return true;
    }

    public bool Zustellen(Sendung sendung)
    {
        if (sendung.Tour != this)
        {
            return false;
        }

        sendungen.Remove(sendung);
        sendung.Tour = null;
        return true;
    }

    public decimal BerechneGesamtporto()
    {
        decimal summe = 0;

        foreach (Sendung sendung in sendungen)
        {
            summe += sendung.BerechnePorto();
        }

        return summe;
    }
}
