CREATE OR ALTER PROC DonViTinh_CT
    @MaDVT TINYINT
AS
BEGIN
    SELECT * FROM DonViTinh
    WHERE MaDVT = @MaDVT
END
GO
-- 1. Thủ tục Xem chi tiết
CREATE OR ALTER PROC DonViTinh_CT
    @MaDVT TINYINT
AS
BEGIN
    SELECT * FROM DonViTinh WHERE MaDVT = @MaDVT;
END
GO

-- 2. Thủ tục Thêm mới
CREATE OR ALTER PROC DonViTinh_Them
    @TenDVT NVARCHAR(50)
AS
BEGIN
    INSERT INTO DonViTinh (TenDVT) VALUES (@TenDVT);
END
GO

-- 3. Thủ tục Chỉnh sửa
CREATE OR ALTER PROC DonViTinh_Sua
    @MaDVT TINYINT,
    @TenDVT NVARCHAR(50)
AS
BEGIN
    UPDATE DonViTinh SET TenDVT = @TenDVT WHERE MaDVT = @MaDVT;
END
GO

-- 4. Thủ tục Xóa
CREATE OR ALTER PROC DonViTinh_Xoa
    @MaDVT TINYINT
AS
BEGIN
    DELETE FROM DonViTinh WHERE MaDVT = @MaDVT;
END
GO

USE PTUDWEB_Nguyen_66132371_DB;
GO

CREATE OR ALTER PROC DonViTinh_DS
AS
BEGIN
    SELECT * FROM DonViTinh;
END
GO

-- 5. Thủ tục Lấy danh sách có sắp xếp
CREATE OR ALTER PROC DonViTinh_DS_SapXep
AS
BEGIN
    SELECT * 
    FROM DonViTinh
    ORDER BY MaDVT ASC;
END
GO

-- 6. Thủ tục Tìm kiếm theo tên
CREATE OR ALTER PROC DonViTinh_TimKiem
    @TuKhoa NVARCHAR(50)
AS
BEGIN
    SELECT * 
    FROM DonViTinh
    WHERE TenDVT LIKE N'%' + @TuKhoa + '%';
END
GO