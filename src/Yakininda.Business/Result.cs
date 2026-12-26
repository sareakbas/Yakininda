namespace Yakininda.Business;

/// <summary>
/// Servis metotlarının sonucu. İşlem başarısızsa Error alanında
/// kullanıcıya doğrudan gösterilebilecek Türkçe bir mesaj bulunur.
/// </summary>
public class Result
{
    public bool Success { get; protected init; }
    public string? Error { get; protected init; }

    public static Result Ok() => new() { Success = true };
    public static Result Fail(string error) => new() { Success = false, Error = error };
}

public class Result<T> : Result
{
    public T? Value { get; private init; }

    public static Result<T> Ok(T value) => new() { Success = true, Value = value };
    public static new Result<T> Fail(string error) => new() { Success = false, Error = error };
}

/// <summary>Bir kullanıcının ortalama puanı ve kaç kez puanlandığı.</summary>
public record RatingSummary(double Average, int Count);

/// <summary>Etki ölçümü için genel sayılar (proje formundaki hedefler).</summary>
public record SiteStats(int UserCount, int RequestCount, int CompletedCount);
