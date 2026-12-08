USE PTUDWEB_Nguyen_66132371_DB;
GO

-- 0. Them nhan vien: KHONG nhap mat khau, mat khau mac dinh = ten dang nhap (da bam SHA2_256).
--    Nhan vien dang nhap xong thi tu doi o muc "Doi mat khau". Ma nhan vien van la cot tu tang (identity).
CREATE OR ALTER PROC NhanVien_Them
    @HoNV nvarchar(30), @TenNV nvarchar(20), @DienThoai varchar(11), @Email varchar(40),
    @TenDN varchar(50), @AnhNV nvarchar(250), @MaPB tinyint
AS
    INSERT INTO NhanVien(HoNV, TenNV, DienThoai, Email, TenDN, MatKhau, AnhNV, MaPB)
    VALUES (@HoNV, @TenNV, @DienThoai, @Email, @TenDN, HASHBYTES('SHA2_256', CAST(@TenDN AS nvarchar(50))), @AnhNV, @MaPB)
GO

-- 1. Dang nhap nhan vien: dung -> tra ve MaNV, sai -> tra ve MaNV = 0
CREATE OR ALTER PROC NhanVien_DangNhap
    @TenDN   varchar(50),
    @MatKhau nvarchar(50)
AS
    SELECT MaNV FROM NhanVien
    WHERE TenDN = @TenDN AND MatKhau = HASHBYTES('SHA2_256', @MatKhau)
    IF @@ROWCOUNT = 0
        SELECT MaNV = 0 --Neu dang nhap sai tra ve MaNV mac dinh = 0
GO

-- 2. Doi mat khau nhan vien (mat khau cu dung moi doi duoc)
CREATE OR ALTER PROC NhanVien_DoiMatKhau
    @TenDN      varchar(50),
    @MatKhauCu  nvarchar(50),
    @MatKhauMoi nvarchar(50)
AS
    UPDATE NhanVien
    SET MatKhau = HASHBYTES('SHA2_256', @MatKhauMoi)
    WHERE TenDN = @TenDN AND MatKhau = HASHBYTES('SHA2_256', @MatKhauCu)
GO

-- 3. Dat lai mat khau nhan vien ve mac dinh = ten dang nhap
CREATE OR ALTER PROC NhanVien_ResetMatKhau
    @TenDN varchar(50)
AS
    UPDATE NhanVien
    SET MatKhau = HASHBYTES('SHA2_256', CAST(@TenDN AS nvarchar(50)))
    WHERE TenDN = @TenDN
GO

-- 4. Dang nhap khach hang (web ban hang goi): sai -> khong co dong nao
CREATE OR ALTER PROC KhachHang_DangNhap
    @TenDN   varchar(50),
    @MatKhau nvarchar(50)
AS
    SELECT MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN
    FROM KhachHang
    WHERE TenDN = @TenDN AND MatKhau = HASHBYTES('SHA2_256', @MatKhau)
GO

-- 5. Thong tin phien lam viec: web goi proc nay o MOI lan mo trang quan ly,
--    nen neu nhan vien bi xoa hoac bi doi quyen thi co hieu luc ngay.
--    Khong co dong nao = nhan vien khong con ton tai.
CREATE OR ALTER PROC NhanVien_PhienLamViec
    @MaNV tinyint
AS
    SELECT nv.MaNV,
           LTRIM(RTRIM(nv.HoNV)) + N' ' + LTRIM(RTRIM(nv.TenNV)) AS HoTen,
           nv.TenDN,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM PhanQuyen pq
                                  JOIN Quyen q ON q.MaQuyen = pq.MaQuyen
                                  WHERE pq.MaNV = nv.MaNV AND q.TenQuyen = N'Quản trị')
                     THEN 1 ELSE 0 END AS bit) AS LaQuanTri
    FROM NhanVien nv
    WHERE nv.MaNV = @MaNV
GO

-- 6. Dem so nhan vien dang co quyen Quan tri (de khong xoa/huy quyen nguoi quan tri cuoi cung)
CREATE OR ALTER PROC NhanVien_DemQuanTri
AS
    SELECT COUNT(DISTINCT pq.MaNV)
    FROM PhanQuyen pq JOIN Quyen q ON q.MaQuyen = pq.MaQuyen
    WHERE q.TenQuyen = N'Quản trị'
GO

-- =====================================================================
-- DU LIEU: quyen, tai khoan quan tri, 5 nhan vien
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM Quyen WHERE TenQuyen = N'Quản trị')
    EXEC Quyen_Them @TenQuyen = N'Quản trị', @MoTa = N'Quản lý toàn bộ hệ thống: nhân viên, khách hàng, phân quyền và mọi bảng dữ liệu';
IF NOT EXISTS (SELECT 1 FROM Quyen WHERE TenQuyen = N'Nhân viên')
    EXEC Quyen_Them @TenQuyen = N'Nhân viên', @MoTa = N'Làm việc với đơn hàng, sản phẩm, nhà cung cấp (thêm, sửa, không được xóa)';

-- Tai khoan quan tri: ten dang nhap nguyen / mat khau Nguyen@123
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'nguyen')
    EXEC NhanVien_Them N'Nguyễn Đỗ Thảo', N'Nguyên', '0392757897', 'nguyen@gmail.com', 'nguyen', NULL, 1;
UPDATE NhanVien SET MatKhau = HASHBYTES('SHA2_256', N'Nguyen@123') WHERE TenDN = 'nguyen';

DECLARE @maNguyen tinyint = (SELECT MaNV FROM NhanVien WHERE TenDN = 'nguyen');
DECLARE @maQuanTri tinyint = (SELECT MaQuyen FROM Quyen WHERE TenQuyen = N'Quản trị');
IF NOT EXISTS (SELECT 1 FROM PhanQuyen WHERE MaQuyen = @maQuanTri AND MaNV = @maNguyen)
    EXEC PhanQuyen_Them @MaQuyen = @maQuanTri, @MaNV = @maNguyen;

-- 5 nhan vien moi: mat khau mac dinh = ten dang nhap (vd tmkhoa / tmkhoa)
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'tmkhoa')
    EXEC NhanVien_Them N'Trần Minh', N'Khoa', '0901000001', 'khoa.tm@fit.vn', 'tmkhoa', NULL, 1;
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'lthuha')
    EXEC NhanVien_Them N'Lê Thu', N'Hà', '0901000002', 'ha.lt@fit.vn', 'lthuha', NULL, 2;
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'pqbao')
    EXEC NhanVien_Them N'Phạm Quốc', N'Bảo', '0901000003', 'bao.pq@fit.vn', 'pqbao', NULL, 3;
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'vnlan')
    EXEC NhanVien_Them N'Võ Ngọc', N'Lan', '0901000004', 'lan.vn@fit.vn', 'vnlan', NULL, 1;
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE TenDN = 'dhnam')
    EXEC NhanVien_Them N'Đặng Hoàng', N'Nam', '0901000005', 'nam.dh@fit.vn', 'dhnam', NULL, 3;

-- Neu truoc do da chay ban cu (5 nguoi nay dung mat khau chung Nv@12345) thi chuyen ve mac dinh = ten dang nhap.
-- Chi doi nhung tai khoan CHUA duoc doi mat khau.
UPDATE NhanVien SET MatKhau = HASHBYTES('SHA2_256', TenDN)
WHERE TenDN IN ('tmkhoa', 'lthuha', 'pqbao', 'vnlan', 'dhnam')
  AND MatKhau = HASHBYTES('SHA2_256', N'Nv@12345');

-- SUA LOI cu: tai khoan nao co mat khau bam theo kieu cu (varchar) thi bam lai dung kieu (nvarchar).
-- Chi tac dong vao tai khoan dang dung mat khau mac dinh = ten dang nhap, khong dung mat khau da tu doi.
UPDATE NhanVien SET MatKhau = HASHBYTES('SHA2_256', CAST(TenDN AS nvarchar(50)))
WHERE MatKhau = HASHBYTES('SHA2_256', CAST(TenDN AS varchar(50)));

-- Ghi nhan quyen "Nhan vien" cho 5 nguoi moi (de bang PhanQuyen co du lieu;
-- web chi can kiem tra quyen "Quan tri", nguoi khac mac dinh la nhan vien)
DECLARE @maNhanVien tinyint = (SELECT MaQuyen FROM Quyen WHERE TenQuyen = N'Nhân viên');
DECLARE @tdn TABLE (TenDN varchar(50));
INSERT @tdn VALUES ('tmkhoa'), ('lthuha'), ('pqbao'), ('vnlan'), ('dhnam');
DECLARE @i tinyint;
DECLARE cs CURSOR LOCAL FOR
    SELECT nv.MaNV FROM NhanVien nv JOIN @tdn t ON t.TenDN = nv.TenDN;
OPEN cs; FETCH NEXT FROM cs INTO @i;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM PhanQuyen WHERE MaQuyen = @maNhanVien AND MaNV = @i)
        EXEC PhanQuyen_Them @MaQuyen = @maNhanVien, @MaNV = @i;
    FETCH NEXT FROM cs INTO @i;
END
CLOSE cs; DEALLOCATE cs;
GO

-- Kiem tra nhanh:
-- EXEC NhanVien_DangNhap 'nguyen', N'Nguyen@123'   --> MaNV cua Nguyen
-- EXEC NhanVien_DangNhap 'nguyen', N'sai'          --> MaNV = 0
-- EXEC NhanVien_PhienLamViec 1                      --> LaQuanTri = 1 neu MaNV 1 la nguyen
-- SELECT * FROM PhanQuyen;
