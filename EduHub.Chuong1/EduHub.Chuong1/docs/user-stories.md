# User Stories — EduHub

## Sinh viên

### US-01 · Tham gia một CLB
Là sinh viên, tôi muốn tham gia một CLB, để cùng sinh hoạt với các bạn có cùng sở thích.

- Given tôi chưa là thành viên, When tôi tham gia CLB, Then tên của tôi được thêm vào danh sách thành viên.
- Given tôi đã là thành viên, When tôi tham gia lại, Then hệ thống từ chối thêm trùng.

### US-02 · Đăng ký một sự kiện
Là sinh viên, tôi muốn đăng ký một sự kiện, để giữ chỗ tham dự.

- Given sự kiện còn chỗ, When tôi đăng ký, Then hệ thống tạo phiếu Registration có trạng thái Pending.
- Given sự kiện đã đủ sức chứa, When tôi đăng ký, Then hệ thống thông báo hết chỗ.

### US-03 · Check-in tại sự kiện
Là sinh viên, tôi muốn check-in khi đến sự kiện, để được ghi nhận có mặt.

- Given phiếu đăng ký đã Confirmed, When tôi check-in, Then hệ thống tạo bản ghi CheckIn.
- Given phiếu đăng ký đang Pending hoặc đã Cancelled, When tôi check-in, Then hệ thống từ chối.

## Ban CLB

### US-04 · Tạo sự kiện
Là Ban CLB, tôi muốn tạo sự kiện, để thu hút thành viên tham gia.

- Given sự kiện có tiêu đề và Capacity lớn hơn 0, When tôi tạo sự kiện, Then sự kiện được gắn với đúng CLB.
- Given tiêu đề bị bỏ trống hoặc Capacity nhỏ hơn hoặc bằng 0, When tôi tạo sự kiện, Then hệ thống báo lỗi.

### US-05 · Xem báo cáo tham dự
Là Ban CLB, tôi muốn xem báo cáo tham dự, để đánh giá hiệu quả sự kiện.

- Hệ thống hiển thị số lượng đăng ký trên tổng sức chứa và số người đã check-in.
- Hệ thống liệt kê từng người đã check-in hoặc chưa check-in.

## Admin

### US-06 · Ngừng hoạt động thành viên
Là Admin, tôi muốn ngừng hoạt động một thành viên, để quản lý danh sách CLB chính xác.

- Given thành viên đang Active, When Admin ngừng hoạt động, Then IsActive() trả về false.
- Lịch sử đăng ký của thành viên vẫn được giữ lại.