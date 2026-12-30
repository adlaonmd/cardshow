namespace USACardShow.Models;

public class ShowModel
{
    public string Show { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? DateDisplay { get; set; }
    public int Tables { get; set; }
    public List<string> Type { get; set; } = new();
    public List<string> Tags { get; set; } = new();
    public string vendorLink { get; set; } = string.Empty;
    public string ticketLink { get; set; } = string.Empty;
    public float ticketFee { get; set; }
}
