# TravelEase

C# və SQL ilə tur rezervasiyası üçün tədris layihəsi. İlk beş modulun izahı [kod bələdçisində](GUIDE.md) verilib. Hazırda konsol açılış panelini göstərir.

## İşə salmaq

.NET 10 və ya uyğun daha yeni SDK ilə repo qovluğunda bu əmrləri icra et.

```powershell
dotnet build TravelEase.sln
dotnet run --project TravelEase.Presentation
```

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

5-ci moduldan sonra SQL bağlantısını layihə sahibi quracaq. Bağlantı məlumatlarını və real şifrələri Git-ə əlavə etmə. Tədris versiyasında şifrələr görünəcək və açıq mətn kimi saxlanacaq. Yalnız sınaq məlumatlarından istifadə et.

Rezervasiya zamanı Unit of Work eyni bağlantı və tranzaksiya daxilində tutum yoxlamasını və yazma əməliyyatını birləşdirəcək. Eyni tura paralel sorğular gələndə tutumun aşılmaması üçün əvvəlcə turun sətri kilidlənəcək. Xəta baş versə, əməliyyat geri qaytarılacaq.
