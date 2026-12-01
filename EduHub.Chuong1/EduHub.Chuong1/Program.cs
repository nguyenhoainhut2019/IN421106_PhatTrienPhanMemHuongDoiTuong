
using EduHub.Ch01.Domain;

// Hằng số dùng chung
const string Separator = "========================================";
const int EventCapacity = 50;

// Hàm hiển thị từng bước
static void Step(int number, string title)
{
    Console.WriteLine(
        $"\n{Separator}\nBước {number}: {title}\n{Separator}");
}

Console.WriteLine("=== EduHub — Club & Event Management ===");

// BƯỚC 1: Tạo câu lạc bộ
Step(1, "Tạo câu lạc bộ");

var club = Club.Create(
    "Tech Club",
    "Câu lạc bộ công nghệ: workshop, hackathon, chia sẻ kiến thức.");

Console.WriteLine($"CLB: {club.Name}");
Console.WriteLine($"Mô tả: {club.Description}");

// BƯỚC 2: Tạo 3 thành viên
Step(2, "Thêm thành viên");

var members = new[]
{
    Member.Create("Nguyễn Văn An", "an.nv@student.edu.vn", "DH24001"),
    Member.Create("Trần Thị Bình", "binh.tt@student.edu.vn", "DH24002"),
    Member.Create("Lê Hoàng Cường", "cuong.lh@student.edu.vn", "DH24003")
};

foreach (var member in members)
{
    club.AddMember(member);
    Console.WriteLine($"+ {member} <{member.Email}>");
}

Console.WriteLine($"Tổng thành viên: {club.MemberCount()}");

// BƯỚC 3: Tạo sự kiện
Step(3, "Tạo sự kiện");

var workshop = Event.Create(
    club.Id,
    "Workshop AI",
    DateTime.Today.AddDays(7).AddHours(14),
    EventCapacity);

Console.WriteLine($"Tên sự kiện: {workshop.Title}");
Console.WriteLine($"Ngày tổ chức: {workshop.Date:dd/MM/yyyy HH:mm}");
Console.WriteLine($"Sức chứa: {workshop.Capacity}");

// BƯỚC 4: Cho 2 thành viên đăng ký
Step(4, "Đăng ký tham dự");

var registrations = new List<Registration>();

foreach (var member in members.Take(2))
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($"Hết chỗ, không nhận {member}");
        continue;
    }

    var registration = Registration.Create(
        member.Id,
        workshop.Id);

    registrations.Add(registration);

    Console.WriteLine($"{member} đăng ký → {registration.Status}");
}

// BƯỚC 5: Xác nhận đăng ký
Step(5, "Xác nhận đăng ký");

foreach (var registration in registrations)
{
    registration.Confirm();

    Console.WriteLine(
        $"Phiếu {registration.Id.ToString()[..8]} → {registration.Status}");
}

// BƯỚC 6: Check-in một thành viên
Step(6, "Check-in");

var checkIns = new List<CheckIn>
{
    CheckIn.Create(
        registrations[0],
        CheckInMethod.QrCode)
};

Console.WriteLine(checkIns[0].Summary());

// BƯỚC 7: Báo cáo tham dự
Step(7, "Báo cáo tham dự");

Console.WriteLine(
    $"Số đăng ký: {registrations.Count}/{workshop.Capacity}");

Console.WriteLine($"Số check-in: {checkIns.Count}");

var memberById = members.ToDictionary(m => m.Id);

foreach (var registration in registrations)
{
    var attended = checkIns.Any(
        c => c.RegistrationId == registration.Id);

    Console.WriteLine(
        $"- {memberById[registration.MemberId].Name}: " +
        $"{(attended ? "Đã check-in" : "Chưa check-in")}");
}

// BƯỚC 8: Kiểm tra quy tắc nghiệp vụ
Step(8, "Kiểm tra quy tắc nghiệp vụ");

registrations[1].Cancel();

try
{
    registrations[1].Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Đúng như mong đợi: {ex.Message}");
}

Console.WriteLine("\nDemo complete!");
