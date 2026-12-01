
namespace EduHub.Ch01.Domain;

/// <summary>Câu lạc bộ sinh viên.</summary>
public class Club
{
    private readonly List<Member> _members = [];

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public DateTime CreatedAt { get; private set; }

    // Danh sách thành viên chỉ cho phép đọc từ bên ngoài.
    public IReadOnlyList<Member> Members => _members;

    // Constructor private.
    private Club(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    // Tạo câu lạc bộ mới.
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Tên CLB không được để trống.",
                nameof(name));
        }

        return new Club(
            name.Trim(),
            description?.Trim() ?? string.Empty);
    }

    // Thêm thành viên vào câu lạc bộ.
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        // Không cho phép thêm thành viên trùng.
        if (_members.Any(m => m.Id == member.Id))
        {
            throw new InvalidOperationException(
                $"{member} đã là thành viên của {Name}.");
        }

        _members.Add(member);
    }

    // Đếm số lượng thành viên.
    public int MemberCount()
    {
        return _members.Count;
    }
}
