namespace TravelEase.Domain.Entities;

public class Tour
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Destination { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public decimal Price { get; set; }
    public int Capacity { get; set; }
}
