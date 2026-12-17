namespace Paketdienst;

public abstract class Sendung
{
    private Adresse ziel;
    private Tour? tour;

    public string SendungsNr { get; }
    protected decimal Grundgebuehr { get; }

    protected Sendung(string sendungsNr, decimal grundgebuehr, Adresse ziel)
    {
        SendungsNr = sendungsNr;
        Grundgebuehr = grundgebuehr;
        this.ziel = ziel ?? throw new ArgumentNullException(nameof(ziel));
    }

    public Adresse Ziel
    {
        get { return ziel; }
    }

    public void Umleiten(Adresse neuesZiel)
    {
        ziel = neuesZiel ?? throw new ArgumentNullException(nameof(neuesZiel));
    }

    public Tour? Tour
    {
        get { return tour; }
        internal set { tour = value; }
    }

    public bool IstZugeteilt => Tour != null;

    public abstract decimal BerechnePorto();

    public virtual string GetEtikett()
    {
        return $"{SendungsNr} | an: {Ziel.Plz} {Ziel.Ort}";
    }
}
