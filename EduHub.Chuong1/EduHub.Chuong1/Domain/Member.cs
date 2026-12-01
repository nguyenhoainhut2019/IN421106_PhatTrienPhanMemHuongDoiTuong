
using System;

namespace EduHub.Ch01.Domain;

/// <summary>Trạng thái hoạt động của thành viên.</summary>
public enum MemberStatus
{
    Active,
    Inactive
}

/// <summary>Thành viên sinh viên của câu lạc bộ.</summary>
public class Member
{
    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Email { get; private set; }

    public string StudentCode { get; private set; }

    public DateTime JoinedAt { get; private set; }

    public MemberStatus Status { get; private set; }

    // Constructor private.
    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = DateTime.UtcNow;
        Status = MemberStatus.Active;
    }

    // Tạo thành viên mới.
    public static Member Create(
        string name,
        string email,
        string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên không được để trống.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email không hợp lệ.");

        if (string.IsNullOrWhiteSpace(studentCode))
            throw new ArgumentException("Mã sinh viên không được để trống.");

        return new Member(
            name.Trim(),
            email.Trim().ToLowerInvariant(),
            studentCode.Trim());
    }

    // Kiểm tra thành viên có đang hoạt động không.
    public bool IsActive()
    {
        return Status == MemberStatus.Active;
    }

    // Ngừng hoạt động thành viên.
    public void Deactivate()
    {
        Status = MemberStatus.Inactive;
    }

    public override string ToString()
    {
        return $"{Name} ({StudentCode})";
    }
}
