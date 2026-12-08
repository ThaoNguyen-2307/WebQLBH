-- Lấy danh sách loại sản phẩm
CREATE OR ALTER PROC LoaiSP_DS
AS
BEGIN
    SELECT * FROM LoaiSP;
END
GO

-- Lấy chi tiết loại sản phẩm theo mã
CREATE OR ALTER PROC LoaiSP_CT
    @MaLSP SMALLINT
AS
BEGIN
    SELECT * FROM LoaiSP WHERE MaLSP = @MaLSP;
END
GO

-- Thêm mới loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Them
    @TenLSP NVARCHAR(50),
    @MaNSP TINYINT
AS
BEGIN
    INSERT INTO LoaiSP (TenLSP, MaNSP)
    VALUES (@TenLSP, @MaNSP);
END
GO

-- Sửa loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Sua
    @MaLSP SMALLINT,
    @TenLSP NVARCHAR(50),
    @MaNSP TINYINT
AS
BEGIN
    UPDATE LoaiSP
    SET TenLSP = @TenLSP,
        MaNSP = @MaNSP
    WHERE MaLSP = @MaLSP;
END
GO

-- Xóa loại sản phẩm
CREATE OR ALTER PROC LoaiSP_Xoa
    @MaLSP SMALLINT
AS
BEGIN
    DELETE FROM LoaiSP WHERE MaLSP = @MaLSP;
END
GO