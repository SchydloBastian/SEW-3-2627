namespace Paketdienst;

public class Paket : Sendung
{
    public const decimal PreisProKg = 0.50m;
    public const decimal Sperrgutzuschlag = 10m;

    public decimal GewichtKg { get; }

    public Paket(string sendungsNr, decimal grundgebuehr, Adresse ziel, decimal gewichtKg)
        : base(sendungsNr, grundgebuehr, ziel)
    {
        GewichtKg = gewichtKg;
    }

    public override decimal BerechnePorto()
    {
        decimal porto = (Grundgebuehr + PreisProKg * GewichtKg) * Ziel.Zone;

        if (GewichtKg >= 20)
        {
            porto += Sperrgutzuschlag;
        }

        return porto;
    }

    // Antwort: Ohne BerechnePorto gäbe es einen Compilerfehler. Die Methode ist abstrakt,
    // hat also keinen Code, und Paket ist nicht abstrakt. Darum muss Paket sie überschreiben.
    // GetEtikett ist virtuell und hat schon Code in Sendung. Paket erbt diesen einfach.
}
