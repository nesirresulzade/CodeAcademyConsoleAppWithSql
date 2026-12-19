namespace TravelEase.Application.Constans;

public static class Messages
{
    // Hesab ve giris
    public const string EmailAlreadyRegistered = "Bu e-poct artiq qeydiyyatdan kecib.";
    public const string InvalidCredentials = "E-poct ve ya sifre yanlisdir";
    public const string UserNotFound = "Istifadeci tapilmadi.";
    public const string FullNameRequired = "Ad ve soyadi daxil edin.";
    public const string InvalidFullName = "Ad ve soyadi duzgun daxil edin.";
    public const string EmailRequired = "E-poctu daxil edin.";
    public const string InvalidEmail = "E-poct formati yanlisdir.";
    public const string PasswordRequired = "Sifreni daxil edin.";
    public const string InvalidPassword = "Sifrede en azi 8 simvol, boyuk ve kicik herf, reqem ve xususi simvol olmalidir.";
    public const string PasswordConfirmationRequired = "Sifreni tekrar daxil edin.";
    public const string PasswordMismatch = "Sifreler uygun gelmir.";

    // Tur
    public const string TourNotFound = "Tur tapilmadi.";
    public const string TourAlreadyExists = "Eyni istiqamet, tarix, qiymet ve tutumla tur artiq movcuddur.";
    public const string InvalidTourName = "Tur adi yalniz herflerden ibaret olmalidir (3-150 herf).";
    public const string InvalidTourDestination = "Istiqamet 2-100 simvol olmalidir.";
    public const string InvalidTourDate = "Turun tarixi kecib.";
    public const string TourStartDateMustBeFuture = "Turun baslama tarixi en tezi sabah ola biler.";
    public const string InvalidTourPrice = "Qiymet musbet olmali ve qepik deqiqliyi ile yazilmalidir.";
    public const string TourPriceTooLarge = "Qiymet icaze verilen hedden yuxaridir.";
    public const string InvalidTourCapacity = "Turun tutumu musbet olmalidir.";
    public const string TourCapacityBelowBookedSeats = "Tutum tutulmus yerlerden az ola bilmez.";
    public const string TourWithBookingsCannotBeDeleted = "Rezervasiyasi olan tur siline bilmez.";
    public const string InvalidTourCount = "Tur sayi musbet olmalidir.";

    // Rezervasiya
    public const string BookingNotFound = "Rezervasiya tapilmadi.";
    public const string CanceledBookingCannotBeUpdated = "Legv edilmis rezervasiya deyisdirile bilmez.";
    public const string InvalidSeatCount = "Yer sayi musbet olmalidir.";
    public const string NotEnoughAvailableSeats = "Kifayet qeder bos yer yoxdur.";
    public const string BookingPriceChoiceRequired = "Turun qiymeti deyisib. Yeni qiymeti tesdiq edin ve ya elave yerleri basqa hesabla rezervasiya edin.";
    public const string BookingQuoteChanged = "Rezervasiya ve ya turun qiymeti deyisib. Meblegi yeniden yoxlayin.";
    public const string AnotherAccountRequired = "Bu tur ucun elave rezervasiyani basqa hesabla yaradin.";

    // Filtr
    public const string InvalidPriceRange = "Qiymet araligi yanlisdir.";
    public const string InvalidBookingStatus = "Status yanlisdir.";
    public const string EndDateBeforeStart = "Son tarix baslangic tarixinden evvel ola bilmez.";
    public const string InvalidDateRangeOrSort = "Tarix araligi ve ya siralama yanlisdir.";

    // Konsol xetalari
    public const string NoUpcomingToursWithFreeSeats = "Bos yeri olan gelecek tur tapilmadi.";
    public const string BookingWasCanceled = "Bu rezervasiya legv edilib.";
    public const string BookingAlreadyCanceled = "Bu rezervasiya artiq legv edilib.";
    public const string CancelledBookingExists = "Bu melumatlarla legv edilmis rezervasiya var. Onu yeniden aktivlesdirin ve ya yenisini yaratmazdan evvel hemiselik silin.";
    public const string NoSeatsRemain = "Bos yer qalmayib. Basqa tur secin.";
    public const string PositiveNumberRequired = "Musbet eded daxil edin.";
    public const string InvalidDateFormat = "Tarixi dd.MM.yyyy formatinda daxil edin.";
    public const string InvalidPriceFormat = "Qiymeti duzgun daxil edin. Vergulden sonra en cox 2 reqem ola biler.";
    public const string DatabaseOperationFailed = "Verilenler bazasi emeliyyati ugursuz oldu. SQL Server-i ve migrasiyani yoxlayin.";
}
