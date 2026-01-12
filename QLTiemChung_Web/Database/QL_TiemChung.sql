CREATE DATABASE QL_TiemChung;
GO
USE QL_TiemChung;
GO

-- ===========================================================================================================================
---------------------------------------------------- THÔNG TIN KHÁCH HÀNG ----------------------------------------------------
-- ===========================================================================================================================
CREATE TABLE KHACHHANG (
    MaKH CHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
	CCCD NVARCHAR(20),
    SDT NVARCHAR(15),
    Email NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(200),
    MaTK INT,
	MaNGH CHAR(10) NULL
)

CREATE TABLE DANHMUC_TIENSU_YTE (
    MaTSYT CHAR(10) PRIMARY KEY,
    TenTSYT NVARCHAR(MAX),
);

CREATE TABLE TIENSU_YTE_BENHNHAN (
    MaTSYT CHAR(10),
    MaKH CHAR(10),
	PRIMARY KEY(MaTSYT, MaKH)
);

-- Người giám hộ, dành cho trẻ em
CREATE TABLE NGUOIGIAMHO (
    MaNGH CHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SDT NVARCHAR(15),
    DiaChi NVARCHAR(200),
    MoiQuanHe NVARCHAR(50)
);

-- ===========================================================================================================================
--------------------------------------------------- NHÂN VIÊN & TÀI KHOẢN ----------------------------------------------------
-- ===========================================================================================================================

CREATE TABLE NHANVIEN (
    MaNV CHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SDT NVARCHAR(15) UNIQUE,
    Email NVARCHAR(100) UNIQUE,
    DiaChi NVARCHAR(200),
	MaChucVu INT,
    MaCoSo INT,
    TrangThai BIT DEFAULT 1, -- 1: đang làm, 0: nghỉ việc
	MaTK INT UNIQUE          
);

CREATE TABLE TAIKHOAN (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);

CREATE TABLE CHUCVU (
    MaChucVu INT IDENTITY(1,1) PRIMARY KEY,
    TenChucVu NVARCHAR(50) UNIQUE
);

-- ===========================================================================================================================
--------------------------------------------------------- CƠ SỞ TIÊM ---------------------------------------------------------
-- ===========================================================================================================================
CREATE TABLE COSOTIEM (
    MaCoSo INT IDENTITY(1,1) PRIMARY KEY,
    TenCoSo NVARCHAR(200) NOT NULL,
    DiaChi NVARCHAR(300),
	TinhThanhPho NVARCHAR(100) NULL,
    SDT NVARCHAR(20),
    Email NVARCHAR(100),
    TrangThai BIT DEFAULT 1, -- 1: Hoạt động, 0: Ngừng hoạt động
	ViDo DECIMAL(10, 8) NULL,   -- Vĩ độ (Latitude)
    KinhDo DECIMAL(11, 8) NULL  -- Kinh độ (Longitude)
);

-- Chi tiết số lượng tồn của mỗi loại vaccine ở từng cơ sở
CREATE TABLE TONKHO_COSO (
    MaCoSo INT NOT NULL,
    MaLo CHAR(50) NOT NULL,
    SoLuongHienTai INT NOT NULL DEFAULT 0,  -- Số liều còn lại tại cơ sở
    NgayCapNhat DATETIME2 DEFAULT GETDATE(),
    PRIMARY KEY (MaCoSo, MaLo),
    CHECK (SoLuongHienTai >= 0)
);

-- ===========================================================================================================================
-------------------------------------------- VACCINE & NHÀ SẢN XUẤT & GÓI VACCINE --------------------------------------------
-- ===========================================================================================================================
CREATE TABLE NHASANXUAT (
    MaNSX INT IDENTITY(1,1) PRIMARY KEY,
    TenNSX NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    SDT CHAR(50),
    Email NVARCHAR(100),
	QuocGia NVARCHAR(100)
);

CREATE TABLE VACCINE (
    MaVaccine CHAR(10) PRIMARY KEY,
    TenVacXin NVARCHAR(100) NOT NULL,
    MaNSX INT NOT NULL,
    SoMuiKhuyenNghi INT,
    MoTa NVARCHAR(200),
	MaLoaiVaccine INT,
	Gia DECIMAL(18,2)
);

CREATE TABLE PHACDO_TIEM (
    MaPhacDo INT IDENTITY(1,1) PRIMARY KEY,
    MaVaccine CHAR(10) NOT NULL,
    MuiThu INT NOT NULL, -- Mũi thứ mấy
    KhoangCachNgay INT NOT NULL, -- Khoảng cách (tính theo ngày) so với mũi trước
    GhiChu NVARCHAR(200)
);

CREATE TABLE LOAI_VACCINE (
    MaLoaiVaccine INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiVaccine NVARCHAR(MAX) NOT NULL,
);

-- Gói dịch vụ
CREATE TABLE GOI_VACCINE (
    MaGoi INT IDENTITY(1,1) PRIMARY KEY,
    TenGoi NVARCHAR(200) NOT NULL,
    MoTa NVARCHAR(500),
    Gia DECIMAL(18,2) NOT NULL
);

CREATE TABLE CHITIET_GOIVACCINE (
    MaGoi INT,
    MaVaccine CHAR(10),
	SoLuong INT NOT NULL DEFAULT 1,
	PRIMARY KEY(MaGoi, MaVaccine)
);


CREATE TABLE PHACDO_GOI (
    MaPhacDoGoi INT IDENTITY(1,1) PRIMARY KEY,
    MaGoi INT NOT NULL,
    MaVaccine CHAR(10) NOT NULL,
    
    -- Mũi thứ mấy của loại vắc xin này trong gói
    ThuTuMui INT NOT NULL DEFAULT 1 CHECK (ThuTuMui >= 1), 
    
    -- Khoảng cách (ngày) so với mũi đầu tiên của gói
    -- 0: Tiêm ngay ngày đầu.
    -- 30: Tiêm sau 1 tháng.
    KhoangCachNgay INT NOT NULL DEFAULT 0 CHECK (KhoangCachNgay >= 0),

    GhiChu NVARCHAR(200),

    FOREIGN KEY (MaGoi) REFERENCES GOI_VACCINE(MaGoi),
    FOREIGN KEY (MaVaccine) REFERENCES VACCINE(MaVaccine)
);

CREATE TABLE PHIEUDK_GOI (
    MaPhieuDKGoi INT IDENTITY(1,1) PRIMARY KEY,
    MaGoi INT,
    MaKH CHAR(10),
    SoMuiDaTiem INT DEFAULT 0,
    DonGia DECIMAL(18,2),
    ThanhTien DECIMAL(18,2),
    TINHTRANG NVARCHAR(100) CHECK(TINHTRANG IN (N'Chưa hoàn thành', N'Hoàn thành')),
	TrangThaiThanhToan NVARCHAR(50) NOT NULL 
        CHECK (TrangThaiThanhToan IN (N'Đã thanh toán', N'Chưa thanh toán'))
		DEFAULT N'Chưa thanh toán',
	HinhThucThanhToan NVARCHAR(50) 
        CHECK (HinhThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')),
    NgayThanhToan DATE
);


-- =============================================================================================================================
--------------------------------------------------- QUY TRÌNH NGHIỆP VỤ TIÊM ---------------------------------------------------
-- =============================================================================================================================
-- Một người đại diện lập phiếu đăng ký, có thể lập cho tối đa 5 người
CREATE TABLE PHIEUDANGKY (
    MaPhieuDK INT IDENTITY(1,1) PRIMARY KEY,
	MaKHDK CHAR(10),
    NgayDangKy DATE DEFAULT GETDATE(),
    HinhThucDangKy NVARCHAR(20) CHECK (HinhThucDangKy IN (N'Online', N'Offline')),
    TrangThai NVARCHAR(20) CHECK (TrangThai IN (N'Chờ xử lý', N'Đã xác nhận', N'Hủy'))
);


-- Từng người trong phiếu đăng ký
CREATE TABLE NGUOI_TIEM_DK (
	MaNguoiDK INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuDK INT NOT NULL,         -- liên kết tới phiếu đăng ký
	MaKH CHAR(10) NOT NULL,
    QuanHe NVARCHAR(50),            -- Quan hệ với người lập phiếu (con, cha, mẹ...)
)

-- Mỗi người trong phiếu đăng ký sẽ có 1 PHIẾU TIÊM "TRONG MỘT NGÀY"
CREATE TABLE PHIEUTIEM ( -- Mục đích: chứng từ y tế chính thức ghi nhận việc tiêm.
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
	MaNguoiDK INT,
	MaPhieuDKGoi INT,
	STT INT NULL,
	Loai NVARCHAR(20) CHECK (Loai IN (N'Lẻ', N'Gói')) DEFAULT N'Lẻ',
    NgayLap DATE DEFAULT GETDATE(),
    TongSoMui INT DEFAULT 0, -- tổng số mũi của 1 người trong một phiếu tiêm (trong một ngày đi tiêm)
	MaCoSo INT NOT NULL,
    TrangThai NVARCHAR(20) CHECK (TrangThai IN (N'Đang thực hiện', N'Hoàn thành', N'Đã hủy')) DEFAULT N'Đang thực hiện'
);

ALTER TABLE PHIEUTIEM
ADD DaGuiMailNhac BIT NOT NULL DEFAULT 0;

-- vì một phiếu tiêm dành cho 1 người/ngày nên sẽ liên kết 1 - 1 với phiếu khám sàng lọc
CREATE TABLE PHIEUKHAMSANGLOC (
	MaPhieu INT PRIMARY KEY,
    NgayKham DATE,
	STT INT NULL,
    ChieuCao DECIMAL(5,2),
    CanNang DECIMAL(5,2),
    Mach INT,
    HuyetAp NVARCHAR(20),
	NhipTho INT, -- lần/phút   
    KetLuan NVARCHAR(50) CHECK (KetLuan IN (N'Đủ điều kiện', N'Không đủ điều kiện')),
	GhiChu NVARCHAR(MAX),
    MaBacSiKham CHAR(10) 
);


-- CHI TIẾT PHIẾU TIÊM (bảng yếu của PHIEUTIEM) đại diện cho 1 mũi tiêm của khách hàng (1 khách hàng có thể tiêm nhiều mũi trong 1 ngày)
CREATE TABLE CHI_TIET_PHIEU_TIEM (
	MaChiTietPhieuTiem INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieu INT NOT NULL,
    MaLo CHAR(50), -- phân vân nên dùng mã lô hay mã vaccine
	HinhThucTiem NVARCHAR(200) CHECK(HinhThucTiem IN (N'Gói', N'Lẻ')),
    MuiThuMay INT, -- số thứ tự mũi của khách để sau này sẽ nhắc tiêm lại
    BacSiTiem CHAR(10),
    TinhTrangSauTiem NVARCHAR(MAX),
    GhiChu NVARCHAR(200),
	NgayHen DATE NOT NULL,
	NgayTiem DATE 
);

-- =============================================================================================================================
--------------------------------------------------- QUY TRÌNH NGHIỆP VỤ THANH TOÁN ---------------------------------------------
-- =============================================================================================================================
-- NẾU KHÁCH HÀNG CHỌN THANH TOÁN GÓI THÌ SẼ KHÔNG CẦN CHI TIẾT HOÁ ĐƠN
CREATE TABLE HOADON (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaKH CHAR(10),
	MaPhieuTiem INT,
    NgayThanhToan DATE ,
    TongTien DECIMAL(18,2),
	TrangThaiThanhToan NVARCHAR(50) NOT NULL 
        CHECK (TrangThaiThanhToan IN (N'Đã thanh toán', N'Chưa thanh toán'))
		DEFAULT N'Chưa thanh toán',
    HinhThucThanhToan NVARCHAR(50) 
        CHECK (HinhThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ'))
);

CREATE TABLE CT_HOADON (
	MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    MaChiTietPhieuTiem INT,
    DonGia DECIMAL(18,2) NOT NULL,
    ThanhTien DECIMAL(18,2) NOT NULL
);




-- =============================================================================================================================
--------------------------------------------------------- QUẢN LÝ KHO ----------------------------------------------------------
-- =============================================================================================================================

-- Chứng từ
CREATE TABLE PHIEU_NHAP (
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    NgayNhap DATE NOT NULL,
	TongTien DECIMAL,
	MaNV CHAR(10) NOT NULL -- nhân viên chịu trách nhiệm kiểm tra
);

CREATE TABLE CT_PHIEU_NHAP (
	MaChiTietPN INT IDENTITY(1,1) PRIMARY KEY,
    MaPN INT,
    MaLo CHAR(50) NOT NULL,
	DonGia DECIMAL,
);

-- Thêm cột mới vào PHIEU_NHAP
ALTER TABLE PHIEU_NHAP 
ADD TrangThai NVARCHAR(20) NOT NULL 
	CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối'))
    CONSTRAINT DF_PHIEUNHAP_TrangThai DEFAULT N'Chờ duyệt';


ALTER TABLE PHIEU_NHAP 
ADD GhiChu NVARCHAR(500) NULL;
ALTER TABLE CT_PHIEU_NHAP
ADD SoLuongNhap INT NOT NULL DEFAULT 0;



-- Lô vaccine
CREATE TABLE LO_VACCINE (
    MaLo CHAR(50) PRIMARY KEY,
    MaVaccine CHAR(10) NOT NULL,
	TinhTrang NVARCHAR(20) CHECK (TinhTrang IN (N'Thành công', N'Lỗi', N'Hết hạn sử dụng', N'Đã hết vaccine' )) ,
    HanSuDung DATE NOT NULL,
    SoLuongNhap INT NOT NULL,
    DaSuDung INT DEFAULT 0,
	DonGia DECIMAL NOT NULL,
);

-- Phiếu xuất
CREATE TABLE PHIEU_XUAT (
    MaPX INT IDENTITY(1,1) PRIMARY KEY,
	MaNV CHAR(10) NOT NULL,
    NgayXuat DATE NOT NULL,
    CoSoNhan INT NOT NULL,
);

ALTER TABLE PHIEU_XUAT ADD TrangThai NVARCHAR(20) NOT NULL
	CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối'))
    CONSTRAINT DF_PHIEUXUAT_TrangThai DEFAULT N'Chờ duyệt';
ALTER TABLE PHIEU_XUAT ADD GhiChu NVARCHAR(500);
ALTER TABLE PHIEU_XUAT 
ADD    TongTien   DECIMAL(18,2) NULL
--ALTER TABLE PHIEU_XUAT
--ADD  MaCoSoXuat INT NOT NULL;  -- Cơ sở nhận thực tế

CREATE TABLE CT_PHIEU_XUAT (
	MaChiTietPX INT IDENTITY(1,1) PRIMARY KEY,
    MaPX INT NOT NULL,
    MaLo CHAR(50) NOT NULL,
	SoLuongXuat INT NOT NULL CHECK (SoLuongXuat > 0)
);

CREATE TABLE PHONG (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong NVARCHAR(100) NOT NULL,
    MaCoSo INT NOT NULL,
    LoaiPhong NVARCHAR(50) NOT NULL 
        CHECK (LoaiPhong IN (N'Khám sàng lọc', N'Tiêm chủng')),
    TrangThai BIT DEFAULT 1, -- 1: Hoạt động, 0: Đang sửa chữa
    
    CONSTRAINT FK_PHONG_COSO FOREIGN KEY (MaCoSo) REFERENCES COSOTIEM(MaCoSo)
);
GO

ALTER TABLE NHANVIEN
ADD MaPhong INT NULL;
GO

ALTER TABLE PHIEUTIEM
ADD MaPhong INT NULL;
GO

ALTER TABLE PHIEUKHAMSANGLOC
ADD MaPhong INT NULL;
GO

-- ===========================================================================================================================
---------------------------------------------------------- KHÓA NGOẠI ----------------------------------------------------------
-- ===========================================================================================================================

-- ================================================== KHÁCH HÀNG ==================================================
ALTER TABLE KHACHHANG
    ADD CONSTRAINT FK_KH_NGH FOREIGN KEY (MaNGH) REFERENCES NGUOIGIAMHO(MaNGH);

ALTER TABLE KHACHHANG
    ADD CONSTRAINT FK_KHACHHANG_TAIKHOAN FOREIGN KEY (MaTK) REFERENCES TAIKHOAN(MaTK);

ALTER TABLE TIENSU_YTE_BENHNHAN
    ADD CONSTRAINT FK_TSYTBN_TSYT FOREIGN KEY (MaTSYT) REFERENCES DANHMUC_TIENSU_YTE(MaTSYT);

ALTER TABLE TIENSU_YTE_BENHNHAN
    ADD CONSTRAINT FK_TSYTBN_KH FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH);

-- ================================================== NHÂN VIÊN & TÀI KHOẢN ==================================================
ALTER TABLE NHANVIEN 
    ADD CONSTRAINT FK_NV_COSO FOREIGN KEY (MaCoSo) REFERENCES COSOTIEM(MaCoSo);

ALTER TABLE NHANVIEN 
    ADD CONSTRAINT FK_NV_CHUCVU FOREIGN KEY (MaChucVu) REFERENCES CHUCVU(MaChucVu);

ALTER TABLE NHANVIEN
    ADD CONSTRAINT FK_NHANVIEN_TAIKHOAN FOREIGN KEY (MaTK) REFERENCES TAIKHOAN(MaTK);

-- ================================================== CƠ SỞ TIÊM & TỒN KHO ==================================================
ALTER TABLE TONKHO_COSO
    ADD CONSTRAINT FK_TONKHO_COSO_COSO FOREIGN KEY (MaCoSo) REFERENCES COSOTIEM(MaCoSo);

ALTER TABLE TONKHO_COSO
    ADD CONSTRAINT FK_TONKHO_COSO_LO FOREIGN KEY (MaLo) REFERENCES LO_VACCINE(MaLo);

-- ================================================== VACCINE & NHÀ SẢN XUẤT ==================================================
ALTER TABLE VACCINE 
    ADD CONSTRAINT FK_VC_NSX FOREIGN KEY (MaNSX) REFERENCES NHASANXUAT(MaNSX);

ALTER TABLE VACCINE 
    ADD CONSTRAINT FK_VC_LVC FOREIGN KEY (MaLoaiVaccine) REFERENCES LOAI_VACCINE(MaLoaiVaccine);

ALTER TABLE PHACDO_TIEM 
    ADD CONSTRAINT FK_PHACDO_VC FOREIGN KEY (MaVaccine) REFERENCES VACCINE(MaVaccine);

ALTER TABLE CHITIET_GOIVACCINE
    ADD CONSTRAINT FK_CTGVC_GVC FOREIGN KEY (MaGoi) REFERENCES GOI_VACCINE(MaGoi);

ALTER TABLE CHITIET_GOIVACCINE
    ADD CONSTRAINT FK_CTGVC_VC FOREIGN KEY (MaVaccine) REFERENCES VACCINE(MaVaccine);

ALTER TABLE PHIEUDK_GOI
    ADD CONSTRAINT FK_DKGOI_KH FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH);

ALTER TABLE PHIEUDK_GOI
    ADD CONSTRAINT FK_KDKGOI_GOI FOREIGN KEY (MaGoi) REFERENCES GOI_VACCINE(MaGoi);

-- ================================================== QUY TRÌNH ĐĂNG KÝ - TIÊM ==================================================
ALTER TABLE PHIEUDANGKY 
    ADD CONSTRAINT FK_PDK_KHDK FOREIGN KEY (MaKHDK) REFERENCES KHACHHANG(MaKH);

ALTER TABLE NGUOI_TIEM_DK 
    ADD CONSTRAINT FK_NGUOITIEMDK_KH FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH);

ALTER TABLE NGUOI_TIEM_DK 
    ADD CONSTRAINT FK_NGUOITIEMDK_PDK FOREIGN KEY (MaPhieuDK) REFERENCES PHIEUDANGKY(MaPhieuDK);

ALTER TABLE PHIEUTIEM 
    ADD CONSTRAINT FK_PT_NGUOITIEMDK FOREIGN KEY (MaNguoiDK) REFERENCES NGUOI_TIEM_DK(MaNguoiDK);

ALTER TABLE PHIEUTIEM
    ADD CONSTRAINT FK_PT_COSO FOREIGN KEY (MaCoSo) REFERENCES COSOTIEM(MaCoSo);


ALTER TABLE PHIEUTIEM
    ADD CONSTRAINT FK_PT_DKGOI FOREIGN KEY (MaPhieuDKGoi) REFERENCES PHIEUDK_GOI(MaPhieuDKGoi);

ALTER TABLE PHIEUTIEM
ADD CONSTRAINT FK_PT_PHONG FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong);
GO

ALTER TABLE PHIEUKHAMSANGLOC 
    ADD CONSTRAINT FK_PKSL_PT FOREIGN KEY (MaPhieu) REFERENCES PHIEUTIEM(MaPhieu);

ALTER TABLE PHIEUKHAMSANGLOC 
    ADD CONSTRAINT FK_PKSL_NV FOREIGN KEY (MaBacSiKham) REFERENCES NHANVIEN(MaNV);

ALTER TABLE PHIEUKHAMSANGLOC
ADD CONSTRAINT FK_PKSL_PHONG FOREIGN KEY (MaPhong) REFERENCES PHONG(MaPhong);
GO

ALTER TABLE CHI_TIET_PHIEU_TIEM 
    ADD CONSTRAINT FK_CTPT_LO FOREIGN KEY (MaLo) REFERENCES LO_VACCINE(MaLo);

ALTER TABLE CHI_TIET_PHIEU_TIEM
    ADD CONSTRAINT FK_CTPT_PT FOREIGN KEY (MaPhieu) REFERENCES PHIEUTIEM(MaPhieu);

ALTER TABLE CHI_TIET_PHIEU_TIEM
    ADD CONSTRAINT FK_CTPT_NV FOREIGN KEY (BacSiTiem) REFERENCES NHANVIEN(MaNV);



-- ================================================== THANH TOÁN ==================================================
ALTER TABLE HOADON 
    ADD CONSTRAINT FK_HD_KH FOREIGN KEY (MaKH) REFERENCES KHACHHANG(MaKH);

ALTER TABLE HOADON 
    ADD CONSTRAINT FK_HD_PT FOREIGN KEY (MaPhieuTiem) REFERENCES PHIEUTIEM(MaPhieu);

ALTER TABLE CT_HOADON 
    ADD CONSTRAINT FK_CTHD_HD FOREIGN KEY (MaHD) REFERENCES HOADON(MaHD);

ALTER TABLE CT_HOADON 
    ADD CONSTRAINT FK_CTHD_CTPT FOREIGN KEY (MaChiTietPhieuTiem) REFERENCES CHI_TIET_PHIEU_TIEM(MaChiTietPhieuTiem);

-- ================================================== QUẢN LÝ KHO ==================================================
ALTER TABLE PHIEU_NHAP 
    ADD CONSTRAINT FK_PN_NV FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV);

ALTER TABLE CT_PHIEU_NHAP 
    ADD CONSTRAINT FK_CTPN_PN FOREIGN KEY (MaPN) REFERENCES PHIEU_NHAP(MaPN);

ALTER TABLE CT_PHIEU_NHAP 
    ADD CONSTRAINT FK_CTPN_LO FOREIGN KEY (MaLo) REFERENCES LO_VACCINE(MaLo);

ALTER TABLE LO_VACCINE 
    ADD CONSTRAINT FK_LO_VX FOREIGN KEY (MaVaccine) REFERENCES VACCINE(MaVaccine);

ALTER TABLE PHIEU_XUAT 
    ADD CONSTRAINT FK_PX_CS FOREIGN KEY (CoSoNhan) REFERENCES COSOTIEM(MaCoSo);

ALTER TABLE PHIEU_XUAT 
    ADD CONSTRAINT FK_PX_NV FOREIGN KEY (MaNV) REFERENCES NHANVIEN(MaNV);

ALTER TABLE CT_PHIEU_XUAT 
    ADD CONSTRAINT FK_CTPX_PX FOREIGN KEY (MaPX) REFERENCES PHIEU_XUAT(MaPX);

ALTER TABLE CT_PHIEU_XUAT 
    ADD CONSTRAINT FK_CTPX_LO FOREIGN KEY (MaLo) REFERENCES LO_VACCINE(MaLo);


