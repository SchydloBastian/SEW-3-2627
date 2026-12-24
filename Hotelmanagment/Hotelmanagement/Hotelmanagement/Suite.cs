using System.Runtime.InteropServices.Marshalling;

namespace Hotelmanagement;

public class Suite : Zimmer
{
    public int AnzahlRaeume { get; }

    public Suite(int nummer, decimal grundpreis, int anzahlRaeume) : base(nummer, grundpreis)
    {
        AnzahlRaeume = anzahlRaeume;
    }

    public override int MaxPersonen => 2;

    public override decimal BerechneNachtpreis(int personen)
    {
        if (AnzahlRaeume == 1)
        {
            return Grundpreis;
        }
        else if (AnzahlRaeume > 1)
        {
            return Grundpreis + (AnzahlRaeume * 40);
        }
        {
            throw new ArgumentException("Eine Suite kann nur von 1 bis 2 Personen belegt werden.");
        }

    }

    public override string getBeschreibung()
    {
        return base.getBeschreibung() + $"|SUITE mit {AnzahlRaeume} Räumen";
    }

}
