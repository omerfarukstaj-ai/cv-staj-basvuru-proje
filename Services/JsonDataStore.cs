using System.Text.Json;
using IsbulNet.Models;

namespace IsbulNet.Services;

public class JsonDataStore
{
    private readonly string _folder;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public JsonDataStore(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(_folder);
        EnsureSeedData();
    }

    private string PathFor<T>() => Path.Combine(_folder, typeof(T).Name + ".json");

    public async Task<List<T>> GetAll<T>() where T : class
    {
        await _lock.WaitAsync();
        try
        {
            var path = PathFor<T>();
            if (!File.Exists(path)) return new();
            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<T>>(json, _options) ?? new();
        }
        finally { _lock.Release(); }
    }

    public async Task SaveAll<T>(List<T> items) where T : class
    {
        await _lock.WaitAsync();
        try
        {
            var path = PathFor<T>();
            var temp = path + ".tmp";
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(items, _options));
            File.Move(temp, path, true);
        }
        finally { _lock.Release(); }
    }

    private void EnsureSeedData()
    {
        var questionsPath = PathFor<InterviewQuestion>();
        if (!File.Exists(questionsPath))
        {
            var categories = new[]
            {
                ("İnsan Kaynakları", new[] {"Kendinizden bahseder misiniz?","Neden bu şirkette staj yapmak istiyorsunuz?","Güçlü yönleriniz nelerdir?","Geliştirmeniz gereken yönünüz nedir?","Takım çalışmasına yatkın mısınız?","Zor bir durumla nasıl başa çıkarsınız?","Beş yıl sonra kendinizi nerede görüyorsunuz?","Neden sizi seçmeliyiz?","Geri bildirim aldığınızda nasıl davranırsınız?","Başarı sizin için ne ifade ediyor?"}),
                ("Teknik", new[] {"En iyi bildiğiniz programlama dili hangisi?","OOP nedir?","Git ne için kullanılır?","Veritabanı ile tablo arasındaki ilişkiyi açıklayın.","API nedir?","HTTP ve HTTPS arasındaki fark nedir?","Debug işlemini nasıl yaparsınız?","Bir projede hata bulduğunuzda ne yaparsınız?","Frontend ve backend arasındaki fark nedir?","Öğrenmek istediğiniz yeni teknoloji nedir?"}),
                ("Kişisel Gelişim", new[] {"Yeni bir konuyu nasıl öğrenirsiniz?","Zamanınızı nasıl planlarsınız?","Motivasyonunuzu nasıl korursunuz?","Eleştiri karşısında nasıl davranırsınız?","Tek başınıza çalışmayı mı ekip çalışmasını mı tercih edersiniz?","Bir hedef belirleyip gerçekleştirdiğiniz bir örnek verin.","Stres altında nasıl çalışırsınız?","Bilmediğiniz bir görev verildiğinde ne yaparsınız?","Kendinizi nasıl geliştiriyorsunuz?","Başarısız olduğunuz bir deneyimden ne öğrendiniz?"}),
                ("Staj ve İş Hayatı", new[] {"Stajdan beklentileriniz nelerdir?","İş yerinde bir sorun yaşarsanız kime danışırsınız?","İş güvenliği ve kurum kuralları neden önemlidir?","Staj süresince hangi becerileri kazanmak istiyorsunuz?","Birden fazla göreviniz varsa önceliği nasıl belirlersiniz?","İş teslim tarihine yetişemeyeceğinizi anlarsanız ne yaparsınız?","Gizli şirket bilgilerini nasıl korursunuz?","İş yerinde iletişim sizin için neden önemlidir?","Uzaktan çalışmaya uyum sağlayabilir misiniz?","Staj sonunda nasıl bir çıktı üretmek istersiniz?"})
            };
            var list = new List<InterviewQuestion>();
            var id = 1;
            foreach (var group in categories)
                foreach (var q in group.Item2)
                    list.Add(new InterviewQuestion { Id = id++, Category = group.Item1, Question = q, SampleAnswer = "Cevabınızı kendi deneyiminizden kısa ve somut bir örnekle destekleyin. STAR yöntemini (Durum, Görev, Aksiyon, Sonuç) kullanabilirsiniz." });
            File.WriteAllText(questionsPath, JsonSerializer.Serialize(list, _options));
        }
        var internshipsPath = PathFor<Internship>();
        if (!File.Exists(internshipsPath))
            File.WriteAllText(internshipsPath, JsonSerializer.Serialize(new List<Internship>(), _options));
        var usersPath = PathFor<AppUser>();
        if (!File.Exists(usersPath))
            File.WriteAllText(usersPath, JsonSerializer.Serialize(new List<AppUser>(), _options));
        var cvPath = PathFor<CvProfile>();
        if (!File.Exists(cvPath))
            File.WriteAllText(cvPath, JsonSerializer.Serialize(new List<CvProfile>(), _options));
        var appsPath = PathFor<InternshipApplication>();
        if (!File.Exists(appsPath))
            File.WriteAllText(appsPath, JsonSerializer.Serialize(new List<InternshipApplication>(), _options));
    }
}
