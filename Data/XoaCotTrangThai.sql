USE PTUDWEB_Nguyen_66132371_DB
GO
-- XOA SACH COT TrangThai CUA BANG DonBH (chay duoc nhieu lan, chua co cot thi bo qua)
-- Buoc 1: don nao da bam "Da xu ly" bang cot cu thi chuyen sang NgayGiao de khong mat trang thai
-- Buoc 2: go rang buoc mac dinh DF_DonBH_TrangThai
-- Buoc 3: xoa cot (du lieu trong cot mat luon)
IF COL_LENGTH('dbo.DonBH', 'TrangThai') IS NOT NULL
BEGIN
    EXEC(N'UPDATE dbo.DonBH SET NgayGiao = DATEADD(DAY, 3, GETDATE()) WHERE TrangThai = N''Đã xử lý'' AND NgayGiao IS NULL');

    DECLARE @df sysname = (SELECT dc.name
                           FROM sys.default_constraints dc
                           JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
                           WHERE dc.parent_object_id = OBJECT_ID('dbo.DonBH') AND c.name = 'TrangThai');
    IF @df IS NOT NULL EXEC(N'ALTER TABLE dbo.DonBH DROP CONSTRAINT ' + @df);

    ALTER TABLE dbo.DonBH DROP COLUMN TrangThai;
END
GO
-- Lam moi 2 thu tuc dung SELECT * de bo cot cu khoi ket qua
EXEC sp_refreshsqlmodule 'DonBH_DS';
EXEC sp_refreshsqlmodule 'DonBH_CT';
GO
-- Thu tuc moi: danh dau don da xu ly bang NgayGiao
CREATE OR ALTER PROC DonBH_DanhDauDaXuLy
	@MaDBH char(9)
AS
	UPDATE DonBH
	SET NgayGiao = DATEADD(DAY, 3, GETDATE())
	WHERE MaDBH = @MaDBH AND NgayGiao IS NULL
GO
-- Kiem tra: khong con cot TrangThai (ket qua phai la NULL)
SELECT COL_LENGTH('dbo.DonBH', 'TrangThai') AS CotTrangThai;
SELECT MaDBH, NgayDat, NgayGiao,
       CASE WHEN NgayGiao IS NULL THEN N'Dang xu ly' ELSE N'Da xu ly' END AS TrangThai
FROM DonBH ORDER BY NgayDat DESC;
