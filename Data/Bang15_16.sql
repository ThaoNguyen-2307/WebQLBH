USE PTUDWEB_Nguyen_66132371_DB
GO

-- Du lieu mau (chi nhap khi bang dang rong)
BEGIN TRY
	IF NOT EXISTS (SELECT * FROM DonBH)
	BEGIN
		;WITH k AS (SELECT MaKH, DiaChi, MaXP, ROW_NUMBER() OVER (ORDER BY MaKH) AS n FROM KhachHang),
		      nv AS (SELECT MaNV, ROW_NUMBER() OVER (ORDER BY MaNV) AS n FROM NhanVien),
		      v AS (SELECT * FROM (VALUES
				('261125001', CAST('2026-11-25 09:30' AS smalldatetime), CAST('2026-11-27 15:00' AS smalldatetime), 1, 1),
				('261126001', CAST('2026-11-26 14:10' AS smalldatetime), CAST('2026-11-29 09:00' AS smalldatetime), 2, 2),
				('261127001', CAST('2026-11-27 08:45' AS smalldatetime), NULL, 3, 1),
				('261128001', CAST('2026-11-28 16:20' AS smalldatetime), NULL, 4, 2)
			) AS t(MaDBH, NgayDat, NgayGiao, kn, nvn))
		INSERT INTO DonBH(MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH)
		SELECT v.MaDBH, v.NgayDat, v.NgayGiao, k.DiaChi, k.MaXP, nv.MaNV, k.MaKH
		FROM v JOIN k ON k.n = v.kn JOIN nv ON nv.n = v.nvn
	END
END TRY
BEGIN CATCH PRINT N'Bỏ qua dữ liệu mẫu DonBH: ' + ERROR_MESSAGE() END CATCH
GO
-- CTBH: ghep don ban hang va san pham dang co, don gia lay tu SP
BEGIN TRY
	IF NOT EXISTS (SELECT * FROM CTBH)
	BEGIN
		;WITH d AS (SELECT MaDBH, ROW_NUMBER() OVER (ORDER BY MaDBH) AS n FROM DonBH),
		      s AS (SELECT MaSP, DonGia, ROW_NUMBER() OVER (ORDER BY MaSP) AS n FROM SP),
		      v AS (SELECT * FROM (VALUES (1,1,1), (1,2,2), (2,3,3), (3,3,5), (4,4,1)) AS t(dn, sn, slb))
		INSERT INTO CTBH(MaDBH, MaSP, SLB, DGB)
		SELECT d.MaDBH, s.MaSP, v.slb, s.DonGia
		FROM v JOIN d ON d.n = v.dn JOIN s ON s.n = v.sn
	END
END TRY
BEGIN CATCH PRINT N'Bỏ qua dữ liệu mẫu CTBH: ' + ERROR_MESSAGE() END CATCH
GO

-- ===== 15. DonBH (don ban hang) =====
CREATE OR ALTER PROC DonBH_DS
AS
	SELECT * FROM DonBH
	ORDER BY NgayDat DESC, MaDBH
GO
CREATE OR ALTER PROC DonBH_CT
	@MaDBH char(9)
AS
	SELECT * FROM DonBH
	WHERE MaDBH = @MaDBH
GO
CREATE OR ALTER PROC DonBH_Them
	@NgayDat smalldatetime,
	@NgayGiao smalldatetime,
	@DCGH nvarchar(50),
	@MaXP char(5),
	@MaNV tinyint,
	@MaKH smallint
AS
BEGIN
	-- Ma don ban hang: yyMMdd + so thu tu 3 chu so, vd 261025001
	DECLARE @MaDBH char(9)
	SET @MaDBH = FORMAT(ISNULL(@NgayDat, GETDATE()), 'yyMMdd') + '001'
	WHILE @MaDBH IN (SELECT MaDBH FROM DonBH)
		SET @MaDBH = CAST(CAST(@MaDBH AS bigint) + 1 AS char(9))
	INSERT INTO DonBH(MaDBH, NgayDat, NgayGiao, DCGH, MaXP, MaNV, MaKH)
	VALUES (@MaDBH, ISNULL(@NgayDat, GETDATE()), @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH)
END
GO
CREATE OR ALTER PROC DonBH_Sua
	@MaDBH char(9),
	@NgayDat smalldatetime,
	@NgayGiao smalldatetime,
	@DCGH nvarchar(50),
	@MaXP char(5),
	@MaNV tinyint,
	@MaKH smallint
AS
	UPDATE DonBH
	SET NgayDat = @NgayDat, NgayGiao = @NgayGiao, DCGH = @DCGH,
		MaXP = @MaXP, MaNV = @MaNV, MaKH = @MaKH
	WHERE MaDBH = @MaDBH
GO
CREATE OR ALTER PROC DonBH_Xoa
	@MaDBH char(9)
AS
	DELETE DonBH
	WHERE MaDBH = @MaDBH
GO

-- ===== 16. CTBH (chi tiet ban hang) =====
-- Khoa chinh gom 2 cot (MaDBH, MaSP)
CREATE OR ALTER PROC CTBH_DS
AS
	SELECT * FROM CTBH
	ORDER BY MaDBH, MaSP
GO
CREATE OR ALTER PROC CTBH_CT
	@MaDBH char(9),
	@MaSP char(9)
AS
	SELECT * FROM CTBH
	WHERE MaDBH = @MaDBH AND MaSP = @MaSP
GO
CREATE OR ALTER PROC CTBH_Them
	@MaDBH char(9),
	@MaSP char(9),
	@SLB tinyint,
	@DGB money
AS
BEGIN
	IF EXISTS (SELECT * FROM CTBH WHERE MaDBH = @MaDBH AND MaSP = @MaSP)
		RAISERROR(N'Sản phẩm này đã có trong đơn bán hàng', 16, 1)
	ELSE
		INSERT INTO CTBH(MaDBH, MaSP, SLB, DGB)
		VALUES (@MaDBH, @MaSP, @SLB, @DGB)
END
GO
CREATE OR ALTER PROC CTBH_Sua
	@MaDBHCu char(9),	-- khoa cu: biet dong nao can sua
	@MaSPCu char(9),
	@MaDBH char(9),
	@MaSP char(9),
	@SLB tinyint,
	@DGB money
AS
BEGIN
	IF (@MaDBH = @MaDBHCu AND @MaSP = @MaSPCu)
		OR NOT EXISTS (SELECT * FROM CTBH WHERE MaDBH = @MaDBH AND MaSP = @MaSP)
		UPDATE CTBH
		SET MaDBH = @MaDBH, MaSP = @MaSP, SLB = @SLB, DGB = @DGB
		WHERE MaDBH = @MaDBHCu AND MaSP = @MaSPCu
	ELSE
		RAISERROR(N'Sản phẩm này đã có trong đơn bán hàng', 16, 1)
END
GO
CREATE OR ALTER PROC CTBH_Xoa
	@MaDBH char(9),
	@MaSP char(9)
AS
	DELETE CTBH
	WHERE MaDBH = @MaDBH AND MaSP = @MaSP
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