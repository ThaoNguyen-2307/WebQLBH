USE PTUDWEB_Nguyen_66132371_DB;
GO

-- ======================= DU LIEU MAU ===============================
IF NOT EXISTS (SELECT 1 FROM Quyen)
INSERT INTO Quyen(TenQuyen, MoTa) VALUES
(N'Quản trị hệ thống', N'Toàn quyền quản lý hệ thống'),
(N'Bán hàng',          N'Lập đơn bán hàng, quản lý khách hàng'),
(N'Quản lý kho',       N'Nhập xuất, kiểm kê hàng hóa');
GO
IF NOT EXISTS (SELECT 1 FROM PhanQuyen)
INSERT INTO PhanQuyen(MaQuyen, MaNV) VALUES (1,1), (2,2), (3,3);
GO
IF NOT EXISTS (SELECT 1 FROM NhaCC)
INSERT INTO NhaCC(TenNCC, DienThoai, Email, DiaChi, MaXP) VALUES
(N'Công ty TNHH Thiên Long',  '0258123456', 'thienlong@gmail.com', N'12 Trần Phú',     '01001'),
(N'Công ty CP Hòa Phát',      '0236987654', 'hoaphat@gmail.com',   N'45 Bạch Đằng',    '02001'),
(N'Công ty TNHH Vinamilk',    '0283456789', 'vinamilk@gmail.com',  N'10 Nguyễn Huệ',   '03001');
GO
IF NOT EXISTS (SELECT 1 FROM DonMH)
INSERT INTO DonMH(MaDMH, NgayDat, NgayGiao, MaNV, MaNCC) VALUES
('2611001', '2026-11-02 08:30', '2026-11-05 14:00', 1, 1),
('2611002', '2026-11-10 09:15', NULL,                2, 2),
('2611003', '2026-11-20 10:00', '2026-11-25 16:30', 3, 3);
GO

-- ======================= THU TUC: Quyen ===========================
-- ===== 09. Quyen =====
CREATE OR ALTER PROC Quyen_DS
AS
    SELECT * FROM Quyen
    ORDER BY MaQuyen, TenQuyen
GO
CREATE OR ALTER PROC Quyen_CT
    @MaQuyen tinyint
AS
    SELECT * FROM Quyen
    WHERE MaQuyen = @MaQuyen
GO
CREATE OR ALTER PROC Quyen_Them
    @TenQuyen nvarchar(50),
    @MoTa ntext
AS
BEGIN
    IF COLUMNPROPERTY(OBJECT_ID('Quyen'), 'MaQuyen', 'IsIdentity') = 1
        INSERT INTO Quyen(TenQuyen, MoTa) VALUES (@TenQuyen, @MoTa)
    ELSE
    BEGIN
        DECLARE @MaQuyen tinyint = 1
        WHILE @MaQuyen IN (SELECT MaQuyen FROM Quyen)
            SET @MaQuyen = @MaQuyen + 1
        INSERT INTO Quyen(MaQuyen, TenQuyen, MoTa)
        VALUES (@MaQuyen, @TenQuyen, @MoTa)
    END
END
GO
CREATE OR ALTER PROC Quyen_Sua
    @MaQuyen tinyint,
    @TenQuyen nvarchar(50),
    @MoTa ntext
AS
    UPDATE Quyen
    SET TenQuyen = @TenQuyen, MoTa = @MoTa
    WHERE MaQuyen = @MaQuyen
GO
CREATE OR ALTER PROC Quyen_Xoa
    @MaQuyen tinyint
AS
    DELETE FROM Quyen WHERE MaQuyen = @MaQuyen
GO

-- ===== 10. PhanQuyen (khoa chinh 2 cot) =====
CREATE OR ALTER PROC PhanQuyen_DS
AS
    SELECT * FROM PhanQuyen
    ORDER BY MaNV, MaQuyen
GO
CREATE OR ALTER PROC PhanQuyen_CT
    @MaQuyen tinyint,
    @MaNV tinyint
AS
    SELECT * FROM PhanQuyen
    WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV
GO
CREATE OR ALTER PROC PhanQuyen_Them
    @MaQuyen tinyint,
    @MaNV tinyint
AS
    IF NOT EXISTS (SELECT * FROM PhanQuyen WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV)
        INSERT INTO PhanQuyen(MaQuyen, MaNV)
        VALUES (@MaQuyen, @MaNV)
GO
-- Sua: doi (MaQuyenCu, MaNVCu) thanh (MaQuyen, MaNV)
CREATE OR ALTER PROC PhanQuyen_Sua
    @MaQuyenCu tinyint,
    @MaNVCu tinyint,
    @MaQuyen tinyint,
    @MaNV tinyint
AS
    IF NOT EXISTS (SELECT * FROM PhanQuyen WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV)
        UPDATE PhanQuyen
        SET MaQuyen = @MaQuyen, MaNV = @MaNV
        WHERE MaQuyen = @MaQuyenCu AND MaNV = @MaNVCu
GO
CREATE OR ALTER PROC PhanQuyen_Xoa
    @MaQuyen tinyint,
    @MaNV tinyint
AS
    DELETE PhanQuyen
    WHERE MaQuyen = @MaQuyen AND MaNV = @MaNV
GO

-- ===== NhaCC =====
CREATE OR ALTER PROC NhaCC_DS
AS
    SELECT * FROM NhaCC
    ORDER BY MaNCC
GO
CREATE OR ALTER PROC NhaCC_CT
    @MaNCC smallint
AS
    SELECT * FROM NhaCC
    WHERE MaNCC = @MaNCC
GO
CREATE OR ALTER PROC NhaCC_Them
    @TenNCC nvarchar(50),
    @DienThoai varchar(11),
    @Email varchar(40),
    @DiaChi nvarchar(50),
    @MaXP char(5)
AS
BEGIN
    IF COLUMNPROPERTY(OBJECT_ID('NhaCC'), 'MaNCC', 'IsIdentity') = 1
        INSERT INTO NhaCC(TenNCC, DienThoai, Email, DiaChi, MaXP)
        VALUES (@TenNCC, @DienThoai, @Email, @DiaChi, @MaXP)
    ELSE
    BEGIN
        DECLARE @MaNCC smallint = 1
        WHILE @MaNCC IN (SELECT MaNCC FROM NhaCC)
            SET @MaNCC = @MaNCC + 1
        INSERT INTO NhaCC(MaNCC, TenNCC, DienThoai, Email, DiaChi, MaXP)
        VALUES (@MaNCC, @TenNCC, @DienThoai, @Email, @DiaChi, @MaXP)
    END
END
GO
CREATE OR ALTER PROC NhaCC_Sua
    @MaNCC smallint,
    @TenNCC nvarchar(50),
    @DienThoai varchar(11),
    @Email varchar(40),
    @DiaChi nvarchar(50),
    @MaXP char(5)
AS
    UPDATE NhaCC
    SET TenNCC = @TenNCC, DienThoai = @DienThoai, Email = @Email,
        DiaChi = @DiaChi, MaXP = @MaXP
    WHERE MaNCC = @MaNCC
GO
CREATE OR ALTER PROC NhaCC_Xoa
    @MaNCC smallint
AS
    DELETE FROM NhaCC WHERE MaNCC = @MaNCC
GO

-- ===== DonMH =====
CREATE OR ALTER PROC DonMH_DS
AS
    SELECT * FROM DonMH
    ORDER BY NgayDat DESC, MaDMH
GO
CREATE OR ALTER PROC DonMH_CT
    @MaDMH char(7)
AS
    SELECT * FROM DonMH
    WHERE MaDMH = @MaDMH
GO
CREATE OR ALTER PROC DonMH_Them
    @NgayDat smalldatetime,
    @NgayGiao smalldatetime,
    @MaNV tinyint,
    @MaNCC smallint
AS
BEGIN
    -- Ma don mua hang: yyMM + so thu tu 3 chu so, vd 2611001
    DECLARE @MaDMH char(7)
    SET @MaDMH = FORMAT(GETDATE(), 'yyMM') + '001'
    WHILE @MaDMH IN (SELECT MaDMH FROM DonMH)
        SET @MaDMH = CAST(CAST(@MaDMH AS int) + 1 AS char(7))
    INSERT INTO DonMH(MaDMH, NgayDat, NgayGiao, MaNV, MaNCC)
    VALUES (@MaDMH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @MaNV, @MaNCC)
END
GO
CREATE OR ALTER PROC DonMH_Sua
    @MaDMH char(7),
    @NgayDat smalldatetime,
    @NgayGiao smalldatetime,
    @MaNV tinyint,
    @MaNCC smallint
AS
    UPDATE DonMH
    SET NgayDat = @NgayDat, NgayGiao = @NgayGiao, MaNV = @MaNV, MaNCC = @MaNCC
    WHERE MaDMH = @MaDMH
GO
CREATE OR ALTER PROC DonMH_Xoa
    @MaDMH char(7)
AS
    DELETE FROM DonMH WHERE MaDMH = @MaDMH
GO

-- Kiem tra
SELECT * FROM Quyen; SELECT * FROM PhanQuyen; SELECT * FROM NhaCC; SELECT * FROM DonMH;
