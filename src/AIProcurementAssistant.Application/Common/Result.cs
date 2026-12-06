namespace AIProcurementAssistant.Application.Common;

/// <summary>
/// Outcome of an operation without a return value.
/// Değer döndürmeyen bir işlemin sonucu.
/// </summary>
public class Result
{
    /// <summary>
    /// Use Success() or Failure() instead.
    /// Bunun yerine Success() veya Failure() kullanılır.
    /// </summary>
    protected Result(bool isSuccess, string? error)
    {
        // Prevent invalid states. / Geçersiz durumları engelle.
        if (isSuccess && error is not null)
            throw new InvalidOperationException("A successful result cannot have an error.");
        if (!isSuccess && string.IsNullOrWhiteSpace(error))
            throw new InvalidOperationException("A failed result must have an error.");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// True if the operation succeeded.
    /// İşlem başarılıysa true.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// True if the operation failed.
    /// İşlem başarısızsa true.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Error message. Null on success.
    /// Hata mesajı. Başarılıysa null.
    /// </summary>
    public string? Error { get; }

    /// <summary>
    /// Creates a successful result.
    /// Başarılı sonuç oluşturur.
    /// </summary>
    public static Result Success() => new(true, null);

    /// <summary>
    /// Creates a failed result with an error message.
    /// Hata mesajıyla başarısız sonuç oluşturur.
    /// </summary>
    public static Result Failure(string error) => new(false, error);
}

/// <summary>
/// Outcome of an operation that returns a value.
/// Değer döndüren bir işlemin sonucu.
/// </summary>
public class Result<T> : Result
{
    private readonly T? _value;

    /// <summary>
    /// Successful result with a value.
    /// Değerli başarılı sonuç.
    /// </summary>
    private Result(T value) : base(true, null)
    {
        _value = value;
    }

    /// <summary>
    /// Failed result.
    /// Başarısız sonuç.
    /// </summary>
    private Result(string error) : base(false, error) { }

    /// <summary>
    /// The value. Throws if the result failed.
    /// Değer. Sonuç başarısızsa hata fırlatır.
    /// </summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");

    /// <summary>
    /// Creates a successful result with a value.
    /// Değerli başarılı sonuç oluşturur.
    /// </summary>
    public static Result<T> Success(T value) => new(value);

    /// <summary>
    /// Creates a failed result. Hides Result.Failure.
    /// Başarısız sonuç oluşturur. Result.Failure'ı gizler.
    /// </summary>
    public static new Result<T> Failure(string error) => new(error);
}