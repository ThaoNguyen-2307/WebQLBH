USE PTUDWEB_Nguyen_66132371_DB
GO

-- =====================================================================
-- Du lieu mau (chi nhap khi bang dang rong)
-- =====================================================================
IF NOT EXISTS (SELECT * FROM KhachHang)
BEGIN
	EXEC KhachHang_Them N'Võ Thị', N'Lan', '0905111222', 'lan.vt@gmail.com', N'15 Trần Phú', '01001', N'lanvt', N'123456'
	EXEC KhachHang_Them N'Đỗ Văn', N'Nam', '0912333444', 'nam.dv@gmail.com', N'27 Lý Thường Kiệt', '01002', N'namdv', N'123456'
	EXEC KhachHang_Them N'Hoàng Thị', N'Hoa', NULL, 'hoa.ht@yahoo.com', N'101 Nguyễn Huệ', '02001', N'hoaht', N'123456'
	EXEC KhachHang_Them N'Bùi Quốc', N'Anh', '0978555666', NULL, N'5 Phan Chu Trinh', '03001', N'anhbq', N'123456'
END
GO
-- CTMH: ghep cac don mua hang va san pham dang co (tranh loi khoa ngoai), don gia lay tu SP
IF NOT EXISTS (SELECT * FROM CTMH)
BEGIN
	;WITH d AS (SELECT MaDMH, ROW_NUMBER() OVER (ORDER BY MaDMH) AS n FROM DonMH),
	      s AS (SELECT MaSP, DonGia, ROW_NUMBER() OVER (ORDER BY MaSP) AS n FROM SP),
	      v AS (SELECT * FROM (VALUES (1,1,10), (1,2,5), (2,3,50), (3,3,30), (3,4,20)) AS t(dn, sn, slm))
	INSERT INTO CTMH(MaDMH, MaSP, SLM, DGM)
	SELECT d.MaDMH, s.MaSP, v.slm, s.DonGia
	FROM v
	JOIN d ON d.n = v.dn
	JOIN s ON s.n = v.sn
END
GO

-- ===== CTMH (chi tiet mua hang) =====
CREATE OR ALTER PROC CTMH_DS
AS
	SELECT * FROM CTMH
	ORDER BY MaDMH, MaSP
GO
CREATE OR ALTER PROC CTMH_CT
	@MaDMH char(7),
	@MaSP char(9)
AS
	SELECT * FROM CTMH
	WHERE MaDMH = @MaDMH AND MaSP = @MaSP
GO
CREATE OR ALTER PROC CTMH_Them
	@MaDMH char(7),
	@MaSP char(9),
	@SLM smallint,
	@DGM money
AS
BEGIN
	IF EXISTS (SELECT * FROM CTMH WHERE MaDMH = @MaDMH AND MaSP = @MaSP)
		RAISERROR(N'Sản phẩm này đã có trong đơn mua hàng', 16, 1)
	ELSE
		INSERT INTO CTMH(MaDMH, MaSP, SLM, DGM)
		VALUES (@MaDMH, @MaSP, @SLM, @DGM)
END
GO
CREATE OR ALTER PROC CTMH_Sua
	@MaDMHCu char(7),	-- khoa cu: biet dong nao can sua
	@MaSPCu char(9),
	@MaDMH char(7),
	@MaSP char(9),
	@SLM smallint,
	@DGM money
AS
BEGIN
	IF (@MaDMH = @MaDMHCu AND @MaSP = @MaSPCu)
		OR NOT EXISTS (SELECT * FROM CTMH WHERE MaDMH = @MaDMH AND MaSP = @MaSP)
		UPDATE CTMH
		SET MaDMH = @MaDMH, MaSP = @MaSP, SLM = @SLM, DGM = @DGM
		WHERE MaDMH = @MaDMHCu AND MaSP = @MaSPCu
	ELSE
		RAISERROR(N'Sản phẩm này đã có trong đơn mua hàng', 16, 1)
END
GO
CREATE OR ALTER PROC CTMH_Xoa
	@MaDMH char(7),
	@MaSP char(9)
AS
	DELETE CTMH
	WHERE MaDMH = @MaDMH AND MaSP = @MaSP
GO

-- ===== KhachHang =====
CREATE OR ALTER PROC KhachHang_DS
AS
	SELECT MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN
	FROM KhachHang
	ORDER BY MaKH
GO
CREATE OR ALTER PROC KhachHang_CT
	@MaKH smallint
AS
	SELECT MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN
	FROM KhachHang
	WHERE MaKH = @MaKH
GO
CREATE OR ALTER PROC KhachHang_Them
	@HoKH nvarchar(30),
	@TenKH nvarchar(20),
	@DienThoai varchar(11),
	@Email varchar(40),
	@DiaChi nvarchar(50),
	@MaXP char(5),
	@TenDN nvarchar(50),
	@MatKhau nvarchar(50)
AS
BEGIN
	IF COLUMNPROPERTY(OBJECT_ID('KhachHang'), 'MaKH', 'IsIdentity') = 1
		INSERT INTO KhachHang(HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN, MatKhau)
		VALUES (@HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN,
			HASHBYTES('SHA2_256', @MatKhau))
	ELSE
	BEGIN
		DECLARE @MaKH smallint = 1
		WHILE @MaKH IN (SELECT MaKH FROM KhachHang)
			SET @MaKH = @MaKH + 1
		INSERT INTO KhachHang(MaKH, HoKH, TenKH, DienThoai, Email, DiaChi, MaXP, TenDN, MatKhau)
		VALUES (@MaKH, @HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN,
			HASHBYTES('SHA2_256', @MatKhau))
	END
END
GO
CREATE OR ALTER PROC KhachHang_Sua
	@MaKH smallint,
	@HoKH nvarchar(30),
	@TenKH nvarchar(20),
	@DienThoai varchar(11),
	@Email varchar(40),
	@DiaChi nvarchar(50),
	@MaXP char(5),
	@TenDN nvarchar(50),
	@MatKhau nvarchar(50)	-- de trong (NULL) thi giu mat khau cu
AS
	UPDATE KhachHang
	SET HoKH = @HoKH, TenKH = @TenKH, DienThoai = @DienThoai, Email = @Email,
		DiaChi = @DiaChi, MaXP = @MaXP, TenDN = @TenDN,
		MatKhau = CASE WHEN @MatKhau IS NULL OR @MatKhau = N'' THEN MatKhau
			ELSE HASHBYTES('SHA2_256', @MatKhau) END
	WHERE MaKH = @MaKH
GO
CREATE OR ALTER PROC KhachHang_Xoa
	@MaKH smallint
AS
	DELETE KhachHang
	WHERE MaKH = @MaKH
GO
