# İşbul.net

ASP.NET Core MVC (.NET 8) ile hazırlanmış CV ve staj hazırlık uygulaması başlangıç projesi.

## Açma
1. ZIP dosyasını bir klasöre çıkarın.
2. `IsbulNet.csproj` dosyasını Visual Studio 2022 ile açın.
3. Gerekirse Visual Studio Installer üzerinden **ASP.NET and web development** iş yükünü yükleyin.
4. Üst araç çubuğundan `https` profilini seçip çalıştırın.

Bu sürüm SQL Server kurulumunu zorunlu kılmamak için JSON dosya deposu kullanır. Veriler ilk çalıştırmada `App_Data` klasöründe oluşturulur. Bu yaklaşım demo/ödev ve tek sunuculu küçük kullanım içindir; eşzamanlı yoğun kullanım, çoklu sunucu veya gerçek üretim ortamı için SQL Server + EF Core'a geçilmelidir.

## İşveren hesabı
İlk çalıştırmada kayıt olan hesaplar normal kullanıcıdır. Admin/işveren rolünü güvenli biçimde vermek için:
- Uygulamayı durdurun.
- `App_Data/AppUser.json` dosyasını açın.
- İşveren yapılacak kullanıcının kaydında `"Role": "User"` değerini `"Role": "Employer"` yapın.
- Dosyayı kaydedip uygulamayı yeniden başlatın.

İşveren hesabını herkese açık kayıt formundan oluşturmak mümkün değildir.

## İçerik
- Kayıt / giriş / çıkış (PBKDF2 parola özeti ve cookie auth)
- CV bilgilerini kaydetme, iki şablon, canlı ön izleme, yazdırma/PDF
- Dört kategoride 40 mülakat sorusu
- Staj ilanlarını listeleme ve başvuru yapma
- Kişisel başvuru takip sayfası
- İşveren paneli: ilan ekleme, başvuru durumunu/notunu güncelleme
- Responsive arayüz ve boş çerçeveli görsel alanları

## Notlar
- JSON dosyaları kişisel veri içerebilir. `App_Data` klasörünü herkese açık statik dosya olarak sunmayın; mevcut yapı bunu sunmaz.
- Bu paket geliştirme başlangıcıdır. Canlıya almadan önce HTTPS, yedekleme, veri koruma, CSRF, rate limiting, e-posta doğrulama ve kapsamlı test eklenmelidir.
