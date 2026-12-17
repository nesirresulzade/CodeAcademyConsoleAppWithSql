namespace TravelEase.Application.DTOs;

public sealed record BookingUpdateQuote(
    int BookingId, int OriginalTourId, int TourId, DateTime? UpdatedAt,
    int OldSeats, int NewSeats, decimal OldTotal, decimal UnitPrice, decimal TourPrice)
{
    public int Difference => NewSeats - OldSeats;
    public bool PriceChanged => UnitPrice != TourPrice;
    public bool RequiresPriceChoice => Difference > 0 && PriceChanged;
    public decimal AdditionalCost => Math.Max(0, Difference) * TourPrice;

    private decimal HalfPriceRefund => Difference >= 0 ? 0m :
        Math.Round(-Difference * TourPrice / 2m, 2, MidpointRounding.AwayFromZero);
    public bool RefundLimited => HalfPriceRefund > OldTotal;
    public decimal Refund => Math.Min(OldTotal, HalfPriceRefund);

    public decimal NewTotal => OldTotal + AdditionalCost - Refund;
}
