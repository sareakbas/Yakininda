using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar ve Konya için örnek veriler ekler:
/// ilçe/mahalleler, kullanıcılar, ilanlar, teklifler, mesajlar, değerlendirmeler ve bildirimler.
///
/// ÖNEMLİ: Örnek verileri değiştirdiğinizde aşağıdaki <see cref="SeedVersion"/> sayısını 1 artırın.
/// Geliştirme ortamında uygulama, veritabanındaki sürüm farklıysa veritabanını silip yeniden kurar.
/// (Canlı ortamda bu silme işlemi asla yapılmaz.)
/// </summary>
public static class DatabaseInitializer
{
    public const int SeedVersion = 5;

    private static readonly Dictionary<string, string[]> KonyaDistricts = new()
    {
        ["Selçuklu"] = new[] { "Akademi", "Beyhekim", "Bosna Hersek", "Buhara", "Feritpaşa", "Ferhuniye", "Kosova", "Sancak", "Yazır", "Yeni İstanbul" },
        ["Meram"] = new[] { "Alavardı", "Dere", "Hasanköy", "Havzan", "Kozağaç", "Lalebahçe", "Melikşah", "Yaka" },
        ["Karatay"] = new[] { "Akabe", "Aziziye", "Fetih", "Hacıveyiszade", "Karaaslan", "Keykubat", "Şemsitebrizi" }
    };

    public static void Initialize(AppDbContext db, bool allowReset)
    {
        if (allowReset && CurrentSeedVersion(db) != SeedVersion)
            db.Database.EnsureDeleted(); // Eski/uyumsuz geliştirme veritabanını kaldır

        db.Database.EnsureCreated();
        if (db.Cities.Any()) return; // Zaten dolu

        Seed(db);
    }

    /// <summary>Veritabanındaki örnek veri sürümü; tablo veya dosya yoksa 0.</summary>
    private static int CurrentSeedVersion(AppDbContext db)
    {
        if (!db.Database.CanConnect()) return 0;

        // Önce tablo var mı diye bakıyoruz (eski sürümlerde SeedInfos tablosu yoktu).
        // Böylece terminale gereksiz hata kaydı düşmüyor.
        var connection = db.Database.GetDbConnection();
        var wasOpen = connection.State == System.Data.ConnectionState.Open;
        if (!wasOpen) connection.Open();
        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = db.Database.IsSqlite()
                ? "SELECT count(*) FROM sqlite_master WHERE type = 'table' AND name = 'SeedInfos'"
                : "SELECT count(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'SeedInfos'";
            if (Convert.ToInt32(command.ExecuteScalar()) == 0) return 0;

            command.CommandText = "SELECT MAX(Version) FROM SeedInfos";
            var value = command.ExecuteScalar();
            return value is null or DBNull ? 0 : Convert.ToInt32(value);
        }
        finally
        {
            if (!wasOpen) connection.Close();
        }
    }

    private static void Seed(AppDbContext db)
    {
        var now = DateTime.Now;
        var today = DateTime.Today;

        // ============================================================ 1) Konum: yalnızca Konya
        var konya = new City { Name = "Konya" };
        foreach (var (district, neighborhoods) in KonyaDistricts)
            konya.Districts.Add(new District { Name = district, Neighborhoods = neighborhoods.Select(n => new Neighborhood { Name = n }).ToList() });
        db.Cities.Add(konya);
        db.SaveChanges();

        var nb = db.Neighborhoods.ToDictionary(n => n.Name, n => n.Id);

        // ============================================================ 2) Kullanıcılar (şifre: Demo123)
        var hasher = new PasswordHasher<User>();
        User U(string name, string phone, string neighborhood, bool verified, int daysAgo, string? email = null)
        {
            var u = new User
            {
                FullName = name, Phone = phone, Email = email, NeighborhoodId = nb[neighborhood],
                IsVerified = verified, CreatedAt = now.AddDays(-daysAgo).AddHours(-daysAgo % 7)
            };
            u.PasswordHash = hasher.HashPassword(u, "Demo123");
            return u;
        }

        var admin = U("Yönetici", "05000000000", "Bosna Hersek", true, 90, "yonetici@yakininda.test");
        admin.Role = UserRole.Admin;
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123");

        // --- Selçuklu
        var ayse = U("Ayşe Demir", "05551112233", "Bosna Hersek", true, 60);
        var mehmet = U("Mehmet Kaya", "05554445566", "Bosna Hersek", true, 58, "mehmet.kaya@ornek.test");
        var fatma = U("Fatma Yıldız", "05557778899", "Yazır", true, 55);
        var elif = U("Elif Arslan", "05421234567", "Akademi", false, 20, "elif.arslan@ornek.test");
        var kemal = U("Kemal Öztürk", "05329876543", "Feritpaşa", true, 45);
        var zehra = U("Zehra Koç", "05061112244", "Bosna Hersek", true, 40);
        var mustafa = U("Mustafa Şahin", "05362223344", "Sancak", false, 15);
        var hatice = U("Hatice Aydın", "05447778800", "Bosna Hersek", false, 10);
        var emine = U("Emine Yılmaz", "05351234455", "Kosova", true, 50);
        var aliRiza = U("Ali Rıza Doğan", "05059876655", "Beyhekim", true, 38);
        var burak = U("Burak Aksoy", "05427771122", "Buhara", true, 30, "burak.aksoy@ornek.test");
        var selin = U("Selin Kurt", "05384445577", "Ferhuniye", true, 26);
        var serkan = U("Serkan Yıldırım", "05358887766", "Yeni İstanbul", false, 22);
        // --- Meram
        var hasan = U("Hasan Çelik", "05553334455", "Yaka", false, 35);
        var osman = U("Osman Güneş", "05362229911", "Kozağaç", true, 33);
        var zeynep = U("Zeynep Ateş", "05531238899", "Havzan", true, 29, "zeynep.ates@ornek.test");
        var yusuf = U("Yusuf Erdem", "05445556677", "Lalebahçe", false, 18);
        var hacer = U("Hacer Polat", "05075553311", "Dere", false, 42);
        var omer = U("Ömer Faruk Çınar", "05346667788", "Melikşah", true, 27);
        // --- Karatay
        var gulsum = U("Gülsüm Karaca", "05428889900", "Aziziye", false, 36);
        var ibrahim = U("İbrahim Tekin", "05302223355", "Fetih", true, 44);
        var merve = U("Merve Uçar", "05061237788", "Akabe", true, 24, "merve.ucar@ornek.test");
        var ramazan = U("Ramazan Kılıç", "05519990011", "Hacıveyiszade", false, 12);
        var nuriye = U("Nuriye Bozkurt", "05384441100", "Keykubat", true, 48);

        serkan.IsBlocked = true; // Bildirimler sonucu yönetici tarafından engellendi

        db.Users.AddRange(admin, ayse, mehmet, fatma, elif, kemal, zehra, mustafa, hatice, emine, aliRiza, burak, selin, serkan,
            hasan, osman, zeynep, yusuf, hacer, omer, gulsum, ibrahim, merve, ramazan, nuriye);
        db.SaveChanges();

        // ============================================================ 3) İlanlar
        var requests = new List<HelpRequest>();
        HelpRequest Ad(User owner, RequestCategory cat, string title, string desc, TimeSpan ago, int? neededInDays = null, bool urgent = false)
        {
            var r = new HelpRequest
            {
                OwnerId = owner.Id, NeighborhoodId = owner.NeighborhoodId, Category = cat,
                Title = title, Description = desc, CreatedAt = now - ago,
                NeededBy = neededInDays.HasValue ? today.AddDays(neededInDays.Value) : null,
                IsUrgent = urgent
            };
            requests.Add(r);
            return r;
        }
        static TimeSpan M(int minutes) => TimeSpan.FromMinutes(minutes);
        static TimeSpan H(double hours) => TimeSpan.FromHours(hours);
        static TimeSpan D(double days) => TimeSpan.FromDays(days);

        // ---------------- Açık ilanlar: Selçuklu
        var charger = Ad(elif, RequestCategory.Borrow, "Type-C şarj aleti lazım (1 günlüğüne)",
            "Şarj aletim bozuldu, yenisi yarın kargoyla geliyor. Bu akşam telefonumu şarj etmem gerekiyor; ödünç verebilecek olursa yarın öğlene kadar teslim ederim. Kampüse yakın oturuyorum.", M(25), 0, urgent: true);
        var drill = Ad(kemal, RequestCategory.Borrow, "Darbeli matkap ödünç alabilir miyim?",
            "Salona iki duvar rafı asacağım. Yarım saatlik iş, aynı gün temiz şekilde geri getiririm. 6 mm beton ucu da varsa çok iyi olur.", H(2), 2);
        var ladder = Ad(ayse, RequestCategory.Borrow, "3 basamaklı merdiven ya da uzanacak biri",
            "Mutfak dolabının üst rafındaki tencereleri indirmem gerekiyor, sandalyeye çıkmaya korkuyorum. Merdiven ödünç verebilecek ya da gelip indirebilecek biri olursa sevinirim.", H(4));
        var stroller = Ad(zehra, RequestCategory.Borrow, "Hafta sonu için katlanabilir bebek arabası",
            "Torunum cumartesi sabahı 3 günlüğüne kalmaya geliyor. Katlanabilir bir bebek arabasına ihtiyacımız var; pazartesi akşamı temizlenmiş olarak teslim ederim.", H(7), 4);
        var bloodPressure = Ad(hatice, RequestCategory.Borrow, "Dijital tansiyon aleti (birkaç günlüğüne)",
            "Doktorum 3 gün boyunca sabah-akşam tansiyonumu ölçüp not almamı istedi. Kolumdan ölçen bir alet ödünç verebilecek ya da kullanmayı gösterebilecek biri arıyorum.", H(10), 1);
        var bread = Ad(ayse, RequestCategory.Market, "Marketten ekmek, süt ve yumurta",
            "2 ekmek, 1 litre yarım yağlı süt, 10'lu yumurta. Mahalledeki BİM'den alınabilir. Parasını kapıda nakit öderim, 3. kattayım, asansör var.", H(1), 0);
        var water = Ad(mustafa, RequestCategory.Carrying, "2 damacana suyu 4. kata çıkarmak",
            "Su bayisi damacanaları apartman girişine bıraktı. Bel fıtığım olduğu için taşıyamıyorum, asansör yok. Evde içme suyu kalmadı. 5 dakikalık iş.", H(3), 0, urgent: true);
        var eDevlet = Ad(hatice, RequestCategory.Paperwork, "e-Devlet'ten belge almama yardım",
            "Emekli olduğuma dair belgeyi e-Devlet'ten almam gerekiyor. Şifrem var ama ekranları takip edemiyorum. Evde bilgisayar var, 10-15 dakikanızı alır.", D(1), 3);
        var gasBill = Ad(fatma, RequestCategory.Paperwork, "Doğalgaz faturamı yatırabilir misiniz?",
            "Son ödeme tarihi cuma. İnternetten ödemeyi bilmiyorum, faturayı ve parayı elden veririm. Dekontu getirmeniz yeterli.", D(1.2), 2);
        var whatsapp = Ad(fatma, RequestCategory.Other, "Yeni telefonuma WhatsApp kurulumu",
            "Oğlum yeni telefon aldı. WhatsApp'ı kurup çocuklarımın ve torunlarımın numaralarını kaydedecek, görüntülü aramayı gösterecek biri lazım.", H(20));
        var catCare = Ad(kemal, RequestCategory.Other, "Hafta sonu kedime mama ve su",
            "Cumartesi-pazar memlekete gidiyorum. İki gün sabahları kedimin mamasını ve suyunu koyacak, kumunu kontrol edecek bir komşu arıyorum. Anahtarı yüz yüze teslim ederim.", D(2.1), 6);
        var curtain = Ad(emine, RequestCategory.Other, "Perdeyi raya geri takmak",
            "Salon perdesi raydan çıktı. Merdivene çıkmam doktor tarafından yasak. Takmak 10 dakika sürer, çayımı içersiniz.", H(5));
        var jumper = Ad(aliRiza, RequestCategory.Borrow, "Akü takviye kablosu",
            "Arabam sabah çalışmadı, akü bitmiş. Takviye kablosu olan ya da arabasıyla takviye yapabilecek biri olursa işe geç kalmayacağım.", M(40), 0, urgent: true);
        var pump = Ad(selin, RequestCategory.Borrow, "Bisiklet pompası (5 dakikalık)",
            "Bisikletimin lastiği indi. Hem ince (Presta) hem kalın sibop uyan bir pompa lazım; kapınızın önünde şişirip hemen geri veririm.", H(6));
        var laptopHelp = Ad(emine, RequestCategory.Paperwork, "Hastane randevusu almama yardım (MHRS)",
            "Kardiyoloji için MHRS'den randevu almam gerekiyor ama telefonda uygulamayı kullanamıyorum. Yanımda oturup gösterebilecek biri arıyorum.", D(1.5), 2);

        // ---------------- Açık ilanlar: Meram
        var hospital = Ad(hasan, RequestCategory.Companion, "Perşembe hastane randevusuna eşlik",
            "Meram Tıp Fakültesi'nde saat 10:00'da göz kontrolüm var. Göz damlası sonrası görüşüm bulanıklaşıyor; dönüşte taksiye kadar eşlik edecek biri olursa çok iyi olur.", D(2), 5);
        var bazaar = Ad(hasan, RequestCategory.Market, "Cuma pazarından meyve ve sebze",
            "1 kg domates, 1 kg salkım üzüm, 2 demet maydanoz, 1 kg patates. Parasını teslimde öderim.", M(50), 2);
        var fridge = Ad(osman, RequestCategory.Carrying, "Yeni buzdolabını mutfağa taşımak",
            "Mağaza buzdolabını kapıya kadar getirdi ama içeri sokmadı. 2 kişi yeterli, zemin kat. Yarım saat sürmez.", H(8), 1);
        var pots = Ad(zeynep, RequestCategory.Borrow, "Büyük tencere ve tepsiler (cumartesi için)",
            "Cumartesi evde mevlit okutacağız. 2 büyük tencere (en az 10 litre) ve 4 tepsi ödünç alabilirsem çok sevinirim; pazar günü yıkanmış teslim ederim.", D(1), 3);
        var insulin = Ad(hacer, RequestCategory.Pharmacy, "Eczaneden insülin kalemi iğnesi",
            "Raporlu kullanıyorum, mahalledeki Dere Eczanesi beni tanıyor. Sadece gidip alıp getirmeniz yeterli, ücretini öderim. Akşam dozum için lazım.", H(3), 0, urgent: true);
        var homework = Ad(yusuf, RequestCategory.Other, "Oğluma kesirler konusunda ders desteği",
            "5. sınıf, kesirlerde zorlanıyor. Hafta içi bir akşam 1 saatliğine konuyu anlatabilecek bir öğretmen/öğrenci arıyorum.", D(3));

        // ---------------- Açık ilanlar: Karatay
        var groceries = Ad(gulsum, RequestCategory.Market, "Un, yağ ve şeker (ağır alışveriş)",
            "5 kg un, 2 litre ayçiçek yağı, 2 kg toz şeker. Ağır olduğu için kendim taşıyamıyorum. Mahalledeki A101 yakın.", H(9), 1);
        var nuriyeHospital = Ad(nuriye, RequestCategory.Companion, "Salı günü hastane kontrolüne eşlik",
            "Konya Şehir Hastanesi'nde salı 09:30 dahiliye randevum var. Yalnız gitmeye çekiniyorum; yanımda olacak biri yeterli, taksi parası benden.", D(1.3), 3);
        var shovel = Ad(ramazan, RequestCategory.Borrow, "Kar küreği ödünç",
            "Kapının önü buz tuttu, yaşlı annem düşmesin diye temizlemek istiyorum. Bir günlüğüne kar küreği yeterli.", H(12), 1);
        var wheelchair = Ad(merve, RequestCategory.Borrow, "Tekerlekli sandalye (1 hafta)",
            "Babam diz ameliyatı oldu. Kontrollere götürmek için 1 haftalığına katlanabilir tekerlekli sandalye arıyoruz. Teslim alıp geri getirebiliriz.", D(2.5), 2);
        var medicine = Ad(gulsum, RequestCategory.Pharmacy, "Reçeteli ilaçlarımı eczaneden almak",
            "Tansiyon ve kolesterol ilaçlarım bitti, reçetem e-Nabız'da. Aziziye'deki eczaneden alınabilir.", D(4));

        // ---------------- Devam eden ilanlar (yardımcı seçilmiş, mesajlaşılıyor)
        var emineMarket = Ad(emine, RequestCategory.Market, "Haftalık market alışverişi",
            "Liste: 1 kg tavuk göğsü, yoğurt, 2 ekmek, zeytin, peynir, 1 kg portakal. Parasını teslimde nakit öderim.", D(1), 1);
        var gulsumBill = Ad(gulsum, RequestCategory.Paperwork, "Su faturamı yatırmak",
            "KOSKİ su faturamı yatıracak biri. Faturayı ve parayı elden veririm.", D(2), 2);
        var hasanCarry = Ad(hasan, RequestCategory.Carrying, "Kışlık odunları kömürlüğe taşımak",
            "1 çuval kömür ve birkaç sepet odun var, bahçeden bodrumdaki kömürlüğe taşınacak.", D(1.5), 2);

        // ---------------- Tamamlanmış ilanlar (değerlendirmeler bunlardan)
        var doneCarpet = Ad(ayse, RequestCategory.Carrying, "Halıyı yıkamacıya götürmek", "Salon halısını mahalledeki halı yıkamacıya götürecek biri.", D(20));
        var donePharmacy = Ad(fatma, RequestCategory.Pharmacy, "Eczaneden ilaç", "Tansiyon ilacımı eczaneden alacak biri.", D(16));
        var doneBoiler = Ad(emine, RequestCategory.Other, "Kombi basıncı düştü", "Kombinin su basıncı düştü, nasıl dolduracağımı bilmiyorum.", D(14));
        var doneMarket = Ad(hacer, RequestCategory.Market, "Marketten alışveriş", "Sebze, meyve ve ekmek.", D(12));
        var doneBill = Ad(nuriye, RequestCategory.Paperwork, "Elektrik faturası", "Elektrik faturamı yatıracak biri.", D(11));
        var doneSofa = Ad(osman, RequestCategory.Carrying, "Koltuk takımını taşımak", "Eski koltuğu aşağı indirip yenisini yukarı çıkarmak.", D(10));
        var doneLaptop = Ad(elif, RequestCategory.Borrow, "Laptop şarj aleti (Lenovo)", "Sınav haftası, şarj aletim bozuldu, 2 günlüğüne lazım.", D(9));
        var doneBread = Ad(mustafa, RequestCategory.Market, "Ekmek ve gazete", "Sabah 2 ekmek ve gazete.", D(8));
        var doneHospital = Ad(nuriye, RequestCategory.Companion, "Göz doktoruna eşlik", "Göz doktoru randevusu için eşlik.", D(7));
        var doneMhrs = Ad(hacer, RequestCategory.Paperwork, "MHRS'den randevu almak", "Dahiliye için randevu.", D(6));
        var doneDrill = Ad(zehra, RequestCategory.Borrow, "Matkap ödünç", "Perde rayı için matkap.", D(5));

        // ---------------- Kaldırılmış ilan
        var cancelled = Ad(zehra, RequestCategory.Carrying, "Tüp değiştirmek", "Mutfak tüpü bitti, yenisini takacak biri.", D(4));
        cancelled.Status = RequestStatus.Cancelled;

        db.HelpRequests.AddRange(requests);
        db.SaveChanges();

        // ============================================================ 4) Teklifler, seçimler, mesajlar, puanlar
        void Offer(HelpRequest r, User helper, string? note, TimeSpan ago) =>
            db.HelpOffers.Add(new HelpOffer { HelpRequestId = r.Id, HelperId = helper.Id, Note = note, CreatedAt = now - ago });

        void Assign(HelpRequest r, User helper, TimeSpan ago, string? note = null)
        {
            db.HelpOffers.Add(new HelpOffer { HelpRequestId = r.Id, HelperId = helper.Id, Note = note, Status = OfferStatus.Accepted, CreatedAt = now - ago - H(1) });
            r.HelperId = helper.Id;
            r.Status = RequestStatus.Assigned;
            r.AssignedAt = now - ago;
        }

        void Msg(HelpRequest r, User from, string text, TimeSpan ago) =>
            db.Messages.Add(new Message { HelpRequestId = r.Id, SenderId = from.Id, Text = text, SentAt = now - ago });

        void Complete(HelpRequest r, User helper, int ownerScore, string? ownerComment, int helperScore, string? helperComment)
        {
            Assign(r, helper, (now - r.CreatedAt) - H(2));
            r.Status = RequestStatus.Completed;
            r.CompletedAt = r.CreatedAt.AddDays(1);
            db.Ratings.Add(new Rating { HelpRequestId = r.Id, FromUserId = r.OwnerId, ToUserId = helper.Id, Score = ownerScore, Comment = ownerComment, CreatedAt = r.CompletedAt.Value.AddHours(1) });
            db.Ratings.Add(new Rating { HelpRequestId = r.Id, FromUserId = helper.Id, ToUserId = r.OwnerId, Score = helperScore, Comment = helperComment, CreatedAt = r.CompletedAt.Value.AddHours(2) });
        }

        // --- Bekleyen teklifler
        Offer(bread, zehra, "Akşam 18:30'da işten dönerken alıp getirebilirim.", M(40));
        Offer(bread, hatice, "Ben de BİM'e gidiyorum, hemen getiririm.", M(15));
        Offer(ladder, zehra, "Evde 3 basamaklı merdivenim var, getirip indirebilirim.", H(3));
        Offer(charger, kemal, "Samsung hızlı şarj aletim var, kapıya bırakabilirim.", M(10));
        Offer(charger, burak, "Yurtta yedek kablom var, istersen getireyim.", M(5));
        Offer(eDevlet, elif, "Bilgisayardan anlarım, yarın öğleden sonra uğrayabilirim.", H(12));
        Offer(eDevlet, burak, null, H(6));
        Offer(fridge, omer, "Kardeşimle beraber geliriz, akşam 7 uygun mu?", H(5));
        Offer(curtain, aliRiza, "İşten çıkınca uğrarım, 15 dakikada hallederiz.", H(2));
        Offer(nuriyeHospital, ibrahim, "Salı izinliyim, sizi evden alıp götürebilirim.", D(1));
        Offer(nuriyeHospital, merve, null, H(20));
        Offer(groceries, ramazan, "Arabam var, yarın sabah getiririm.", H(4));
        Offer(pots, osman, "Hanımın büyük tencereleri var, cuma akşamı bırakırız.", H(18));
        Offer(homework, zeynep, "Matematik öğretmeniyim, çarşamba akşamı gelebilirim.", D(2));
        Offer(drill, mehmet, "Bosch darbeli matkabım var, uçlarıyla birlikte veririm.", H(1));

        // --- Devam edenler + mesajlar
        Assign(emineMarket, burak, H(20), "Yarın derse giderken alırım.");
        Msg(emineMarket, burak, "Merhaba Emine teyze, listeyi aldım. Yarın 17:00 gibi getirsem uygun mu?", H(19));
        Msg(emineMarket, emine, "Çok uygun evladım, Allah razı olsun. Tavuk göğsü olmazsa but da olur.", H(18));
        Msg(emineMarket, burak, "Tamamdır, kapıya gelince ararım.", H(17.5));

        Assign(gulsumBill, merve, D(1));
        Msg(gulsumBill, merve, "Gülsüm Hanım merhaba, faturayı bugün öğleden sonra almaya gelebilirim.", H(22));
        Msg(gulsumBill, gulsum, "Tamam kızım, evdeyim. Zile iki kere basarsan açarım.", H(21));

        Assign(hasanCarry, omer, H(30), "Cumartesi sabahı müsaitim.");
        Msg(hasanCarry, omer, "Hasan amca cumartesi 10:00'da geliyorum, eldiven getiriyorum.", H(28));

        // --- Tamamlananlar + değerlendirmeler
        Complete(doneCarpet, mehmet, 5, "Çok kibar ve dakikti, halıyı yıkamacıdan geri de getirdi. Allah razı olsun.", 5, "Ayşe teyzeye yardım etmek çok keyifliydi.");
        Complete(donePharmacy, mehmet, 5, "Aynı gün getirdi, para üstünü kuruşu kuruşuna verdi.", 5, null);
        Complete(doneBoiler, aliRiza, 5, "Kombiyi doldurup nasıl yapılacağını da kağıda yazdı. Çok teşekkürler.", 5, "Emine teyzenin çayı çok güzeldi.");
        Complete(doneMarket, zeynep, 5, "Kızım gibi ilgilendi, poşetleri mutfağa kadar taşıdı.", 4, null);
        Complete(doneBill, ibrahim, 4, "Faturayı yatırdı, dekontu getirdi. Biraz geç geldi ama sorun değil.", 5, "Nuriye teyze çok tatlı biri.");
        Complete(doneSofa, omer, 5, "İki kişi gelip yarım saatte hallettiler. Çok güçlü ve dikkatliler.", 5, null);
        Complete(doneLaptop, selin, 5, "Sınav haftamı kurtardı! Şarj aletini kapıma kadar getirdi.", 5, "Zamanında ve temiz geri getirdi, tekrar veririm.");
        Complete(doneBread, serkan, 1, "Geç geldi, para üstünü vermedi. Telefonlarıma da çıkmadı.", 3, null);
        Complete(doneHospital, merve, 5, "Hastanede her şeyi o halletti, çok sabırlıydı.", 5, null);
        Complete(doneMhrs, zeynep, 4, "Randevuyu aldı, nasıl yapılacağını da gösterdi.", 5, null);
        Complete(doneDrill, kemal, 5, "Matkabı uçlarıyla getirdi, kullanmayı da gösterdi.", 5, "Zehra Hanım matkabı temiz teslim etti.");

        // ============================================================ 5) Kullanıcı bildirimleri (yönetici panelinde görünür)
        db.Complaints.AddRange(
            new Complaint { ReporterId = mustafa.Id, ReportedUserId = serkan.Id, HelpRequestId = doneBread.Id,
                Reason = "Ekmek parasının üstünü vermedi, sonra telefonlarıma çıkmadı.", IsResolved = true, CreatedAt = now.AddDays(-7) },
            new Complaint { ReporterId = hacer.Id, ReportedUserId = serkan.Id,
                Reason = "Mesajlarında uygunsuz ifadeler kullandı, rahatsız oldum.", IsResolved = true, CreatedAt = now.AddDays(-6) },
            new Complaint { ReporterId = kemal.Id, ReportedUserId = yusuf.Id,
                Reason = "Ödünç verdiğim merdiveni söz verdiği gün getirmedi, iki gündür telefonlarıma dönmüyor.", CreatedAt = now.AddDays(-1).AddHours(-3) },
            new Complaint { ReporterId = hatice.Id, ReportedUserId = mustafa.Id, HelpRequestId = water.Id,
                Reason = "Damacana ilanı için gittim, kapıyı açmadı ve telefonu kapalıydı. Boşuna gidip geldim.", CreatedAt = now.AddHours(-2) },
            new Complaint { ReporterId = nuriye.Id, ReportedUserId = ramazan.Id,
                Reason = "Mesajlaşırken kaba ve sinirli bir dil kullandı.", CreatedAt = now.AddHours(-9) });

        db.SeedInfos.Add(new SeedInfo { Version = SeedVersion });
        db.SaveChanges();
    }
}
