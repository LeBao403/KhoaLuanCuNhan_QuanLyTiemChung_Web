USE QL_TiemChung
GO

-- ======================================================================================
-- PHẦN 1: KHỞI TẠO CÁC ROLE (VAI TRÒ)
-- ======================================================================================

-- 1. Giám Đốc 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'GiamDoc' AND type = 'R')
    CREATE ROLE GiamDoc;
GO

-- 2. Tiếp Tân 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'NhanVienTiepTan' AND type = 'R')
    CREATE ROLE NhanVienTiepTan;
GO

-- 3. Bác Sĩ Khám Sàng Lọc
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BacSiKhamSangLoc' AND type = 'R')
    CREATE ROLE BacSiKhamSangLoc;
GO

-- 4. Bác Sĩ Tiêm 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'BacSiTiem' AND type = 'R')
    CREATE ROLE BacSiTiem;
GO

-- 5. Thu Ngân 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'NhanVienThuNgan' AND type = 'R')
    CREATE ROLE NhanVienThuNgan;
GO

-- 6. Thủ Kho 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'NhanVienKho' AND type = 'R')
    CREATE ROLE NhanVienKho;
GO

-- 7. Khách Hàng 
IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'KhachHang' AND type = 'R')
    CREATE ROLE KhachHang;
GO

-- ======================================================================================
-- PHẦN 2: CẤP QUYỀN (GRANT PERMISSIONS)
-- ======================================================================================

-- --------------------------------------------------------------------------------------
-- A. GIÁM ĐỐC 
-- --------------------------------------------------------------------------------------
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA :: dbo TO GiamDoc;
GRANT EXECUTE TO GiamDoc;
GO

-- --------------------------------------------------------------------------------------
-- B. NHÂN VIÊN TIẾP TÂN
-- --------------------------------------------------------------------------------------
-- 1. Quản lý Khách hàng & Người giám hộ
GRANT SELECT, INSERT, UPDATE ON KHACHHANG TO NhanVienTiepTan;
GRANT SELECT, INSERT, UPDATE ON NGUOIGIAMHO TO NhanVienTiepTan;

-- 2. Quy trình Đăng ký & Xếp hàng
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEUDANGKY TO NhanVienTiepTan;
GRANT SELECT, INSERT, UPDATE, DELETE ON NGUOI_TIEM_DK TO NhanVienTiepTan;
GRANT SELECT, INSERT, UPDATE ON PHIEUTIEM TO NhanVienTiepTan; 

-- 3. Tạo Hóa Đơn 
GRANT SELECT, INSERT, UPDATE ON HOADON TO NhanVienTiepTan;
GRANT SELECT, INSERT, UPDATE ON CT_HOADON TO NhanVienTiepTan;
GRANT SELECT, INSERT, UPDATE ON PHIEUDK_GOI TO NhanVienTiepTan;

-- 4. Tra cứu thông tin
GRANT SELECT ON VACCINE TO NhanVienTiepTan;
GRANT SELECT ON GOI_VACCINE TO NhanVienTiepTan;
GRANT SELECT ON CHITIET_GOIVACCINE TO NhanVienTiepTan;
GRANT SELECT ON PHACDO_TIEM TO NhanVienTiepTan;
GRANT SELECT ON COSOTIEM TO NhanVienTiepTan;
GRANT SELECT ON PHONG TO NhanVienTiepTan;
GO

-- --------------------------------------------------------------------------------------
-- C. BÁC SĨ KHÁM SÀNG LỌC
-- --------------------------------------------------------------------------------------
-- 1. Nghiệp vụ Khám
GRANT SELECT, INSERT, UPDATE ON PHIEUKHAMSANGLOC TO BacSiKhamSangLoc;
GRANT SELECT, INSERT, UPDATE ON TIENSU_YTE_BENHNHAN TO BacSiKhamSangLoc;
GRANT SELECT ON DANHMUC_TIENSU_YTE TO BacSiKhamSangLoc;

-- 2. Chỉ định Mũi tiêm 
GRANT SELECT, INSERT, UPDATE, DELETE ON CHI_TIET_PHIEU_TIEM TO BacSiKhamSangLoc;

-- 3. Tra cứu tồn kho để chỉ định thuốc
GRANT SELECT ON TONKHO_COSO TO BacSiKhamSangLoc;
GRANT SELECT ON VACCINE TO BacSiKhamSangLoc;
GRANT SELECT ON LO_VACCINE TO BacSiKhamSangLoc;

-- 4. Xem thông tin khách
GRANT SELECT ON KHACHHANG TO BacSiKhamSangLoc;
GRANT SELECT ON PHIEUTIEM TO BacSiKhamSangLoc;
GO

-- --------------------------------------------------------------------------------------
-- D. BÁC SĨ TIÊM
-- --------------------------------------------------------------------------------------
-- 1. Xác nhận tiêm 
GRANT SELECT, UPDATE ON CHI_TIET_PHIEU_TIEM TO BacSiTiem;

-- 2. Hoàn thành phiếu
GRANT SELECT, UPDATE ON PHIEUTIEM TO BacSiTiem;

-- 3. Xem thông tin cần thiết 
GRANT SELECT ON KHACHHANG TO BacSiTiem;
GRANT SELECT ON PHIEUKHAMSANGLOC TO BacSiTiem; 
GRANT SELECT ON LO_VACCINE TO BacSiTiem;
GO

-- --------------------------------------------------------------------------------------
-- E. NHÂN VIÊN THU NGÂN
-- --------------------------------------------------------------------------------------
-- 1. Thu tiền
GRANT SELECT, UPDATE ON HOADON TO NhanVienThuNgan;
GRANT SELECT, UPDATE ON PHIEUDK_GOI TO NhanVienThuNgan;

-- 2. Tạo hóa đơn bổ sung 
GRANT INSERT ON HOADON TO NhanVienThuNgan;
GRANT INSERT, UPDATE ON CT_HOADON TO NhanVienThuNgan;

-- 3. Xem thông tin để tính tiền
GRANT SELECT ON KHACHHANG TO NhanVienThuNgan;
GRANT SELECT ON CHI_TIET_PHIEU_TIEM TO NhanVienThuNgan;
GRANT SELECT ON VACCINE TO NhanVienThuNgan;
GRANT SELECT ON LO_VACCINE TO NhanVienThuNgan;
GO

-- --------------------------------------------------------------------------------------
-- F. NHÂN VIÊN KHO
-- --------------------------------------------------------------------------------------
-- 1. Quản lý Nhập/Xuất
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEU_NHAP TO NhanVienKho;
GRANT SELECT, INSERT, UPDATE, DELETE ON CT_PHIEU_NHAP TO NhanVienKho;
GRANT SELECT, INSERT, UPDATE, DELETE ON PHIEU_XUAT TO NhanVienKho;
GRANT SELECT, INSERT, UPDATE, DELETE ON CT_PHIEU_XUAT TO NhanVienKho;

-- 2. Quản lý Hàng hóa
GRANT SELECT, INSERT, UPDATE ON LO_VACCINE TO NhanVienKho;
GRANT SELECT, UPDATE ON TONKHO_COSO TO NhanVienKho; -- Cập nhật số lượng
GRANT SELECT, INSERT, UPDATE ON VACCINE TO NhanVienKho;
GRANT SELECT, INSERT, UPDATE ON NHASANXUAT TO NhanVienKho;
GO

-- --------------------------------------------------------------------------------------
-- G. KHÁCH HÀNG (ONLINE)
-- --------------------------------------------------------------------------------------
GRANT SELECT ON VACCINE TO KhachHang;
GRANT SELECT ON GOI_VACCINE TO KhachHang;
GRANT SELECT ON CHITIET_GOIVACCINE TO KhachHang;
GRANT SELECT ON COSOTIEM TO KhachHang;

-- Đăng ký & Sửa thông tin cá nhân
GRANT SELECT, INSERT ON PHIEUDANGKY TO KhachHang;
GRANT SELECT, INSERT ON NGUOI_TIEM_DK TO KhachHang;
GRANT SELECT, UPDATE ON KHACHHANG TO KhachHang;
GO

-- ======================================================================================
-- PHẦN 3: STORED PROCEDURE TẠO TÀI KHOẢN TỰ ĐỘNG GÁN QUYỀN
-- ======================================================================================
-- Tạo nhân viên mới trên phần mềm.

CREATE OR ALTER PROCEDURE sp_TaoTaiKhoanNhanVien
    @Username NVARCHAR(50),
    @Password NVARCHAR(200),
    @MaNV CHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
            
            -- 1. Tạo SQL Server Login
            DECLARE @SQL NVARCHAR(MAX);
            SET @SQL = N'CREATE LOGIN [' + @Username + N'] WITH PASSWORD = ''' + @Password + N''', CHECK_POLICY = OFF;';
            EXEC sp_executesql @SQL;

            -- 2. Tạo User trong Database map với Login
            SET @SQL = N'CREATE USER [' + @Username + N'] FOR LOGIN [' + @Username + N'];';
            EXEC sp_executesql @SQL;

            -- 3. Lấy tên chức vụ từ MaNV
            DECLARE @TenChucVu NVARCHAR(50);
            SELECT @TenChucVu = CV.TenChucVu 
            FROM NHANVIEN NV 
            JOIN CHUCVU CV ON NV.MaChucVu = CV.MaChucVu 
            WHERE NV.MaNV = @MaNV;

            -- 4. Map chức vụ sang Role
            DECLARE @RoleName NVARCHAR(50) = NULL;

            IF @TenChucVu LIKE N'%Giám đốc%' SET @RoleName = 'GiamDoc';
            ELSE IF @TenChucVu LIKE N'%Tiếp tân%' SET @RoleName = 'NhanVienTiepTan';
            ELSE IF @TenChucVu LIKE N'%sàng lọc%' SET @RoleName = 'BacSiKhamSangLoc';
            ELSE IF @TenChucVu LIKE N'%tiêm%' SET @RoleName = 'BacSiTiem'; -- Bắt chữ 'tiêm' trong 'Bác sĩ tiêm'
            ELSE IF @TenChucVu LIKE N'%Thu ngân%' SET @RoleName = 'NhanVienThuNgan';
            ELSE IF @TenChucVu LIKE N'%Kho%' SET @RoleName = 'NhanVienKho';

            -- 5. Add User vào Role
            IF @RoleName IS NOT NULL
            BEGIN
                SET @SQL = N'ALTER ROLE [' + @RoleName + N'] ADD MEMBER [' + @Username + N'];';
                EXEC sp_executesql @SQL;
            END
            ELSE
            BEGIN
                PRINT N'Cảnh báo: Không tìm thấy Role phù hợp cho chức vụ ' + ISNULL(@TenChucVu, 'NULL');
            END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR (@ErrorMessage, 16, 1);
    END CATCH
END
GO

-- ======================================================================================
-- PHẦN 4: TRIGGER TỰ ĐỘNG ĐỔI QUYỀN KHI ĐỔI CHỨC VỤ
-- ======================================================================================
-- Khi cập nhật MaChucVu trong bảng NHANVIEN, quyền trong DB cũng tự đổi theo.

CREATE OR ALTER TRIGGER trg_UpdateQuyenNhanVien
ON NHANVIEN
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Chỉ chạy khi MaChucVu thay đổi
    IF UPDATE(MaChucVu)
    BEGIN
        DECLARE @Username NVARCHAR(50);
        DECLARE @OldChucVu NVARCHAR(50);
        DECLARE @NewChucVu NVARCHAR(50);
        DECLARE @OldRole NVARCHAR(50);
        DECLARE @NewRole NVARCHAR(50);

        -- Cursor để xử lý trường hợp update nhiều dòng cùng lúc
        DECLARE cur_UpdateRole CURSOR FOR
        SELECT 
            TK.Username,
            CV_Old.TenChucVu,
            CV_New.TenChucVu
        FROM inserted I
        JOIN deleted D ON I.MaNV = D.MaNV
        JOIN TAIKHOAN TK ON I.MaTK = TK.MaTK
        JOIN CHUCVU CV_New ON I.MaChucVu = CV_New.MaChucVu
        JOIN CHUCVU CV_Old ON D.MaChucVu = CV_Old.MaChucVu;

        OPEN cur_UpdateRole;
        FETCH NEXT FROM cur_UpdateRole INTO @Username, @OldChucVu, @NewChucVu;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Reset biến
            SET @OldRole = NULL;
            SET @NewRole = NULL;

            -- Map Role Cũ
            IF @OldChucVu LIKE N'%Giám đốc%' SET @OldRole = 'GiamDoc';
            ELSE IF @OldChucVu LIKE N'%Tiếp tân%' SET @OldRole = 'NhanVienTiepTan';
            ELSE IF @OldChucVu LIKE N'%sàng lọc%' SET @OldRole = 'BacSiKhamSangLoc';
            ELSE IF @OldChucVu LIKE N'%tiêm%' SET @OldRole = 'BacSiTiem';
            ELSE IF @OldChucVu LIKE N'%Thu ngân%' SET @OldRole = 'NhanVienThuNgan';
            ELSE IF @OldChucVu LIKE N'%Kho%' SET @OldRole = 'NhanVienKho';

            -- Map Role Mới
            IF @NewChucVu LIKE N'%Giám đốc%' SET @NewRole = 'GiamDoc';
            ELSE IF @NewChucVu LIKE N'%Tiếp tân%' SET @NewRole = 'NhanVienTiepTan';
            ELSE IF @NewChucVu LIKE N'%sàng lọc%' SET @NewRole = 'BacSiKhamSangLoc';
            ELSE IF @NewChucVu LIKE N'%tiêm%' SET @NewRole = 'BacSiTiem';
            ELSE IF @NewChucVu LIKE N'%Thu ngân%' SET @NewRole = 'NhanVienThuNgan';
            ELSE IF @NewChucVu LIKE N'%Kho%' SET @NewRole = 'NhanVienKho';

            DECLARE @SQL NVARCHAR(MAX);

            -- Gỡ Role cũ
            IF @OldRole IS NOT NULL
            BEGIN
                SET @SQL = N'ALTER ROLE [' + @OldRole + N'] DROP MEMBER [' + @Username + N'];';
                EXEC sp_executesql @SQL;
            END

            -- Thêm Role mới
            IF @NewRole IS NOT NULL
            BEGIN
                SET @SQL = N'ALTER ROLE [' + @NewRole + N'] ADD MEMBER [' + @Username + N'];';
                EXEC sp_executesql @SQL;
            END

            FETCH NEXT FROM cur_UpdateRole INTO @Username, @OldChucVu, @NewChucVu;
        END

        CLOSE cur_UpdateRole;
        DEALLOCATE cur_UpdateRole;
    END
END
GO