-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Máy chủ: 127.0.0.1
-- Thời gian đã tạo: Th6 28, 2026 lúc 08:32 AM
-- Phiên bản máy phục vụ: 10.4.32-MariaDB
-- Phiên bản PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Cơ sở dữ liệu: `qlquantrasua`
--

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `chitiethoadon`
--

CREATE TABLE `chitiethoadon` (
  `machitiet` int(11) NOT NULL,
  `mahoadon` int(11) NOT NULL,
  `mamon` int(11) NOT NULL,
  `soluong` int(11) NOT NULL CHECK (`soluong` > 0),
  `dongia` decimal(10,2) NOT NULL,
  `thanhtien` decimal(12,2) GENERATED ALWAYS AS (`soluong` * `dongia`) STORED
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `chitiethoadon`
--

INSERT INTO `chitiethoadon` (`machitiet`, `mahoadon`, `mamon`, `soluong`, `dongia`) VALUES
(1, 1, 1, 1, 45000.00),
(2, 1, 5, 2, 5000.00),
(3, 1, 6, 1, 10000.00),
(4, 2, 3, 2, 35000.00),
(5, 3, 2, 1, 50000.00),
(6, 3, 5, 1, 5000.00),
(7, 4, 1, 2, 45000.00),
(8, 4, 7, 1, 25000.00),
(9, 6, 8, 2, 40000.00),
(10, 6, 5, 2, 5000.00),
(11, 7, 3, 1, 35000.00);

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `danhmuc`
--

CREATE TABLE `danhmuc` (
  `madanhmuc` int(11) NOT NULL,
  `tendanhmuc` varchar(100) NOT NULL,
  `mota` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `danhmuc`
--

INSERT INTO `danhmuc` (`madanhmuc`, `tendanhmuc`, `mota`) VALUES
(1, 'Trà sữa', 'Các loại trà sữa truyền thống và hiện đại'),
(2, 'Cà phê', 'Cà phê pha máy, cà phê sữa đá'),
(3, 'Topping', 'Trân châu, thạch, kem cheese'),
(4, 'Bánh ngọt', 'Bánh mousse, bánh tart'),
(5, 'Nước ép', 'Nước ép trái cây tươi');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `hoadon`
--

CREATE TABLE `hoadon` (
  `mahoadon` int(11) NOT NULL,
  `ngaylap` datetime NOT NULL DEFAULT current_timestamp(),
  `makhachhang` int(11) DEFAULT NULL,
  `manhanvien` int(11) NOT NULL,
  `tongtien` decimal(12,2) DEFAULT 0.00,
  `trangthai` enum('dathanhtoan','dahuy') DEFAULT 'dathanhtoan'
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `hoadon`
--

INSERT INTO `hoadon` (`mahoadon`, `ngaylap`, `makhachhang`, `manhanvien`, `tongtien`, `trangthai`) VALUES
(1, '2025-03-10 09:15:00', 1, 1, 95000.00, 'dathanhtoan'),
(2, '2025-03-10 10:20:00', 2, 2, 70000.00, 'dathanhtoan'),
(3, '2025-03-10 11:05:00', NULL, 1, 55000.00, 'dathanhtoan'),
(4, '2025-03-11 08:45:00', 3, 3, 120000.00, 'dathanhtoan'),
(5, '2025-03-11 13:30:00', 4, 2, 35000.00, 'dahuy'),
(6, '2025-03-11 15:10:00', 5, 1, 90000.00, 'dathanhtoan'),
(7, '2026-06-27 18:24:03', NULL, 1, 35000.00, 'dathanhtoan');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `khachhang`
--

CREATE TABLE `khachhang` (
  `makhachhang` int(11) NOT NULL,
  `tenkhachhang` varchar(100) NOT NULL,
  `diachi` varchar(200) DEFAULT NULL,
  `sodienthoai` varchar(15) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `diemtichluy` int(11) DEFAULT 0 CHECK (`diemtichluy` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `khachhang`
--

INSERT INTO `khachhang` (`makhachhang`, `tenkhachhang`, `diachi`, `sodienthoai`, `email`, `diemtichluy`) VALUES
(1, 'Nguyễn Văn An', '12 Lê Lợi, Q.1, TP.HCM', '0909123456', 'an@gmail.com', 100),
(2, 'Trần Thị Bích', '45 Nguyễn Huệ, Q.1, TP.HCM', '0918234567', 'bich@gmail.com', 50),
(3, 'Lê Hoàng Cường', '78 Hai Bà Trưng, Q.3, TP.HCM', '0987654321', 'cuong@gmail.com', 200),
(4, 'Phạm Ngọc Dung', '33 Điện Biên Phủ, Q.Bình Thạnh', '0977554433', 'dung@gmail.com', 0),
(5, 'Hoàng Minh Đức', '56 Pasteur, Q.1, TP.HCM', '0966332211', NULL, 30);

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `mon`
--

CREATE TABLE `mon` (
  `mamon` int(11) NOT NULL,
  `tenmon` varchar(150) NOT NULL,
  `hinhanh` varchar(255) DEFAULT 'no-image.png',
  `dongia` decimal(10,2) NOT NULL CHECK (`dongia` > 0),
  `madanhmuc` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `mon`
--

INSERT INTO `mon` (`mamon`, `tenmon`, `hinhanh`, `dongia`, `madanhmuc`) VALUES
(1, 'Trà sữa trân châu đường đen', 'trasuaduongden.png', 45000.00, 1),
(2, 'Trà sữa matcha', 'tra_sua_matcha.png', 50000.00, 1),
(3, 'Cà phê sữa đá', 'caphesuada.png', 35000.00, 2),
(4, 'Cà phê đen đá', 'caphedenda.jpg', 30000.00, 2),
(5, 'Trân châu đen', 'Tran-Chau-Den.png', 5000.00, 3),
(6, 'Kem cheese', 'KEM CHEESE.png', 10000.00, 3),
(7, 'Bánh mousse socola', 'moussesocola.jpg', 25000.00, 4),
(8, 'Nước cam ép', 'Nuoc-ep-Cam-Tuoi.png', 40000.00, 5);

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `nhanvien`
--

CREATE TABLE `nhanvien` (
  `manhanvien` int(11) NOT NULL,
  `tennhanvien` varchar(100) NOT NULL,
  `ngaysinh` date DEFAULT NULL,
  `gioitinh` enum('Nam','Nữ','Khác') DEFAULT 'Nam',
  `sodienthoai` varchar(15) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `diachi` varchar(200) DEFAULT NULL,
  `ngayvaolam` date DEFAULT curdate(),
  `luongcoban` decimal(10,2) DEFAULT NULL CHECK (`luongcoban` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `nhanvien`
--

INSERT INTO `nhanvien` (`manhanvien`, `tennhanvien`, `ngaysinh`, `gioitinh`, `sodienthoai`, `email`, `diachi`, `ngayvaolam`, `luongcoban`) VALUES
(1, 'Lê Văn Phúc', '1995-06-15', 'Nam', '0901001001', 'phuc.le@quan.com', '123 Cách Mạng Tháng Tám, Q.3', '2023-01-10', 7000000.00),
(2, 'Nguyễn Thị Mai', '1998-11-20', 'Nữ', '0902002002', 'mai.nguyen@quan.com', '456 Võ Văn Tần, Q.3', '2023-02-15', 6500000.00),
(3, 'Trần Thanh Tùng', '2000-04-05', 'Nam', '0903003003', 'tung.tran@quan.com', '789 Lý Thường Kiệt, Q.10', '2023-05-01', 6000000.00),
(4, 'Phạm Hồng Nhung', '1997-09-12', 'Nữ', '0904004004', 'nhung.pham@quan.com', '234 Nguyễn Trãi, Q.1', '2023-06-20', 6800000.00),
(5, 'Đỗ Minh Quân', '1996-12-30', 'Nam', '0905005005', NULL, '567 Trường Chinh, Q.Tân Bình', '2024-01-02', 6200000.00);

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `taikhoan`
--

CREATE TABLE `taikhoan` (
  `mataikhoan` int(11) NOT NULL,
  `tendangnhap` varchar(50) NOT NULL,
  `matkhau` varchar(255) NOT NULL,
  `manhanvien` int(11) NOT NULL,
  `vaitro` enum('admin','staff') DEFAULT 'staff',
  `trangthai` tinyint(1) DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `taikhoan`
--

INSERT INTO `taikhoan` (`mataikhoan`, `tendangnhap`, `matkhau`, `manhanvien`, `vaitro`, `trangthai`) VALUES
(1, 'admin', '$2a$12$IuBviQE3LT7sQyNOPrjWSuzihN8APFyvm0P.jRHLormQONhfCQRDG', 1, 'admin', 1),
(2, 'staff1', '$2a$12$PIg1IOrph/YC4RS3B8BxYemjAmXnrs7EYxdI2nTwwLfAqqzof03qm', 2, 'staff', 1);

--
-- Chỉ mục cho các bảng đã đổ
--

--
-- Chỉ mục cho bảng `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD PRIMARY KEY (`machitiet`),
  ADD KEY `mahoadon` (`mahoadon`),
  ADD KEY `mamon` (`mamon`);

--
-- Chỉ mục cho bảng `danhmuc`
--
ALTER TABLE `danhmuc`
  ADD PRIMARY KEY (`madanhmuc`);

--
-- Chỉ mục cho bảng `hoadon`
--
ALTER TABLE `hoadon`
  ADD PRIMARY KEY (`mahoadon`),
  ADD KEY `makhachhang` (`makhachhang`),
  ADD KEY `manhanvien` (`manhanvien`);

--
-- Chỉ mục cho bảng `khachhang`
--
ALTER TABLE `khachhang`
  ADD PRIMARY KEY (`makhachhang`),
  ADD UNIQUE KEY `sodienthoai` (`sodienthoai`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Chỉ mục cho bảng `mon`
--
ALTER TABLE `mon`
  ADD PRIMARY KEY (`mamon`),
  ADD KEY `madanhmuc` (`madanhmuc`);

--
-- Chỉ mục cho bảng `nhanvien`
--
ALTER TABLE `nhanvien`
  ADD PRIMARY KEY (`manhanvien`),
  ADD UNIQUE KEY `sodienthoai` (`sodienthoai`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Chỉ mục cho bảng `taikhoan`
--
ALTER TABLE `taikhoan`
  ADD PRIMARY KEY (`mataikhoan`),
  ADD UNIQUE KEY `tendangnhap` (`tendangnhap`),
  ADD UNIQUE KEY `manhanvien` (`manhanvien`);

--
-- AUTO_INCREMENT cho các bảng đã đổ
--

--
-- AUTO_INCREMENT cho bảng `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  MODIFY `machitiet` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT cho bảng `danhmuc`
--
ALTER TABLE `danhmuc`
  MODIFY `madanhmuc` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT cho bảng `hoadon`
--
ALTER TABLE `hoadon`
  MODIFY `mahoadon` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT cho bảng `khachhang`
--
ALTER TABLE `khachhang`
  MODIFY `makhachhang` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT cho bảng `mon`
--
ALTER TABLE `mon`
  MODIFY `mamon` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT cho bảng `nhanvien`
--
ALTER TABLE `nhanvien`
  MODIFY `manhanvien` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT cho bảng `taikhoan`
--
ALTER TABLE `taikhoan`
  MODIFY `mataikhoan` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- Các ràng buộc cho các bảng đã đổ
--

--
-- Các ràng buộc cho bảng `chitiethoadon`
--
ALTER TABLE `chitiethoadon`
  ADD CONSTRAINT `chitiethoadon_ibfk_1` FOREIGN KEY (`mahoadon`) REFERENCES `hoadon` (`mahoadon`) ON UPDATE CASCADE,
  ADD CONSTRAINT `chitiethoadon_ibfk_2` FOREIGN KEY (`mamon`) REFERENCES `mon` (`mamon`) ON UPDATE CASCADE;

--
-- Các ràng buộc cho bảng `hoadon`
--
ALTER TABLE `hoadon`
  ADD CONSTRAINT `hoadon_ibfk_1` FOREIGN KEY (`makhachhang`) REFERENCES `khachhang` (`makhachhang`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `hoadon_ibfk_2` FOREIGN KEY (`manhanvien`) REFERENCES `nhanvien` (`manhanvien`) ON UPDATE CASCADE;

--
-- Các ràng buộc cho bảng `mon`
--
ALTER TABLE `mon`
  ADD CONSTRAINT `mon_ibfk_1` FOREIGN KEY (`madanhmuc`) REFERENCES `danhmuc` (`madanhmuc`) ON UPDATE CASCADE;

--
-- Các ràng buộc cho bảng `taikhoan`
--
ALTER TABLE `taikhoan`
  ADD CONSTRAINT `taikhoan_ibfk_1` FOREIGN KEY (`manhanvien`) REFERENCES `nhanvien` (`manhanvien`) ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
