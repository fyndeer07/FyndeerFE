namespace Fyndeer.App.Models;

public record TrackRecord(
    int HomesSold,
    int AvgDaysOnMarket,
    double SaleToListRatio,
    decimal PriceRangeMin,
    decimal PriceRangeMax,
    List<string> PrimaryCounties,
    string CommunityClients
);
