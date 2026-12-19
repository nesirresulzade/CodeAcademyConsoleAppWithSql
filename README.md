# TravelEase

C# və SQL Server ilə tur rezervasiyası üçün tədris layihəsi. Qeydiyyat, giriş, tur və rezervasiya menyuları, axtarış, filtrlər və statistika daxildir. Faylların izahı [kod bələdçisində](GUIDE.md) verilib.

## İşə salmaq

.NET 10 SDK və SQL Server tələb olunur. Hazır məlumatlarla sınaq üçün aşağıdakı addımları izlə.

1. SQL Server Management Studio-da (SSMS) `localhost\SQLEXPRESS` serverinə Windows Authentication ilə qoşul. Başqa server istifadə edirsənsə, [AppDbContext.cs](TravelEase.Infrastructure/Data/AppDbContext.cs) faylında `Server=` dəyərini həmin serverin adı ilə əvəz et.
2. [TravelEaseDb.sql](TravelEaseDb.sql) faylını SSMS-də aç və bütün faylı **Execute (F5)** ilə icra et. Skript bazanı yaradır, 12 tur, 2 sınaq hesabı və 1 ləğv edilmiş rezervasiya əlavə edir. Bazada artıq cədvəllər varsa, idxal dayanır. Bu üsulda `Update-Database` lazım deyil.
3. Layihənin kök qovluğunda aşağıdakı əmrləri icra et. Proqrama `demo@example.com` və `Demo123!` ilə daxil ol və ya yeni hesab yarat.

```powershell
dotnet build TravelEase.sln
dotnet run --project TravelEase.Presentation
```

Menyuda ↑ və ↓ ilə seçim et, Enter ilə təsdiqlə. Məlumat daxil edərkən geri qayıtmaq üçün `/back` yaz. Tarix formatı `dd.MM.yyyy` şəklindədir. Filtrdə lazım olmayan sahələri Enter ilə keç.

## Ortaq menyu

Giriş edən hər kəs bütün tur və rezervasiyaları idarə edir. Mövcud bazada `RemoveUserRoles` migration-ı köhnə rol sütununu silir. Hesablar, turlar və rezervasiyalar saxlanılır.

| Bölmə | CRUD | Əlavə əməliyyatlar |
|---|---|---|
| Tours | Create tour, All tours, Tour by ID, Update tour, Delete tour | Search tours, Filter tours, Available seats, Most booked tours |
| Bookings | Create booking, All bookings, Booking by ID, Update booking, Delete booking permanently | Bookings by tour, Search bookings, Filter bookings, Cancel booking |

Ləğv edilmiş rezervasiya tarixçədə qalır. Tam silmə qeydi bazadan çıxarır. Turun rezervasiyaları varsa, həmin turu silmək olmur.

Eyni hesab, tur, müştəri adı və yer sayı ilə ləğv edilmiş rezervasiya tapılarsa, proqram əvvəlki məbləği və cari qiymətlə hesablanan yeni yekunu göstərir. Təsdiqlədikdə həmin rezervasiya öz ID-si və yaradılma tarixi ilə yenidən aktivləşir. Yeni qeyd yaratmaq üçün əvvəlcə köhnə qeydi “Rezervasiyanı həmişəlik sil” menyusundan özün silməlisən.

## Layihələr

| Layihə | Məsuliyyət |
|---|---|
| Domain | Tur, rezervasiya, istifadəçi və onların statusları |
| Application | Yoxlamalar, biznes qaydaları və məlumatlara giriş interfeysləri |
| Infrastructure | SQL sorğuları və tranzaksiyaların icrası |
| Presentation | Konsol menyuları və proqramın başladılması |

## Modullar

Hər modul üçün ayrıca branch açılır. İşlək dəyişikliklər ayrıca commit edilir. Modul yoxlanandan sonra branch GitHub-a göndərilir. Növbəti modul əvvəlki modulun tamamlanmış koduna əsaslanır.

| Branch | İşlər | Planlaşdırılan commit |
|---|---|---:|
| nesir/01-project-setup | Solution, açılış paneli, layihə təlimatı | 3 |
| nesir/02-domain | Tur, rezervasiya və istifadəçi modelləri | 3 |
| nesir/03-contracts | Repository interfeysləri, filtrlər, Unit of Work | 3 |
| nesir/04-validation | Hesab, tur, rezervasiya və filtr yoxlamaları | 4 |
| nesir/05-services | Hesablar, turlar, rezervasiyalar və tutum testləri | 4 |
| nesir/06-sql | SQL bağlantısının inteqrasiyası, tranzaksiyalar, məlumatların saxlanması | 4 |
| nesir/07-auth | Qeydiyyat, giriş və profil | 3 |
| nesir/08-tours | Tur menyusu, CRUD, axtarış və filtrləmə | 4 |
| nesir/09-bookings | Rezervasiya menyusu, dəyişiklik, ləğv və axtarış | 4 |
| nesir/10-reports | Statistika, yekun testlər və təqdimat təlimatı | 3 |

## SQL bağlantısı

Tədris versiyasında şifrələr görünür və açıq mətn kimi saxlanılır. Yalnız sınaq məlumatlarından istifadə et.

Rezervasiya zamanı Unit of Work tutum yoxlamasını və yazma əməliyyatını eyni tranzaksiyada birləşdirir. Turun sətri kilidlənir. Xəta baş versə, əməliyyat geri qaytarılır.
