# DPM235453_NguyenThanhNghi_Tuan03_BehavioralDesignPattern

Solution gồm 20 project (C# .NET 8): mỗi mẫu Behavioral có 1 project minh hoạ (`_DP`) và 1 project áp dụng vào đồ án **Cửa hàng nông dược** (`_Real_..._DP`).

| Mẫu | Project DP | Project Real (đồ án Cửa hàng nông dược) |
|---|---|---|
| Chain of Responsibility | Phê duyệt đơn nghỉ phép | Kiểm tra đơn bán: tồn kho → hạn dùng → thuốc hạn chế → công nợ |
| Command | Điều khiển từ xa + hoàn tác | Nhập/xuất kho, đổi giá có hoàn tác và nhật ký |
| Iterator | Playlist tuần tự / ngẫu nhiên | Duyệt danh mục: theo nhóm, sắp hết hạn, tồn thấp |
| Mediator | Phòng chat | Màn hình bán hàng điều phối Kho – Khách hàng – Hoá đơn |
| Memento | Lưu / tải game | Lưu nháp và khôi phục hoá đơn đang soạn |
| Observer | Trạm thời tiết | Cảnh báo tồn kho thấp / sắp hết hạn |
| State | Máy bán nước | Đơn hàng có bán chịu, trả nợ cuối vụ |
| Strategy | Thanh toán | Chính sách giá: lẻ, khách quen, đại lý, khuyến mãi mùa vụ |
| Template Method | Pha đồ uống | Báo cáo doanh thu / tồn thấp / sắp hết hạn |
| Visitor | Hình học | Tính thuế và in hướng dẫn an toàn theo loại sản phẩm |

Mở file `.sln` bằng Visual Studio, chuột phải project → *Set as Startup Project* → F5.
