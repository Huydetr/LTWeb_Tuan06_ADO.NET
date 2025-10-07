use master
CREATE DATABASE QLSach;
GO

USE QLSach;
GO

-- 1. Bảng Nhà Sản Xuất (tblNhaSanXuat)
CREATE TABLE tblNhaSanXuat (
    MaNSX INT PRIMARY KEY,
    TenNSX NVARCHAR(100) NOT NULL
);

-- 2. Bảng Loại (tblLoai) - Dùng cho Menu trái
CREATE TABLE tblLoai (
    MaLoai INT PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- 3. Bảng Khách Hàng (tblKhachHang) - Dùng cho chức năng Đăng nhập
CREATE TABLE tblKhachHang (
    MaKH INT PRIMARY KEY IDENTITY(1,1), -- Tự động tăng
    TenKH NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) UNIQUE NOT NULL, -- Dùng làm Tên đăng nhập
    MatKhau NVARCHAR(50) NOT NULL, -- Lưu ý: Trong thực tế phải là Hash
    Email NVARCHAR(100)
    -- Bạn có thể thêm các cột khác như DiaChi, NgaySinh...
);

-- 4. Bảng Sản phẩm (tblSanPham)
CREATE TABLE tblSanPham (
    MaSP INT PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    MaLoai INT NOT NULL,
    MaNSX INT,
    Gia INT NOT NULL,
    Hinh NVARCHAR(255), -- Đường dẫn hình ảnh
    MoTa NVARCHAR(MAX),
    
    -- Khóa ngoại liên kết
    CONSTRAINT FK_SP_Loai FOREIGN KEY (MaLoai) REFERENCES tblLoai(MaLoai),
    CONSTRAINT FK_SP_NSX FOREIGN KEY (MaNSX) REFERENCES tblNhaSanXuat(MaNSX)
);

-- (Các bảng tblHoaDon, tblChiTiet là yêu cầu nâng cao hơn, chưa cần cho Bài 1 hiển thị)
-- CREATE TABLE tblHoaDon ...
-- CREATE TABLE tblChiTiet ...

-- Bước 4: Chèn Dữ liệu Mẫu (Để có dữ liệu hiển thị ngay)

-- Dữ liệu mẫu tblLoai (Theo ảnh bài tập)
INSERT INTO tblLoai (MaLoai, TenLoai) VALUES
(1, N'Sách giáo khoa'),
(2, N'Sách từ điển'),
(3, N'Sách đại học'),
(4, N'Truyện tranh');

-- Dữ liệu mẫu tblSanPham (Theo ảnh bài tập)
INSERT INTO tblSanPham (MaSP, TenSP, MaLoai, Gia, Hinh, MoTa) VALUES
(1, N'Tiếng Anh 1000 từ', 2, 100000, N'Anh.jpg', N'Giúp bạn học 1000 từ cơ bản.'),
(2, N'Tiếng Anh-Việt', 2, 120900, N'AnhViet.jpg', N'Từ điển song ngữ Anh - Việt.'),
(3, N'Hóa-Việt', 2, 81000, N'HoaViet.jpg', N'Từ điển chuyên ngành Hóa học.'),
(4, N'Tiếng Anh 500 từ', 2, 47000, N'AnhViet500.jpg', N'500 từ cơ bản cho người mới bắt đầu.'),
(5, N'Việt-Anh', 2, 34000, N'VietAnh.jpg', N'Từ điển Việt-Anh.');

-- Dữ liệu mẫu tblKhachHang (Dùng để test Login)
INSERT INTO tblKhachHang (TenKH, SoDienThoai, MatKhau) VALUES
(N'Khách Test', '0901234567', '123456'); -- Test bằng SĐT '0901234567', Mật khẩu '123456'
