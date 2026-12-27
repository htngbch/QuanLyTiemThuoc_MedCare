USE master;
GO


CREATE DATABASE QuanLyTiemThuocDB;
GO

USE QuanLyTiemThuocDB;
GO

-- 1. Bang NhomThuoc
CREATE TABLE NhomThuoc (
    MaNhom INT IDENTITY(1,1) PRIMARY KEY,
    TenNhom NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(255) NULL
);

-- 2. Bang Thuoc (Du lieu chinh)
CREATE TABLE Thuoc (
    MaThuoc INT IDENTITY(1,1) PRIMARY KEY,
    MaNhom INT NOT NULL,
    TenThuoc NVARCHAR(150) NOT NULL,
    HoatChat NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    GiaBan DECIMAL(18,0) NOT NULL CHECK (GiaBan > 0),
    LaThuocKeDon BIT NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Thuoc_NhomThuoc FOREIGN KEY (MaNhom) REFERENCES NhomThuoc(MaNhom)
);

-- 3. Bang LoThuoc (Du lieu lien quan: Lo nhap & Han su dung)
CREATE TABLE LoThuoc (
    MaLo INT IDENTITY(1,1) PRIMARY KEY,
    MaThuoc INT NOT NULL,
    SoLo VARCHAR(50) NOT NULL,
    NgaySanXuat DATE NOT NULL,
    HanSuDung DATE NOT NULL,
    GiaNhap DECIMAL(18,0) NOT NULL CHECK (GiaNhap >= 0),
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    SoLuongTon INT NOT NULL CHECK (SoLuongTon >= 0),
    CONSTRAINT FK_LoThuoc_Thuoc FOREIGN KEY (MaThuoc) REFERENCES Thuoc(MaThuoc),
    CONSTRAINT CHK_LoThuoc_HSD CHECK (HanSuDung > NgaySanXuat),
    CONSTRAINT CHK_LoThuoc_Ton CHECK (SoLuongTon <= SoLuongNhap)
);

-- 4. Bang NhanVien
CREATE TABLE NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL CHECK (VaiTro IN (N'Admin', N'DuocSi'))
);

-- 5. Bang HoaDon
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaNV INT NOT NULL,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TenKhachHang NVARCHAR(100) NOT NULL DEFAULT N'Khách lẻ',
    SoDienThoai VARCHAR(15) NULL,
    MaDonBacSi VARCHAR(50) NULL,
    TenBacSi NVARCHAR(100) NULL,
    TongTien DECIMAL(18,0) NOT NULL CHECK (TongTien >= 0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DaThanhToan',
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- 6. Bang ChiTietHoaDon
CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    MaLo INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0),
    ThanhTien DECIMAL(18,0) NOT NULL CHECK (ThanhTien >= 0),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    CONSTRAINT FK_CTHD_LoThuoc FOREIGN KEY (MaLo) REFERENCES LoThuoc(MaLo)
);
GO

