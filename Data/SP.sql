-- 1. Lấy danh sách sản phẩm (SP_DS)
CREATE OR ALTER PROC SP_DS
AS
BEGIN
    SELECT * FROM SP;
END
GO

-- 2. Lấy chi tiết sản phẩm theo mã (SP_CT)
CREATE OR ALTER PROC SP_CT
    @MaSP CHAR(9)
AS
BEGIN
    SELECT * FROM SP WHERE MaSP = @MaSP;
END
GO

-- 3. Thêm mới sản phẩm (SP_Them)
CREATE OR ALTER PROC SP_Them
    @MaSP CHAR(9),
    @TenSP NVARCHAR(50),
    @DonGia MONEY,
    @AnhSP NVARCHAR(100),
    @MoTaTT NTEXT,
    @ThongTinCT NTEXT,
    @MaLSP SMALLINT,
    @MaDVT TINYINT
AS
BEGIN
    INSERT INTO SP (MaSP, TenSP, DonGia, AnhSP, MoTaTT, ThongTinCT, MaLSP, MaDVT)
    VALUES (@MaSP, @TenSP, @DonGia, @AnhSP, @MoTaTT, @ThongTinCT, @MaLSP, @MaDVT);
END
GO

-- 4. Sửa thông tin sản phẩm (SP_Sua)
CREATE OR ALTER PROC SP_Sua
    @MaSP CHAR(9),
    @TenSP NVARCHAR(50),
    @DonGia MONEY,
    @AnhSP NVARCHAR(100),
    @MoTaTT NTEXT,
    @ThongTinCT NTEXT,
    @MaLSP SMALLINT,
    @MaDVT TINYINT
AS
BEGIN
    UPDATE SP
    SET TenSP = @TenSP,
        DonGia = @DonGia,
        AnhSP = @AnhSP,
        MoTaTT = @MoTaTT,
        ThongTinCT = @ThongTinCT,
        MaLSP = @MaLSP,
        MaDVT = @MaDVT
    WHERE MaSP = @MaSP;
END
GO

-- 5. Xóa sản phẩm theo mã (SP_Xoa)
CREATE OR ALTER PROC SP_Xoa
    @MaSP CHAR(9)
AS
BEGIN
    DELETE FROM SP
    WHERE MaSP = @MaSP;
END
GO