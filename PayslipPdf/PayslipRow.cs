namespace PayslipPdf;

public class PayslipRow
{
    public string? Number { get; set; }      // Column 1
    public string? Name { get; set; }        // Column 2
    public string? Value { get; set; }       // Column 3
    public string? Grundlag { get; set; }    // Column 4
    public string? Enheder { get; set; }     // Column 5
    public string? Sats { get; set; }        // Column 6
    public string? Beløb { get; set; }       // Column 7
}