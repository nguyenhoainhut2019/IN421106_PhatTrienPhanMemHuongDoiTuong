
namespace EduHub.Ch01.Domain;

/// <summary>Các hình thức điểm danh hợp lệ.</summary>
public static class CheckInMethod
{
    // Điểm danh thủ công.
    public const string Manual = "Manual";

    // Điểm danh bằng mã QR.
    public const string QrCode = "QrCode";
}

/// <summary>Ghi nhận sự hiện diện thực tế.</summary>
public class CheckIn
{
    // Định danh duy nhất.
    public Guid Id { get; private set; }

    // Mã phiếu đăng ký.
    public Guid RegistrationId { get; private set; }

    // Thời điểm điểm danh.
    public DateTime CheckedInAt { get; private set; }

    // Hình thức điểm danh.
    public string Method { get; private set; }

    // Constructor private.
    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    // Tạo thông tin check-in.
    public static CheckIn Create(
        Registration registration,
        string method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);

        // Chỉ phiếu đã xác nhận mới được check-in.
        if (registration.Status != RegistrationStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "Chỉ phiếu đã Confirmed mới được check-in.");
        }

        // Kiểm tra hình thức điểm danh.
        if (method is not (CheckInMethod.Manual or CheckInMethod.QrCode))
        {
            throw new ArgumentException(
                $"Hình thức không hợp lệ: {method}.",
                nameof(method));
        }

        return new CheckIn(registration.Id, method);
    }

    // Hiển thị thông tin check-in.
    public string Summary()
    {
        return $"Check-in {CheckedInAt:HH:mm:ss} qua {Method} " +
               $"(phiếu {RegistrationId.ToString()[..8]})";
    }
}
