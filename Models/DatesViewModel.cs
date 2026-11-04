namespace USACardShow.Models;

public class DatesViewModel
{
    public IReadOnlyList<ShowModel> UsaShows { get; init; } = [];
    public IReadOnlyList<ShowModel> OcShows { get; init; } = [];
    public IReadOnlyList<ShowModel> SdShows { get; init; } = [];
    public IReadOnlyList<ShowModel> PortlandShows { get; init; } = [];
}
