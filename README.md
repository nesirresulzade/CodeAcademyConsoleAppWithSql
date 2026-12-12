# TravelEase

C# və SQL Server ilə tur rezervasiyası üçün tədris layihəsi. Qeydiyyat, giriş, tur və rezervasiya menyuları, axtarış, filtrlər və statistika daxildir. Faylların izahı [kod bələdçisində](GUIDE.md) verilib.

## İşə salmaq

.NET 10 SDK və lokal SQL Server Express tələb olunur. Yeni kompüterdə [SQL bağlantısını](GUIDE.md#sql-qoşulması) yoxla və mövcud migration-ı `Update-Database` ilə tətbiq et. Sonra repo qovluğunda bu əmrləri icra et.

```powershell
dotnet build TravelEase.sln
dotnet run --project TravelEase.Presentation
```

Menyuda ↑ və ↓ ilə seçim et, Enter ilə təsdiqlə. Məlumat daxil edərkən geri qayıtmaq üçün `/back` yaz. Tarix formatı `dd.MM.yyyy` şəklindədir. Filtrdə lazım olmayan sahələri Enter ilə keç.

## İlk admin

Yeni hesablar User rolu ilə açılır. Öz sınaq hesabını qeydiyyatdan keçir. SQL Server Management Studio-da aşağıdakı nümunədə e-poçtu həmin hesabın ünvanı ilə əvəz et və əmri icra et. Sonra yenidən daxil ol.

```sql
USE TravelEaseDb;
UPDATE dbo.Users SET Role = N'Admin' WHERE Email = N'admin@example.org';
```

Admin tur yaradır və bütün rezervasiyaları görür. Adi istifadəçi öz rezervasiyalarına baxır, onları dəyişir və ləğv edir. Ləğv tarixçəni saxlayır. Tam silmə yalnız admin üçündür.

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
| nesir/07-auth | Qeydiyyat, giriş, profil və rollar | 3 |
| nesir/08-tours | Tur menyusu, CRUD, axtarış və filtrləmə | 4 |
| nesir/09-bookings | Rezervasiya menyusu, dəyişiklik, ləğv və axtarış | 4 |
| nesir/10-reports | Statistika, yekun testlər və təqdimat təlimatı | 3 |

## SQL bağlantısı

Tədris versiyasında şifrələr görünür və açıq mətn kimi saxlanılır. Yalnız sınaq məlumatlarından istifadə et.

Rezervasiya zamanı Unit of Work tutum yoxlamasını və yazma əməliyyatını eyni tranzaksiyada birləşdirir. Turun sətri kilidlənir. Xəta baş versə, əməliyyat geri qaytarılır.
