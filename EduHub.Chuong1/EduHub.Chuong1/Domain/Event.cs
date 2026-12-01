
namespace EduHub.Ch01.Domain;

/// <summary>Sự kiện do câu lạc bộ tổ chức.</summary>
public class Event
{
    // Định danh duy nhất.
    public Guid Id { get; private set; }

    // Câu lạc bộ tổ chức (khóa ngoại).
    public Guid ClubId { get; private set; }

    // Tiêu đề sự kiện.
    public string Title { get; private set; }

    // Ngày giờ diễn ra.
    public DateTime Date { get; private set; }

    // Sức chứa tối đa.
    public int Capacity { get; private set; }

    // Sự kiện trực tuyến hay tại chỗ.
    public bool IsOnline { get; private set; }

    // Constructor private.
    private Event(
        Guid clubId,
        string title,
        DateTime date,
        int capacity,
        bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    // Tạo sự kiện mới.
    public static Event Create(
        Guid clubId,
        string title,
        DateTime date,
        int capacity,
        bool isOnline = false)
    {
        if (clubId == Guid.Empty)
        {
            throw new ArgumentException(
                "Sự kiện phải thuộc một CLB.",
                nameof(clubId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Tiêu đề không được để trống.",
                nameof(title));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(capacity),
                "Sức chứa phải lớn hơn 0.");
        }

        return new Event(
            clubId,
            title.Trim(),
            date,
            capacity,
            isOnline);
    }

    // Kiểm tra sự kiện còn chỗ hay không.
    public bool HasCapacity(int registeredCount)
    {
        return registeredCount < Capacity;
    }
}
