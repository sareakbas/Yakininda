# 🏘️ Yakınında

Günlük işlerinde (market, eczane, eşya taşıma, fatura, refakat…) yardıma ihtiyaç duyan kişilerle
yardım etmek isteyen komşuları buluşturan web uygulaması.

Selçuk Üniversitesi – Bilgisayar Mühendisliği – **Topluma Hizmet Uygulamaları** dersi projesi.

---

## 🚀 Çalıştırma

Gerekenler: [.NET 9 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet run --project src/Yakininda.Web
```

Tarayıcıda **http://localhost:5080** adresini açın. İlk çalıştırmada veritabanı (`yakininda.db`)
otomatik oluşturulur ve örnek veriler eklenir.

### Demo hesaplar

Yönetici dışındaki **tüm hesapların şifresi `Demo123`**. Giriş için telefon numarası boşluklu ya da boşluksuz yazılabilir.

| Kim | Telefon | Şifre | Rol / Durum |
|---|---|---|---|
| Yönetici | 0500 000 00 00 | `Admin123` | Yönetici (yönetim paneli) |

#### Selçuklu

| Kim | Mahalle | Telefon | Onaylı | Ne denenebilir? |
|---|---|---|---|---|
| Ayşe Demir | Bosna Hersek | 0555 111 22 33 | ✔ | "Marketten ekmek" ilanına 2 teklif gelmiş, merdiven ilanına 1 teklif |
| Mehmet Kaya | Bosna Hersek | 0555 444 55 66 | ✔ | Gönüllü; profilinde 5 yıldızlı yorumlar, matkap ilanına teklif vermiş |
| Zehra Koç | Bosna Hersek | 0506 111 22 44 | ✔ | Bebek arabası ilanı; başka ilanlara teklif vermiş |
| Hatice Aydın | Bosna Hersek | 0544 777 88 00 | | Tansiyon aleti ve e-Devlet ilanları (e-Devlet'e 2 teklif) |
| Fatma Yıldız | Yazır | 0555 777 88 99 | ✔ | Doğalgaz faturası ve WhatsApp kurulumu ilanları |
| Elif Arslan | Akademi | 0542 123 45 67 | | "Type-C şarj aleti" ilanı (2 teklif) |
| Kemal Öztürk | Feritpaşa | 0532 987 65 43 | ✔ | Matkap ve "kedime mama" ilanları; Yusuf'u bildirmiş |
| Mustafa Şahin | Sancak | 0536 222 33 44 | | Damacana ilanı; hakkında bekleyen 1 bildirim var |
| Emine Yılmaz | Kosova | 0535 123 44 55 | ✔ | Perde ve MHRS ilanları; devam eden market ilanında Burak'la mesajlaşma |
| Ali Rıza Doğan | Beyhekim | 0505 987 66 55 | ✔ | Akü takviye kablosu ilanı |
| Burak Aksoy | Buhara | 0542 777 11 22 | ✔ | Gönüllü öğrenci; Emine'nin market ilanını üstlenmiş |
| Selin Kurt | Ferhuniye | 0538 444 55 77 | ✔ | Bisiklet pompası ilanı |
| Serkan Yıldırım | Yeni İstanbul | 0535 888 77 66 | | **Engellenmiş** – giriş yapamaz (bildirimler sonucu) |

#### Meram

| Kim | Mahalle | Telefon | Onaylı | Ne denenebilir? |
|---|---|---|---|---|
| Hasan Çelik | Yaka | 0555 333 44 55 | | Hastane refakati ve pazar ilanları; odun taşıma ilanında Ömer'le mesajlaşma |
| Osman Güneş | Kozağaç | 0536 222 99 11 | ✔ | Buzdolabı taşıma ilanı (1 teklif) |
| Zeynep Ateş | Havzan | 0553 123 88 99 | ✔ | Büyük tencere ilanı; profilinde 5 yıldızlı yorumlar |
| Yusuf Erdem | Lalebahçe | 0544 555 66 77 | | Ders desteği ilanı; hakkında bekleyen 1 bildirim var |
| Hacer Polat | Dere | 0507 555 33 11 | | İnsülin iğnesi ilanı |
| Ömer Faruk Çınar | Melikşah | 0534 666 77 88 | ✔ | Gönüllü; Hasan'ın odun taşıma ilanını üstlenmiş |

#### Karatay

| Kim | Mahalle | Telefon | Onaylı | Ne denenebilir? |
|---|---|---|---|---|
| Gülsüm Karaca | Aziziye | 0542 888 99 00 | | Un-yağ ve ilaç ilanları; su faturası ilanında Merve'yle mesajlaşma |
| İbrahim Tekin | Fetih | 0530 222 33 55 | ✔ | Gönüllü; Nuriye'nin hastane ilanına teklif vermiş |
| Merve Uçar | Akabe | 0506 123 77 88 | ✔ | Tekerlekli sandalye ilanı; Gülsüm'ün faturasını üstlenmiş |
| Ramazan Kılıç | Hacıveyiszade | 0551 999 00 11 | | Kar küreği ilanı; hakkında bekleyen 1 bildirim var |
| Nuriye Bozkurt | Keykubat | 0538 444 11 00 | ✔ | Hastane kontrolü ilanı (2 teklif) |

**Örnek veriler (yalnızca Konya):** Selçuklu, Meram ve Karatay'dan 25 mahalle, 25 kullanıcı ve 41 ilan:
- 26 açık ilan (4'ü acil: şarj aleti, akü kablosu, insülin iğnesi, damacana): ödünç eşya (şarj aleti, matkap, akü takviye kablosu, tekerlekli sandalye, büyük tencere…),
  market/pazar, taşıma, e-Devlet/MHRS/fatura yardımı, hastane refakati, evcil hayvan bakımı
- 3 devam eden ilan (yardımcı seçilmiş, mesajlaşma var), 11 tamamlanmış ilan (22 değerlendirme), 1 kaldırılmış ilan
- 5 kullanıcı bildirimi (3 bekleyen, 2 çözülmüş) ve bildirimler sonucu engellenmiş 1 kullanıcı (Serkan Yıldırım)

> **Örnek veriler nasıl güncellenir?** `DatabaseInitializer.cs` içindeki verileri değiştirdikten sonra
> `SeedVersion` sayısını 1 artırın. Geliştirme ortamında uygulama açılırken veritabanı kendiliğinden
> silinip yeniden kurulur (bu sırada sizin eklediğiniz deneme kayıtları da silinir). Canlı ortamda bu yapılmaz.

---

## 🧱 Katmanlı yapı

```
src/
├── Yakininda.Entities     → Varlıklar: tabloların C# karşılıkları (User, HelpRequest, ...)
├── Yakininda.DataAccess   → Veri erişimi: AppDbContext (EF Core) + genel Repository<T>
├── Yakininda.Business     → İş kuralları: servisler (UserService, HelpRequestService, ...)
└── Yakininda.Web          → Arayüz: ASP.NET Core MVC (Controller + Razor View + CSS/JS)
```

Bağımlılık yönü tek yönlüdür: **Web → Business → DataAccess → Entities**

- **Controller** formdan gelen veriyi alır, ilgili **servisi** çağırır, sonucu ekrana verir. İş kuralı içermez.
- **Servis** tüm kuralları uygular (ör. "kendi talebine teklif veremezsin") ve `Result` döner.
  Hata varsa `Result.Error` içinde kullanıcıya gösterilecek Türkçe mesaj bulunur.
- **Repository** veritabanına erişimin tek kapısıdır (`Query`, `GetByIdAsync`, `AddAsync`, `SaveAsync`).

### Tablolar

| Tablo | Açıklama |
|---|---|
| Cities / Districts / Neighborhoods | İl → İlçe → Mahalle |
| Users | Kullanıcılar (telefon ile giriş, şifre hash'li saklanır) |
| HelpRequests | Yardım talepleri |
| HelpOffers | Gönüllülerin "yardım etmek istiyorum" teklifleri |
| Messages | Talep sahibi ile seçilen gönüllü arasındaki mesajlar |
| Ratings | Yardım sonrası verilen puanlar (1–5) |
| Complaints | Şikâyetler (yönetici inceler) |

### Talep akışı

```
[Yardım bekliyor] --gönüllü teklif verir--> sahibi birini seçer --> [Yardımcı bulundu]
        ^                                                                  |
        └──────────── gönüllü vazgeçerse ──────────────────────────────────┤
                                                                           v
                                          sahibi "Yardımı aldım" der --> [Tamamlandı] --> puanlama
(sahibi her an "İptal" edebilir --> [İptal edildi])
```

### Gizlilik

- Açık adres hiç istenmez; yakınlık mahalle/ilçe eşleşmesiyle bulunur.
- Listelerde soyadı kısaltılır ("Ayşe D.").
- Telefon numarası **yalnızca** talep sahibi bir gönüllüyü seçtikten sonra iki tarafa gösterilir.
- Mesajlaşma da yalnızca seçimden sonra açılır.

---

## 🖥️ Arayüz

- **Giriş / Kayıt:** solda uygulamanın tanıtımı ve "Nasıl kullanılır?" adımları, sağda sekmeli form
- **Ana sayfa (İlanlar):** ilan vitrini. Arama, Mahallem / İlçem / Tüm şehir seçimi, kategori filtreleri.
  Her kartta doğrudan **"🤝 Yardımcı olabilirim"** düğmesi
- **Sidebar:** İlan Ver, İlanlar, İlanlarım, Yardımlarım, Profilim, (Yönetim), yazı boyutu, Çıkış.
  ☰ düğmesiyle masaüstünde daraltılıp genişletilir (seçim hatırlanır), telefonda soldan açılır
- **Acil ilanlar:** İlan verirken "Acil – hemen lazım" seçilebilir (akü takviyesi, şarj aleti, ilaç gibi).
  Acil ilanlar ana sayfanın en üstünde kırmızı "Acil ilanlar" bölümünde, "ACİL · Hemen lazım" etiketiyle gösterilir
- **İlan detayı:** solda ilan, sağda işlem paneli (gelen teklifler → Kabul Et, telefon, mesaj)

### Erişilebilirlik (yaşlı kullanıcılar için)

- 19px taban yazı boyutu + **A− / A+** düğmeleri (seçim hatırlanır)
- En az 48–56px yüksekliğinde büyük düğmeler, her simgenin yanında yazı
- Yüksek renk kontrastı, belirgin klavye odak çerçevesi
- Önemli işlemlerde "Emin misiniz?" sorusu
- Telefon ekranına uyumlu

---

## 🗄️ MSSQL'e geçiş

Geliştirmede kurulum gerektirmeyen **SQLite** kullanılır. Kod EF Core ile yazıldığı için MSSQL'e geçmek tek ayardır:

1. SQL Server'ı çalıştırın (Mac'te Docker ile):
   ```bash
   docker compose up -d
   ```
2. `src/Yakininda.Web/appsettings.json` içinde:
   ```json
   "DatabaseProvider": "SqlServer"
   ```
   (Windows'ta kendi SQL Server'ınızı kullanıyorsanız `ConnectionStrings:SqlServer` değerini düzenleyin.)
3. Uygulamayı çalıştırın; veritabanı ve tablolar otomatik oluşur.

> Şu an tablolar `EnsureCreated()` ile oluşturuluyor (basitlik için). Tablo yapısını değiştirdiğinizde
> veritabanını silip yeniden oluşturmanız gerekir. Proje olgunlaşınca EF Core **Migrations**'a geçilebilir.

---

## 🔧 Geliştirmeye açık noktalar (sonraki adımlar)

- [ ] **Ücretli yardım teklifi** – `HelpOffer` tablosuna `Price` alanı eklenebilir
- [ ] **Alışverişi birleştirme** – aynı mahalleden aynı markete gidecek kişileri eşleştirme
- [ ] **SMS ile telefon doğrulama** – şu an "Onaylı" rozetini yönetici veriyor
- [ ] Profil düzenleme ve şifre değiştirme
- [ ] Yeni teklif / mesaj için bildirim (e-posta, SMS veya tarayıcı bildirimi)
- [ ] Mesajların sayfa yenilemeden gelmesi (SignalR)
- [ ] Tüm Türkiye il/ilçe/mahalle verisinin eklenmesi (`DatabaseInitializer.cs`)
- [ ] Birim testleri (Business katmanı servisleri için)

## 👥 Ekip

| Kişi | Görev |
|---|---|
| Sare Akbaş | Backend – Veri Tabanı Tasarımı (`Entities`, `AppDbContext`) |
| İlayda Nur Yılmaz | Backend – Veri Erişim Katmanı ve Entegrasyon (`DataAccess`, `Business`) |
| Esra Atladı | Backend – Frontend (`Web`: Views, CSS, JS) |

Danışman: Prof. Dr. Nurettin Doğan
