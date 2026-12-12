# TravelEase kod bələdçisi

## Başlanğıc

- `TravelEase.sln` dörd layihəni bir yerdə açır. Hər layihənin `.csproj` faylı .NET versiyasını və istinadlarını müəyyən edir.
- `TravelEase.Presentation/Program.cs` UTF-8 mətn rejimini seçir, AppDbContext və UnitOfWork yaradır, girişdən sonra Dashboard açır.
- `.gitignore` lokal IDE və build fayllarını Git-dən kənarda saxlayır.

## Domain

| Fayl | Nəyi ifadə edir |
|---|---|
| Entities/Tour.cs | İstiqamət, başlanğıc tarixi, bir nəfərin qiyməti və ümumi tutum |
| Entities/User.cs | Hesab məlumatları və yeni hesab üçün standart User rolu |
| Entities/Booking.cs | UserId və TourId ilə əlaqələr, müştərinin adı, yer sayı, status və yaradılma vaxtı |
| Enums/BookingStatus.cs | Active və Cancelled |
| Enums/UserRole.cs | User və Admin |

## Application

İnterfeys hansı əməliyyatların mövcud olduğunu göstərir. Servis həmin əməliyyatlara aid qaydaları tətbiq edir. SQL kodu Infrastructure daxilində olacaq.

| Fayl | Vəzifə |
|---|---|
| DTOs/TourFilterDto.cs | Tur axtarışı üçün istiqamət, qiymət və tarix aralığı |
| DTOs/BookingFilterDto.cs | Rezervasiyanın statusu və yaradılma tarixi üzrə filtr |
| DTOs/TourStatisticsDto.cs | Turun adı və aktiv rezervasiyalarda tutulmuş yerlərin cəmi |
| Enums/SortDirection.cs | Asc (1) artan, Desc (2) azalan sıra deməkdir. Hər iki filtr ilkin olaraq Asc seçir. |
| Interfaces/Repositories/ITourRepository.cs | Tur sorğuları, boş yerlər, reytinq və yeniləmə üçün kilidli oxuma |
| Interfaces/Repositories/IBookingRepository.cs | Rezervasiya sorğuları və istifadəçiyə görə məhdudlaşdırma |
| Interfaces/Repositories/IUserRepository.cs | Hesab yaratmaq, e-poçtla tapmaq və şifrəni dəyişmək |
| Interfaces/IUnitOfWork.cs | Üç repository-yə çıxış və tranzaksiya sərhədi |
| Validators/UserValidator.cs | Ad, e-poçt, şifrə və təsdiq yoxlamaları |
| Validators/TourValidator.cs | Tur adı, istiqamət, qiymət, tarix və tutum |
| Validators/BookingValidator.cs | İstənilən yer sayının müsbət və mövcud yer sayına uyğun olması |
| Validators/FilterValidator.cs | Qiymət, tarix, status və sıralama seçimi |
| Interfaces/Services/IAuthService.cs və Services/AuthService.cs | Qeydiyyat, giriş və əvvəlki şifrənin yoxlanması ilə şifrə dəyişikliyi |
| Interfaces/Services/ITourService.cs və Services/TourService.cs | Tur axtarışı və redaktəsi, admin səlahiyyətləri, tutumun azaldılması və silmə qaydaları |
| Interfaces/Services/IBookingService.cs və Services/BookingService.cs | Rezervasiyanın sahibini yoxlayır, yerləri hesablayır, dəyişiklik və ləğvi idarə edir |

### Rezervasiyanın yenilənməsi

1. BookingService.Update adı yoxlayır və ExecuteInTransaction çağırır.
2. Find rezervasiyanı kilidli oxuyur və istifadəçinin ona çıxışını yoxlayır.
3. CheckCapacity turu kilidli oxuyur. Eyni turda 3 boş yer və həmin rezervasiyada 5 yer varsa, yeni limit 8 olur. Tur dəyişdikdə yalnız yeni turun boş yerləri sayılır.
4. Yoxlama keçəndə repository dəyişiklikləri yazır. SQL implementasiyası uğurlu halda commit, xəta zamanı rollback etməlidir.

## SQL qoşulması

`TravelEase.Infrastructure/Data/AppDbContext.cs` daxilində `DbSet` xüsusiyyətləri Tours, Bookings və Users cədvəllərini təmsil edir. `OnConfiguring` lokal `.\SQLEXPRESS` serverində TravelEaseDb bazasını və Windows hesabı ilə girişi seçir. Lokal bağlantı sirrini repoya yazma.

`OnModelCreating` qiyməti iki onluq mərtəbə ilə saxlayır. E-poçt üçün unikal indeks böyük və kiçik hərf fərqini nəzərə almır. TourId və UserId xarici açarları rezervasiyaları tur və istifadəçi ilə əlaqələndirir. Role və Status mətn kimi saxlanılır. Bu tədris versiyasında yalnız sınaq şifrələri istifadə et.

ConnectionSqlDB migration-ı artıq repodadır. Yeni bazada Visual Studio-nun Package Manager Console pəncərəsində onu tətbiq et.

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
| Repositories/BookingRepository.cs | ForUser adi istifadəçinin nəticələrini öz hesabı ilə məhdudlaşdırır. ToList çağırılana qədər filtrlər sorğuya əlavə olunur. |
| Data/UnitOfWork.cs | Repository-lər eyni AppDbContext ilə işləyir. SaveChanges SQL əmrini icra edir. Tranzaksiyada dəyişiklik yalnız Commit uğurlu olanda qalıcı olur. |

GetForUpdate turu oxuyarkən UPDLOCK və HOLDLOCK ilə kilidləyir. İkinci rezervasiya eyni turu yoxlamaq üçün birincinin bitməsini gözləyir. AppDbContext hər yazıdan sonra izlənən obyektləri təmizləyir.

## Presentation

| Fayl | Vəzifə |
|---|---|
| UI/Screen.cs | Başlıq, ox düymələri ilə seçim, rəqəm girişi, təsdiq və xəta mesajları. Terminala giriş yönləndiriləndə rəqəmli menyu işləyir. |
| UI/Forms.cs | Məbləğ və tarix daxil etməyi, ASC və DESC seçimini, cədvəllərdə hər səhifədə səkkiz nəticə göstərməyi idarə edir. |
| Menus/AuthMenu.cs | Register, Login və profil üzərindən şifrə dəyişikliyi üçün məlumat toplayır. |
| Menus/Dashboard.cs | Giriş edən istifadəçinin roluna uyğun menyu qurur və servislərə həmin hesabı ötürür. |
| Menus/TourMenu.cs | Turları göstərir, boş yerləri və doluluğu hesablayan sorğuları çağırır. Admin üçün yaratma, dəyişmə və silmə seçimləri açılır. |
| Menus/BookingMenu.cs | Boş yeri olan turları seçməyə imkan verir. Təsdiqdən əvvəl cari qiyməti yer sayına vurur. |
| Menus/Reports.cs | Dashboard saylarını və admin üçün ən çox yer tutulan turların qrafikini göstərir. |

### Təqdimatda sınamaq üçün

1. Admin hesabı ilə 10 yerlik tur yarat. Adi hesabla daxil olub 7 yer götür.
2. Qalan 3 yerdən artıq sifariş verməyə çalış. Sonra sifarişi 8 yerə dəyiş. Boş yer sayı 2 olmalıdır.
3. Rezervasiyanı iki dəfə ləğv et. Boş yer sayı hər iki dəfə 10 qalmalıdır. Cancelled filtrində qeyd görünməlidir.
4. Proqramı bağlayıb aç. Admin hesabında rezervasiya tarixçəsini və aktiv yerlərin statistikasını müqayisə et.

## Yoxlamalar

`tests/Checks.csproj` ayrıca konsol layihəsidir. `tests/Program.cs` sınaq məlumatlarını yaddaşda saxlayır. Repo qovluğundan `dotnet run --project tests/Checks.csproj` əmri ilə işə düşür.

`dotnet run --project tests/Checks.csproj -- --sql` əlavə olaraq `tests/SqlChecks.cs` faylındakı sınaqları işlədir. Lokal SQLEXPRESS-də unikal adlı müvəqqəti baza yaradır, migration tətbiq edir, sorğuları, rollback və paralel rezervasiyaları yoxlayır, sonda yalnız həmin bazanı silir.
