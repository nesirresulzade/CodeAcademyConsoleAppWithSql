using TravelEase.Application.Constans;
using Spectre.Console;
using TravelEase.Application.DTOs;
using TravelEase.Application.Interfaces.Services;
using TravelEase.Application.Validators;
using TravelEase.Domain.Entities;
using TravelEase.Domain.Enums;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public class BookingMenu
{
    private readonly IBookingService bookings;
    private readonly ITourService tours;
    private readonly Func<IBookingService> signInForAdditionalBooking;

    public BookingMenu(IBookingService bookings, ITourService tours, Func<IBookingService> signInForAdditionalBooking)
    {
        this.bookings = bookings;
        this.tours = tours;
        this.signInForAdditionalBooking = signInForAdditionalBooking;
    }

    public void Show()
    {
        string[] options =
        {
            "Rezervasiya yarat", "Butun rezervasiyalar", "ID ile rezervasiya tap", "Rezervasiyani yenile", "Rezervasiyani hemiselik sil",
            "Tura gore rezervasiyalar", "Rezervasiya axtar", "Rezervasiyalari filtrele", "Rezervasiyani legv et", "Geri"
        };

        while (true)
        {
            Header("Rezervasiyalar · Legv etmek ucun /back yazin");
            string choice = Choose("Rezervasiyalar", options);
            if (choice == "Geri") return;
            Run(() => Execute(choice));
        }
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "Butun rezervasiyalar": ListBookings(bookings.GetAll()); break;
            case "Rezervasiya yarat": Create(); break;
            case "ID ile rezervasiya tap": ListBookings(new[] { SelectBooking() }); break;
            case "Rezervasiyani yenile": Edit(SelectBooking()); break;
            case "Rezervasiyani legv et": Cancel(SelectBooking()); break;
            case "Tura gore rezervasiyalar": ListBookings(bookings.GetBookingsByTour(Number("Turun ID-si"))); break;
            case "Rezervasiya axtar": ListBookings(bookings.SearchBookings(Read("Musterinin adi"))); break;
            case "Rezervasiyalari filtrele": Filter(); break;
            case "Rezervasiyani hemiselik sil":
                Booking item = SelectBooking();
                if (Confirm($"{item.CustomerName} ucun #{item.Id} nomreli rezervasiya hemiselik silinsin?"))
                {
                    bookings.Delete(item.Id);
                    Success("Rezervasiya silindi.");
                }
                break;
        }
    }

    private Booking SelectBooking()
    {
        return bookings.GetById(Number("Rezervasiyanin ID-si"));
    }

    private void ListBookings(IReadOnlyList<Booking> items)
    {
        var names = tours.GetAll().ToDictionary(t => t.Id, t => t.Name);
        Forms.ShowTable(items, new[] { "ID", "Musteri", "Tur", "Yer sayi", "Cemi (AZN)", "Status", "Yaradildi", "Yenilendi" }, b =>
        {
            string color = b.Status == BookingStatus.Active ? "green" : "red";
            string status = b.Status == BookingStatus.Active ? "Aktiv" : b.Status == BookingStatus.Cancelled ? "Legv edilib" : b.Status.ToString();
            return new[] { b.Id.ToString(), Markup.Escape(b.CustomerName),
                Markup.Escape(names.GetValueOrDefault(b.TourId, $"#{b.TourId}")),
                b.SeatCount.ToString(), b.TotalPrice.ToString("F2"), $"[{color}]{status}[/]",
                b.CreatedAt.ToString("dd.MM.yyyy"), b.UpdatedAt?.ToString("dd.MM.yyyy") ?? "-" };
        });
    }

    private Tour SelectTour()
    {
        var options = new Dictionary<string, Tour>();
        foreach (Tour tour in tours.GetAll())
        {
            if (tour.StartDate < DateOnly.FromDateTime(DateTime.Today)) continue;
            int free = tours.GetAvailableSeats(tour.Id);
            if (free <= 0) continue;
            string label = $"#{tour.Id} {tour.Name} · {tour.Destination} · {tour.StartDate:dd.MM.yyyy} · {tour.Price:F2} AZN · {free} bos yer";
            options.Add(label, tour);
        }
        if (options.Count == 0)
            throw new InvalidOperationException(Messages.NoUpcomingToursWithFreeSeats);

        string selected = Choose("Tur secin", options.Keys.Append("Geri").ToArray());
        if (selected == "Geri") throw new OperationCanceledException();
        return options[selected];
    }

    private void Create()
    {
        Tour tour = SelectTour();
        string name = Read("Musterinin adi ve soyadi");
        int seats = Number("Yer sayi", tours.GetAvailableSeats(tour.Id));
        CreateOrReactivate(bookings, tour, name, seats);
    }

    private void CreateOrReactivate(IBookingService account, Tour tour, string name, int seats, BookingUpdateQuote? source = null)
    {
        if (source != null && source.TourPrice != tour.Price)
            throw new InvalidOperationException(Messages.BookingQuoteChanged);

        var cancelled = account.FindCancelled(tour.Id, name, seats);
        decimal total = seats * tour.Price;
        if (cancelled != null)
        {
            Console.WriteLine($"Bu hesabda eyni melumatlarla legv edilmis rezervasiya var: #{cancelled.Id} · {cancelled.CustomerName} · {tour.Name}");
            Console.WriteLine($"Evvelki mebleg: {cancelled.TotalPrice:F2} AZN");
            Console.WriteLine($"Yeniden aktivlesdirme cari qiymetle hesablanir: {seats} x {tour.Price:F2} = {total:F2} AZN");
            string activate = $"Rezervasiya #{cancelled.Id} yeniden aktivlesdirilsin · {total:F2} AZN";
            string manualDelete = "Evvelki rezervasiyani ozum silib yenisini yaradacagam";
            string choice = Choose("Ne etmek isteyirsiniz?", activate, manualDelete, "Geri");
            if (choice == manualDelete)
            {
                Console.WriteLine($"Rezervasiyalar menyusunda 'Rezervasiyani hemiselik sil' secin ve ID olaraq {cancelled.Id} daxil edin. Sonra yeni rezervasiya yarada bilersiniz.");
                return;
            }
            if (choice != activate || !Confirm($"#{cancelled.Id} nomreli rezervasiya {total:F2} AZN-e aktivlesdirilsin?")) return;
        }
        else if (!Confirm($"{name} ucun {tour.Name} turu rezervasiya edilsin? · {seats} yer · {total:F2} AZN")) return;

        int id = source == null
            ? account.Create(tour.Id, name, seats, tour.Price, cancelled?.Id)
            : account.CreateAdditional(source, name, cancelled?.Id);
        string action = cancelled == null ? "yaradildi" : "yeniden aktivlesdirildi";
        Success($"Rezervasiya #{id} {action}. Cemi: {total:F2} AZN. Qalan bos yerler: {tours.GetAvailableSeats(tour.Id)}");
        if (source != null)
            Console.WriteLine($"Evvelki rezervasiya #{source.BookingId} deyismedi.");
    }

    private void Edit(Booking item)
    {
        if (item.Status != BookingStatus.Active)
            throw new InvalidOperationException(Messages.BookingWasCanceled);
        ListBookings(new[] { item });
        string name = item.CustomerName;
        int seats = item.SeatCount;
        int tourId = item.TourId;
        string change;
        while (true)
        {
            switch (Choose("Deyisdirilecek saheni secin", "Musterinin adi", "Yer sayi", "Tur", "Geri"))
            {
                case "Musterinin adi":
                    name = UserValidator.FullName(Read($"Musterinin adi · {item.CustomerName} yerine yeni ad ve soyad"));
                    change = $"Musteri: {item.CustomerName} -> {name}";
                    break;
                case "Yer sayi":
                    seats = Number($"Yer sayi · hazirda {item.SeatCount} yer. Yeni umumi yer sayini daxil edin");
                    change = $"Yer sayi: {item.SeatCount} -> {seats}";
                    break;
                case "Tur":
                    tourId = SelectTour().Id;
                    change = $"Tur: #{item.TourId} -> #{tourId}";
                    break;
                default: return;
            }
            if (name != item.CustomerName || seats != item.SeatCount || tourId != item.TourId)
                break;
            Console.WriteLine("Deyisiklik yoxdur. Basqa sahe secin ve ya geri qayidin.");
        }
        var quote = bookings.PreviewUpdate(item, tourId, seats);
        if (quote.Difference != 0 && quote.PriceChanged)
            Console.WriteLine($"Turun qiymeti deyisib. Evvel {quote.UnitPrice:F2} AZN, indi {quote.TourPrice:F2} AZN.");

        if (quote.RequiresPriceChoice)
        {
            Console.WriteLine($"Evvelki {item.SeatCount} yer: {quote.OldTotal:F2} AZN. Elave {quote.Difference} yer: {quote.AdditionalCost:F2} AZN.");
            string add = $"Yalniz elave yerleri yeni qiymetle bu rezervasiyaya daxil et · cemi {quote.NewTotal:F2} AZN";
            string separate = $"Elave {quote.Difference} yeri basqa hesabla ayrica rezervasiya et · {quote.AdditionalCost:F2} AZN";
            string choice = Choose("Qiymet secimi", add, separate, "Geri");
            if (choice == "Geri") return;
            if (choice == separate)
            {
                CreateAdditional(quote);
                return;
            }
        }
        if (quote.RefundLimited)
            Console.WriteLine($"Geri odenis odenilmis meblegle mehdudlasir: {quote.Refund:F2} AZN");
        else if (quote.Difference < 0)
            Console.WriteLine($"{-quote.Difference} yer ucun geri odenis (cari qiymetin 50%-i): {quote.Refund:F2} AZN");

        if (!Confirm($"{change} · Cemi: {quote.NewTotal:F2} AZN. Saxlanilsin?")) return;
        bookings.Update(item.Id, tourId, name, seats, quote);
        Success($"Rezervasiya yenilendi. Cemi: {quote.NewTotal:F2} AZN");
    }

    private void CreateAdditional(BookingUpdateQuote quote)
    {
        var otherAccount = signInForAdditionalBooking();
        string name = Read("Yeni rezervasiya ucun musterinin adi ve soyadi");
        CreateOrReactivate(otherAccount, tours.GetById(quote.TourId), name, quote.Difference, quote);
    }

    private void Cancel(Booking item)
    {
        if (item.Status == BookingStatus.Cancelled)
        {
            Console.WriteLine(Messages.BookingAlreadyCanceled);
            return;
        }
        if (!Confirm($"{item.CustomerName} ucun #{item.Id} nomreli rezervasiya legv edilsin ve {item.SeatCount} yer bosaldilsin?")) return;
        bookings.CancelBooking(item.Id);
        Success($"Rezervasiya legv edildi. Bos yerler: {tours.GetAvailableSeats(item.TourId)}");
    }

    private void Filter()
    {
        string status = Choose("Status", "Hamisi", "Aktiv", "Legv edilib");
        BookingFilterDto filter = new BookingFilterDto();
        if (status == "Aktiv") filter.Status = BookingStatus.Active;
        if (status == "Legv edilib") filter.Status = BookingStatus.Cancelled;
        Console.WriteLine("Tarixleri kecmek ucun Enter duymesini basin.");
        filter.From = Forms.Date("Yaradilma tarixi (baslangic)", true);
        while (true)
        {
            filter.To = Forms.Date("Yaradilma tarixi (son)", true);
            if (filter.To == null || filter.From == null || filter.To >= filter.From) break;
            Error(Messages.EndDateBeforeStart);
        }
        filter.Direction = Forms.Direction("yer sayi");
        ListBookings(bookings.FilterBookings(filter));
    }
}
