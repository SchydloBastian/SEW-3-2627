namespace Hotelmanagement;

public class Rechnung
{
    private readonly Gast _gast;
    private readonly List<IVerrechenbar> _positionen = new List<IVerrechenbar>();

    public Gast Gast
    {
        get { return _gast; }
    }

    public IReadOnlyList<IVerrechenbar> Positionen
    {
        get { return _positionen.AsReadOnly(); }
    }

    public Rechnung(Gast gast)
    {
        if (gast == null)
        {
            throw new ArgumentNullException("Sie müssen den Gast angeben!");
        }
        _gast = gast;
    }

    public bool Hinzufuegen(IVerrechenbar position)
    {
        if (position == null || _positionen.Contains(position))
        {
            return false;
        }
        _positionen.Add(position);
        return true;
    }

    public decimal BerechneSumme()
    {
        decimal summe = 0m;

        foreach (IVerrechenbar p in _positionen)
        {
            summe += p.BerechneBetrag();
        }

        if (_gast.IstStammgast)
        {
            summe *= 0.95m; 
        }

        return summe;
    }
}
