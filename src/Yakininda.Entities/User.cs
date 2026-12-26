namespace Yakininda.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";

    /// <summary>Giriş için kullanılır. Her zaman 11 haneli "05xxxxxxxxx" biçiminde saklanır.</summary>
    public string Phone { get; set; } = "";
    public string? Email { get; set; }

    /// <summary>Şifrenin kendisi değil, hash'i saklanır.</summary>
    public string PasswordHash { get; set; } = "";

    public int NeighborhoodId { get; set; }
    public Neighborhood? Neighborhood { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    /// <summary>Yönetici tarafından kimliği doğrulanan kullanıcılar "Onaylı" rozeti alır.</summary>
    public bool IsVerified { get; set; }

    /// <summary>Engellenen kullanıcı giriş yapamaz.</summary>
    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
