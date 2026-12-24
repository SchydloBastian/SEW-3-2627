namespace Hotelmanagement;

public class Doppelzimmer : Zimmer
{
    public bool HatZustellbett { get; }

    public Doppelzimmer(int nummer, decimal grundpreis, bool hatZustellbett) : base(nummer, grundpreis)
    {
        HatZustellbett = hatZustellbett;
    }

    public override int MaxPersonen => 3;

    public override decimal BerechneNachtpreis(int personen)
    {
        if (personen == MaxPersonen)
        {
            return Grundpreis + 25;
        }
        else if (personen == MaxPersonen - 1 || personen == MaxPersonen - 2)
        {
            return Grundpreis;
        }
        else
        {
            throw new ArgumentException("Ein Doppelzimmer kann nur von 1 bis 3 Personen belegt werden.");
        }

    }

    public override string getBeschreibung()
    {
        return base.getBeschreibung(); 
    }
}
