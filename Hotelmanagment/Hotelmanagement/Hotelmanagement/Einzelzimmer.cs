namespace Hotelmanagement;

public class Einzelzimmer : Zimmer
{
    public Einzelzimmer(int nummer, decimal grundpreis) : base(nummer, grundpreis)
    {
    }

    public override int MaxPersonen => 1;
    public override decimal BerechneNachtpreis(int personen)
    {
        if (personen == MaxPersonen)
        {
            return Grundpreis;
        }
        else
        {
            throw new ArgumentException("Ein Einzelzimmer kann nur von einer Person belegt werden.");
        }
    }

    public override string getBeschreibung()
    {
        return base.getBeschreibung();
    }
}
