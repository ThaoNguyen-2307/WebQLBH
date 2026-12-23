USE PTUDWEB_Nguyen_66132371_DB
GO

-- 1. Them cot NgayHuy vao bang DonBH neu chua co.
IF COL_LENGTH('dbo.DonBH', 'NgayHuy') IS NULL
    ALTER TABLE dbo.DonBH ADD NgayHuy datetime NULL;
GO

-- 2. Chuyen du lieu huy don cu sang DonBH.NgayHuy.
-- Chi cap nhat nhung don chua co NgayHuy, tranh ghi de du lieu da co.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.DonBH_Huy', N'U') IS NOT NULL
BEGIN
    EXEC sys.sp_executesql N'
        UPDATE d
        SET d.NgayHuy = h.NgayHuy
        FROM dbo.DonBH AS d
        INNER JOIN dbo.DonBH_Huy AS h ON h.MaDBH = d.MaDBH
        WHERE d.NgayHuy IS NULL;';

    -- Da chuyen du lieu xong moi xoa bang cu.
    DROP TABLE dbo.DonBH_Huy;
END
COMMIT TRANSACTION;
GO

-- 3. Khach chi duoc huy don cua minh khi don van dang xu ly.
CREATE OR ALTER PROC dbo.DonBH_KhachHuy
    @MaDBH char(9),
    @MaKH smallint
AS
BEGIN
    UPDATE dbo.DonBH
    SET NgayHuy = GETDATE()
    WHERE MaDBH = @MaDBH
      AND MaKH = @MaKH
      AND NgayGiao IS NULL
      AND NgayHuy IS NULL;
END
GO

-- 4. Nhan vien danh dau da xu ly: bo qua don khach da huy.
-- Thu tuc nay cung co trong Bang15_16.sql va Ho so ca nhan.sql (ban cu, chua kiem tra NgayHuy),
-- nen luon chay file nay SAU CUNG.
CREATE OR ALTER PROC dbo.DonBH_DanhDauDaXuLy
    @MaDBH char(9)
AS
BEGIN
    UPDATE dbo.DonBH
    SET NgayGiao = DATEADD(DAY, 3, GETDATE())
    WHERE MaDBH = @MaDBH
      AND NgayGiao IS NULL
      AND NgayHuy IS NULL;
END
GO

-- 5. Refresh cac thu tuc SELECT * de EF Core nhan cot NgayHuy moi.
EXEC sys.sp_refreshsqlmodule N'dbo.DonBH_DS';
EXEC sys.sp_refreshsqlmodule N'dbo.DonBH_CT';
GO

-- Kiem tra ket qua sau khi chay:
SELECT MaDBH, NgayDat, NgayGiao, NgayHuy,
       CASE
           WHEN NgayHuy IS NOT NULL THEN N'Da huy'
           WHEN NgayGiao IS NULL THEN N'Dang xu ly'
           WHEN NgayGiao > GETDATE() THEN N'Dang van chuyen'
           ELSE N'Da giao'
       END AS TrangThai
FROM dbo.DonBH
ORDER BY NgayDat DESC, MaDBH;
GO
