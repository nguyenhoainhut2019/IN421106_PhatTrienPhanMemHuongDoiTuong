
using System;

namespace EduHub.Ch01.Domain;

/// <summary>Các trạng thái hợp lệ của phiếu đăng ký.</summary>
public static class RegistrationStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
}

/// <summary>Phiếu đăng ký của thành viên cho sự kiện.</summary>
public class Registration
{
    public Guid Id { get; private set; }

    public Guid MemberId { get; private set; }

    public Guid EventId { get; private set; }

    public DateTime RegisteredAt { get; private set; }

    public string Status { get; private set; }

    // Constructor khởi tạo phiếu đăng ký.
    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
    }

    // Tạo phiếu đăng ký mới.
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException(
                "MemberId không được để trống.",
                nameof(memberId));
        }

        if (eventId == Guid.Empty)
        {
            throw new ArgumentException(
                "EventId không được để trống.",
                nameof(eventId));
        }

        return new Registration(memberId, eventId);
    }

    // Xác nhận phiếu đăng ký.
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
        {
            throw new InvalidOperationException(
                "Chỉ phiếu Pending mới được xác nhận.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    // Hủy phiếu đăng ký.
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Phiếu đăng ký đã được hủy.");
        }

        Status = RegistrationStatus.Cancelled;
    }
}
