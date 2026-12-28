# İşbul.net

ASP.NET Core MVC (.NET 8) ile geliştirilmiş CV hazırlama ve staj başvuru platformu.

## Başlangıç
1. Visual Studio 2022 ile `IsbulNet/IsbulNet.csproj` dosyasını açın.
2. .NET 8 SDK ve ASP.NET ve web geliştirme iş yükünün kurulu olduğundan emin olun.
3. Projeyi çalıştırın.

## Notlar
- Geliştirme sürümü JSON dosya deposu kullanır. Çok kullanıcılı canlıya almadan önce SQL Server/EF Core, güvenli yapılandırma, yedekleme ve dağıtım ayarları yapılmalıdır.
- `App_Data` içindeki kullanıcıya ait veriler ve parola hash'leri depoya eklenmez.
- `.vs`, `bin` ve `obj` gibi yerel Visual Studio/derleme dosyaları depoya eklenmez.
