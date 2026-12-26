namespace Yakininda.Entities;

/// <summary>Kullanıcı rolü. Normal kullanıcılar hem yardım isteyebilir hem yardım edebilir.</summary>
public enum UserRole
{
    User = 0,
    Admin = 1
}

/// <summary>Yardım talebinin türü.</summary>
public enum RequestCategory
{
    Market = 0,      // Market alışverişi
    Pharmacy = 1,    // Eczane / ilaç
    Carrying = 2,    // Eşya taşıma
    Paperwork = 3,   // Fatura / resmi işler
    Companion = 4,   // Refakat / eşlik (hastane, yürüyüş vb.)
    Other = 5,       // Diğer
    Borrow = 6       // Ödünç / paylaşım (şarj aleti, matkap, merdiven vb.)
}

/// <summary>Yardım talebinin durumu. Akış: Open → Assigned → Completed (veya Cancelled).</summary>
public enum RequestStatus
{
    Open = 0,        // Yardım bekliyor
    Assigned = 1,    // Bir gönüllü seçildi
    Completed = 2,   // Yardım tamamlandı
    Cancelled = 3    // Talep sahibi iptal etti
}

/// <summary>Gönüllünün yardım teklifinin durumu.</summary>
public enum OfferStatus
{
    Pending = 0,     // Talep sahibinin cevabını bekliyor
    Accepted = 1,    // Talep sahibi bu kişiyi seçti
    Rejected = 2,    // Başka biri seçildi / talep iptal edildi
    Withdrawn = 3    // Gönüllü vazgeçti
}
