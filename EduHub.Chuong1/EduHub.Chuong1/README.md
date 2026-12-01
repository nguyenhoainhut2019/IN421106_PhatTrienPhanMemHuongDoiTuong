# EduHub – Chương 1: Phân tích yêu cầu và Domain Modeling

## 1. Giới thiệu

EduHub là bài tập thực hành chương 1 môn IN4211, tập trung vào phân tích yêu cầu và thiết kế mô hình miền (Domain Modeling) bằng C#.

Mục tiêu là xây dựng các lớp nghiệp vụ cơ bản để quản lý câu lạc bộ, thành viên, sự kiện, đăng ký tham gia và check-in.

## 2. Chức năng đã xây dựng

- Quản lý thông tin thành viên (Member).
- Quản lý câu lạc bộ và danh sách thành viên (Club).
- Tạo và quản lý sự kiện (Event).
- Đăng ký tham gia sự kiện, xác nhận hoặc hủy đăng ký (Registration).
- Check-in người tham gia sự kiện (CheckIn).
- Chạy chương trình minh họa quy trình hoạt động và báo cáo tham dự.

## 3. Cấu trúc project

```text
EduHub/
├── docs/
│   ├── user-stories.md
│   └── class-diagram.md
├── Ch01.Console/
│   ├── Domain/
│   │   ├── Member.cs
│   │   ├── Club.cs
│   │   ├── Event.cs
│   │   ├── Registration.cs
│   │   └── CheckIn.cs
│   └── Program.cs
├── Ch01.Console.sln
└── README.md
```

## 4. Công nghệ sử dụng

- Ngôn ngữ lập trình: C#
- Nền tảng: .NET
- Công cụ phát triển: Visual Studio
- Quản lý mã nguồn: Git và GitHub

## 5. Cách chạy chương trình

Mở Terminal tại thư mục chứa file `Ch01.Console.sln`, sau đó chạy:

```bash
dotnet build Ch01.Console.sln
```

Nếu build thành công, chạy chương trình bằng lệnh:

```bash
dotnet run --project Ch01.Console
```

## 6. Luồng hoạt động minh họa

Chương trình thực hiện các bước:

1. Tạo câu lạc bộ.
2. Tạo và thêm thành viên vào câu lạc bộ.
3. Tạo sự kiện.
4. Đăng ký thành viên tham gia sự kiện.
5. Xác nhận đăng ký.
6. Thực hiện check-in.
7. Hiển thị thông tin và báo cáo tham dự.

## 7. Tác giả

- MSSV: 0024419375
- Môn học: IN4211
- Bài tập: Chương 1 – Phân tích yêu cầu và Domain Modeling
