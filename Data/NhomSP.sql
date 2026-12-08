CREATE OR ALTER PROC NhomSP_DS
AS
BEGIN
    SELECT * FROM NhomSP;
END
GO

-- Lấy chi tiết nhóm sản phẩm theo mã
CREATE OR ALTER PROC NhomSP_CT
    @MaNSP TINYINT
AS
BEGIN
    SELECT * FROM NhomSP WHERE MaNSP = @MaNSP;
END
GO

-- Thêm mới nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Them
    @TenNSP NVARCHAR(45)
AS
BEGIN
    INSERT INTO NhomSP (TenNSP)
    VALUES (@TenNSP);
END
GO

-- Sửa nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Sua
    @MaNSP TINYINT,
    @TenNSP NVARCHAR(45)
AS
BEGIN
    UPDATE NhomSP
    SET TenNSP = @TenNSP
    WHERE MaNSP = @MaNSP;
END
GO

-- Xóa nhóm sản phẩm
CREATE OR ALTER PROC NhomSP_Xoa
    @MaNSP TINYINT
AS
BEGIN
    DELETE FROM NhomSP
    WHERE MaNSP = @MaNSP;
END
GO