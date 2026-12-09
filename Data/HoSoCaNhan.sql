USE PTUDWEB_Nguyen_66132371_DB
GO
-- HO SO CA NHAN + THEO DOI DON HANG (chay 1 lan trong SSMS, chay lai nhieu lan khong sao)

-- Don hang suy ra trang thai tu NgayGiao, khong them cot nao:
--   NgayGiao NULL        -> Dang xu ly
--   NgayGiao trong tuong lai -> Dang van chuyen (da xu ly)
--   NgayGiao da toi      -> Da giao

-- Nhan vien bam "Danh dau da xu ly": chuyen sang van chuyen, du kien giao sau 3 ngay
CREATE OR ALTER PROC DonBH_DanhDauDaXuLy
	@MaDBH char(9)
AS
	UPDATE DonBH
	SET NgayGiao = DATEADD(DAY, 3, GETDATE())
	WHERE MaDBH = @MaDBH AND NgayGiao IS NULL
GO
-- Nhan vien bam "Da giao xong": chi ap dung cho don dang van chuyen
CREATE OR ALTER PROC DonBH_DanhDauDaGiao
	@MaDBH char(9)
AS
	UPDATE DonBH
	SET NgayGiao = DATEADD(MINUTE, -1, GETDATE())
	WHERE MaDBH = @MaDBH AND NgayGiao > GETDATE()
GO
-- Khach hang tu doi mat khau (tra ve 0 dong neu mat khau cu sai)
CREATE OR ALTER PROC KhachHang_DoiMatKhau
	@MaKH smallint,
	@MatKhauCu nvarchar(50),
	@MatKhauMoi nvarchar(50)
AS
	UPDATE KhachHang
	SET MatKhau = HASHBYTES('SHA2_256', @MatKhauMoi)
	WHERE MaKH = @MaKH AND MatKhau = HASHBYTES('SHA2_256', @MatKhauCu)
GO
