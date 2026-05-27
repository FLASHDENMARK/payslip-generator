namespace PayslipPdf.Models;

public class PayslipDetail
{
    public int Id { get; }
    public string Name { get; }

    public decimal? Something { get; private set; }
    public decimal? Grundlag { get; private set; }
    public decimal? Enheder { get; private set; }
    public decimal? Sats { get; private set; }
    public decimal? Beløb { get; private set; }

    public PayslipDetail(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public PayslipDetail WithBeløb(decimal beløb)
    {
        Beløb = beløb;
        return this;
    }

    public PayslipDetail WithSomething(decimal something)
    {
        Something = something;
        return this;
    }

    public PayslipDetail WithGrundlag(decimal grundlag)
    {
        Grundlag = grundlag;
        return this;
    }

    public PayslipDetail WithSats(decimal sats)
    {
        Sats = sats;
        return this;
    }
}