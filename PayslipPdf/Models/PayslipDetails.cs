namespace PayslipPdf.Models;

public class PayslipDetails
{
    public List<PayslipDetail> Details { get; set; }

    public PayslipDetails(List<PayslipDetail> details)
    {
        Details = details;
    }
}