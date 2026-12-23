USE PTUDWEB_Nguyen_66132371_DB
GO
-- SO DIEN THOAI NHAN HANG + PHUONG THUC THANH TOAN CUA DON BAN HANG
IF COL_LENGTH('dbo.DonBH', 'DienThoaiNhan') IS NULL
    ALTER TABLE dbo.DonBH ADD DienThoaiNhan varchar(11) NULL;
GO

IF COL_LENGTH('dbo.DonBH', 'PTThanhToan') IS NULL
    ALTER TABLE dbo.DonBH ADD PTThanhToan nvarchar(30) NULL;
GO

-- Lam moi 2 thu tuc dung SELECT * de ket qua co them 2 cot moi
EXEC sp_refreshsqlmodule 'DonBH_DS';
EXEC sp_refreshsqlmodule 'DonBH_CT';
GO

-- Web dat hang goi thu tuc nay sau khi tao don (DonBH_Them cua trang quan ly giu nguyen)
CREATE OR ALTER PROC DonBH_GhiThanhToan
	@MaDBH char(9),
	@DienThoai varchar(11),
	@PT nvarchar(30)
AS
	UPDATE DonBH
	SET DienThoaiNhan = @DienThoai, PTThanhToan = @PT
	WHERE MaDBH = @MaDBH
GO

-- Kiem tra
SELECT TOP 5 MaDBH, NgayDat, DienThoaiNhan, PTThanhToan FROM DonBH ORDER BY NgayDat DESC;
