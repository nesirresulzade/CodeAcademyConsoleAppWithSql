# TravelEase kod bələdçisi

## Başlanğıc

- `TravelEase.sln` dörd layihəni bir yerdə açır. Hər layihənin `.csproj` faylı .NET versiyasını və istinadlarını müəyyən edir.
- `TravelEase.Presentation/Program.cs` UTF-8 mətn rejimini seçir və `TravelEaseApp.Start()` metodunu çağırır.
- `TravelEase.Presentation/TravelEaseApp.cs` bazaya giriş üçün AppDbContext və UnitOfWork yaradır. ShowWelcomeMenu qeydiyyatı və girişi idarə edir. Proqram bağlananda və ya xəta baş verəndə `finally` bloku `db.Dispose()` çağıraraq resursları sərbəst buraxır.
- `.gitignore` lokal IDE və build fayllarını Git-dən kənarda saxlayır.

## Domain

| Fayl | Nəyi ifadə edir |
|---|---|
| Entities/Tour.cs | İstiqamət, başlanğıc tarixi, bir nəfərin qiyməti və ümumi tutum |
| Entities/User.cs | Ad, e-poçt və şifrə |
| Entities/Booking.cs | UserId və TourId ilə əlaqələr, müştərinin adı, yer sayı, ümumi məbləğ, status, yaradılma və son yenilənmə vaxtı |
| Enums/BookingStatus.cs | Active və Cancelled |

## Application

İnterfeys hansı əməliyyatların mövcud olduğunu göstərir. Servis həmin əməliyyatlara aid qaydaları tətbiq edir. SQL kodu Infrastructure daxilində olacaq.

| Fayl | Vəzifə |
|---|---|
| DTOs/TourFilterDto.cs | Tur axtarışı üçün istiqamət, qiymət və tarix aralığı |
| DTOs/BookingFilterDto.cs | Rezervasiyanın statusu və yaradılma tarixi üzrə filtr |
| DTOs/TourStatisticsDto.cs | Turun adı və aktiv rezervasiyalarda tutulmuş yerlərin cəmi |
| Enums/SortDirection.cs | Asc (1) artan, Desc (2) azalan sıra deməkdir. Hər iki filtr ilkin olaraq Asc seçir. |
| Interfaces/Repositories/ITourRepository.cs | Tur sorğuları, boş yerlər, reytinq və yeniləmə üçün kilidli oxuma |
| Interfaces/Repositories/IBookingRepository.cs | Bütün rezervasiyaların sorğuları |
| Interfaces/Repositories/IUserRepository.cs | Hesab yaratmaq, e-poçtla tapmaq və şifrəni dəyişmək |
| Interfaces/IUnitOfWork.cs | Üç repository-yə çıxış və tranzaksiya sərhədi |
| Validators/UserValidator.cs | Ad, e-poçt, şifrə və təsdiq yoxlamaları |
| Validators/TourValidator.cs | Tur adı, istiqamət, qiymət, tarix və tutum |
| Validators/BookingValidator.cs | İstənilən yer sayının müsbət və mövcud yer sayına uyğun olması |
| Validators/FilterValidator.cs | Qiymət, tarix, status və sıralama seçimi |
| Interfaces/Services/IAuthService.cs və Services/AuthService.cs | Qeydiyyat, giriş və əvvəlki şifrənin yoxlanması ilə şifrə dəyişikliyi |
| Interfaces/Services/ITourService.cs və Services/TourService.cs | Tur axtarışı və redaktəsi, tutumun azaldılması və silmə qaydaları |
| Interfaces/Services/IBookingService.cs və Services/BookingService.cs | Yerləri hesablayır, dəyişiklik və ləğvi idarə edir. UserId qeydi yaradan hesabı göstərir. |

### Rezervasiyanın yenilənməsi

Rezervasiya yarananda `UnitPrice` bir yerin qiymətini, `TotalPrice` ümumi məbləği saxlayır. Turun qiymətini və ya müştərinin adını dəyişmək ümumi məbləğə təsir etmir. `PreviewUpdate` təsdiqdən əvvəl `BookingUpdateQuote` vasitəsilə qiyməti və geri ödənişi hesablayır.

Məsələn, 5 nəfər üçün 40 AZN-dən 200 AZN ödənilib. Turun cari qiyməti 60 AZN olduqda aşağıdakı seçimlər var.

| Əməliyyat | Nəticə |
|---|---|
| 5 yeri 7-yə artırmaq | Yalnız əlavə 2 yer yeni qiymətlə hesablanır. Cəmi 200 + 2 × 60 = 320 AZN olur. `UnitPrice` son təsdiqlənmiş qiyməti, yəni 60 AZN-i saxlayır. |
| 2 yeri ayrıca götürmək | Başqa qeydiyyatlı hesabla daxil olduqda həmin hesab üçün eyni tura 120 AZN-lik rezervasiya yaranır. Əvvəlki 5 yer və 200 AZN olduğu kimi qalır. Əsas sessiya dəyişmir. |
| 5 yeri 4-ə endirmək | Çıxarılan hər yer üçün turun cari qiymətinin 50%-i geri hesablanır. 200 − 30 = 170 AZN qalır. |

Qiymət dəyişdikdə yer artırmaq üçün istifadəçi seçim etməlidir. Eyni hesabla həmin turda başqa qiymətə aktiv rezervasiya varsa, ayrıca rezervasiya yaratmaq olmur. Geri ödənişin cəmi qəpiyə yuvarlaqlaşdırılır və ödənilmiş məbləği aşmır. Proqram məbləği hesablayır və saxlayır. Bank köçürməsi etmir. Tam ləğv və silmə ayrı əməliyyatlardır.

Təsdiqdən sonra servis tranzaksiyada rezervasiyanı və turu kilidli oxuyur. Qiymət, rezervasiya və boş yerlər təkrar yoxlanılır. Eyni turda 3 boş yer və həmin rezervasiyada 5 yer varsa, yeni limit 8 olur. Tur dəyişdikdə yalnız yeni turun boş yerləri sayılır. Uğurlu yeniləmə `CreatedAt` dəyərini saxlayır və `UpdatedAt` sahəsinə cari vaxtı yazır.

`dotnet run --file tests/BookingPricing.cs` qiymət, boş yer, tarix və miqrasiya qaydalarını lokal SQL Express-də yoxlayır. Sınaq öz müvəqqəti bazasını yaradır və sonunda silir.

## SQL qoşulması

`TravelEase.Infrastructure/Data/AppDbContext.cs` daxilində `DbSet` xüsusiyyətləri Tours, Bookings və Users cədvəllərini təmsil edir. `OnConfiguring` lokal `.\SQLEXPRESS` serverində TravelEaseDb bazasını və Windows hesabı ilə girişi seçir. Lokal bağlantı sirrini repoya yazma.

`OnModelCreating` qiyməti iki onluq mərtəbə ilə saxlayır. E-poçt üçün unikal indeks böyük və kiçik hərf fərqini nəzərə almır. TourId və UserId xarici açarları rezervasiyaları tur və istifadəçi ilə əlaqələndirir. Status mətn kimi saxlanılır. Bu tədris versiyasında yalnız sınaq şifrələri istifadə et.

`AddBookingTotalPriceAndUpdatedAt` miqrasiyası `Bookings` cədvəlinə iki sütun əlavə edir. Köhnə rezervasiyalarda ilkin qiymət saxlanılmadığı üçün onların məbləği miqrasiya zamanı turun cari qiyməti ilə bir dəfə hesablanır. İlk yeniləməyədək `UpdatedAt` boş qalır. `AddBookingUnitPrice` əvvəlki qeydlər üçün bir yerin qiymətini saxlanmış ümumi məbləği yer sayına bölməklə təyin edir. Visual Studio-nun Package Manager Console pəncərəsində gözləyən miqrasiyaları tətbiq et.

```powershell
Update-Database -Project TravelEase.Infrastructure -StartupProject TravelEase.Presentation -Context AppDbContext
```

## Infrastructure

| Fayl | Vəzifə |
|---|---|
| Migrations/20261212094027_ConnectionSqlDB.cs | Up cədvəlləri, əlaqələri və indeksləri yaradır. Down dəyişiklikləri geri qaytarır. |
| Migrations/20261212094027_ConnectionSqlDB.Designer.cs və AppDbContextModelSnapshot.cs | EF Core modelin migration zamanı və son versiyada necə olduğunu saxlayır. |
| Repositories/UserRepository.cs | Hesabı yazır, e-poçtla tapır və şifrəni dəyişir. |
| Repositories/TourRepository.cs | Tur sorğularını SQL-ə çevirir. Aktiv yerləri cəmləyib tutumdan çıxır. |
| Repositories/BookingRepository.cs | Bütün rezervasiyaları oxuyur. ToList çağırılana qədər filtrlər sorğuya əlavə olunur. |
| Data/UnitOfWork.cs | Repository-lər eyni AppDbContext ilə işləyir. SaveChanges SQL əmrini icra edir. Tranzaksiyada dəyişiklik yalnız Commit uğurlu olanda qalıcı olur. |

GetForUpdate turu oxuyarkən UPDLOCK və HOLDLOCK ilə kilidləyir. İkinci rezervasiya eyni turu yoxlamaq üçün birincinin bitməsini gözləyir. AppDbContext hər yazıdan sonra izlənən obyektləri təmizləyir.

## Presentation

| Fayl | Vəzifə |
|---|---|
| UI/Screen.cs | Başlıq, ox düymələri ilə seçim, rəqəm girişi, təsdiq və xəta mesajları. Terminala giriş yönləndiriləndə rəqəmli menyu işləyir. |
| UI/Forms.cs | Məbləğ və tarix girişini, ASC və DESC seçimini idarə edir. Tur və rezervasiya siyahılarında bütün nəticələri bir cədvəldə göstərir. |
| Menus/AuthMenu.cs | Register, Login və profil üzərindən şifrə dəyişikliyi üçün məlumat toplayır. |
| Menus/Dashboard.cs | Giriş edən hər kəs üçün eyni menyunu açır. |
| Menus/TourMenu.cs | Tur CRUD əməliyyatlarını, axtarışı, filtrləri, boş yerləri və reytinqi göstərir. |
| Menus/BookingMenu.cs | Boş yeri olan turları seçməyə imkan verir. Təsdiqdən əvvəl cari qiyməti yer sayına vurur. |
| Menus/Reports.cs | Dashboard saylarını və ən çox yer tutulan turların qrafikini göstərir. |

### Girişi yoxlamaq üçün

Qeydiyyatda e-poçtun əvvəlindəki və sonundakı boşluqlar silinir, hərflərin yazılışı saxlanılır. Giriş zamanı e-poçt bazadakı dəyərlə tam uyğun gəlməlidir.

1. `Nesir@example.com` ilə hesab yarat və həmin ünvanla daxil ol.
2. Eyni şifrə ilə `nesir@example.com`, `Nesir@Example.com` və ya sonuna boşluq əlavə edilmiş ünvanı sına. Hər üç halda giriş rədd edilməlidir.
3. `nesir@example.com` ilə ikinci hesab yaratmağa çalış. Sistem ünvanın artıq qeydiyyatda olduğunu bildirməlidir.

### Təqdimatda sınamaq üçün

1. Giriş etdikdən sonra 10 yerlik tur yarat və 7 yer götür.
2. Qalan 3 yerdən artıq sifariş verməyə çalış. Sonra sifarişi 8 yerə dəyiş. Boş yer sayı 2 olmalıdır.
3. Rezervasiyanı iki dəfə ləğv et. Boş yer sayı hər iki dəfə 10 qalmalıdır. Cancelled filtrində qeyd görünməlidir.
4. Proqramı bağlayıb aç. İkinci hesabla daxil olub rezervasiya tarixçəsini və aktiv yerlərin statistikasını müqayisə et.
