# Buổi 03 – Stack và Queue

Họ tên: Lê Chí Trường · MSV: 12425053

## Bài đã làm
Đầy đủ 6 bài:
- Bài 1: Kiểm tra cặp ngoặc hợp lệ (Stack)
- Bài 2: Lịch sử trình duyệt web (Back/Forward với Stack)
- Bài 3: Mô phỏng Call Stack lời gọi hàm (Stack)
- Bài 4: Hệ thống hàng đợi in ấn (Queue)
- Bài 5: Quản lý hàng đợi gói tin dữ liệu (Queue)
- Bài 6: Hàng đợi phục vụ khách hàng (Queue)

## Cách chạy
`
dotnet run --project Buoi03_Stack_Queue
`

## Kết quả chạy
``
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 1: KIỂM TRA CẶP NGOẶC HỢP LỆ ---
Nhập biểu thức (Enter dùng mẫu '[(a + b) * {c - d}]'): Biểu thức kiểm tra: "[(a + b) * {c - d}]"
-> Kết quả: Biểu thức có cặp ngoặc hợp lệ.

================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 2: LỊCH SỬ TRÌNH DUYỆT (STACK) ---

Trang hiện tại: [Trang chủ]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: Nhập địa chỉ trang mới: -> Đã chuyển sang: github.com

Trang hiện tại: [github.com]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: Nhập địa chỉ trang mới: -> Đã chuyển sang: utehy.edu.vn

Trang hiện tại: [utehy.edu.vn]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: -> Back: github.com

Trang hiện tại: [github.com]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: -> Forward: utehy.edu.vn

Trang hiện tại: [utehy.edu.vn]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: Back: github.com -> Trang chủ
Forward: (trống)

Trang hiện tại: [utehy.edu.vn]
1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính
Chọn: 
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 3: STACK LỜI GỌI HÀM (CALL STACK) ---

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: Tên hàm: Tham số: Địa chỉ quay về: -> Đã gọi hàm Main.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: Tên hàm: Tham số: Địa chỉ quay về: -> Đã gọi hàm CalculateSum.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: Call Stack (trên cùng trước):
 - CalculateSum(int a, int b) -> 0x0045
 - Main(args) -> 0x0001

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: -> Kết thúc CalculateSum; quay về 0x0045.

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: Call Stack (trên cùng trước):
 - Main(args) -> 0x0001

1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính
Chọn: 
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 4: HỆ THỐNG IN ẤN (QUEUE) ---

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Tên tài liệu: -> Đã thêm 'BaoCao_CTDLGT.pdf' vào hàng đợi.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Tên tài liệu: -> Đã thêm 'DeThi_KiemTra.docx' vào hàng đợi.

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Thứ tự in: BaoCao_CTDLGT.pdf -> DeThi_KiemTra.docx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Đang in: BaoCao_CTDLGT.pdf

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Thứ tự in: DeThi_KiemTra.docx

1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: 
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 5: TRUYỀN DỮ LIỆU - PACKET QUEUE ---

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Nội dung gói tin: -> Đã thêm gói #1 vào hàng đợi.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Nội dung gói tin: -> Đã thêm gói #2 vào hàng đợi.

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Các gói đang chờ: #1 -> #2

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Đã xử lý gói #1: HTTP GET /index.html

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Các gói đang chờ: #2

1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: 
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy: 
--- BÀI 6: HÀNG ĐỢI PHỤC VỤ KHÁCH HÀNG ---

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Tên khách hàng: Loại dịch vụ: -> Đã lấy số #1 cho khách Nguyen Van A.

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Tên khách hàng: Loại dịch vụ: -> Đã lấy số #2 cho khách Tran Thi B.

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Danh sách khách chờ:
 - Số 1: Nguyen Van A - Rut tien
 - Số 2: Tran Thi B - Mo tai khoan

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: -> Đang phục vụ số #1: Nguyen Van A (Rut tien).

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: Danh sách khách chờ:
 - Số 2: Tran Thi B - Mo tai khoan

1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính
Chọn: 
================ BUỔI 03: STACK VÀ QUEUE ================
   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)
   2. Bài 2 : Lịch sử trình duyệt web (Stack)
   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)
   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)
   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)
   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)
   0. Thoát
Chọn số thứ tự bài muốn chạy:
``