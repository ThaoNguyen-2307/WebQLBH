using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.EntityFrameworkCore;
using WebQLBH.Models;

namespace WebQLBH.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DonViTinh>().ToTable("DonViTinh");
            modelBuilder.Entity<NhomSP>().ToTable("NhomSP");
            modelBuilder.Entity<LoaiSP>().ToTable("LoaiSP");
            modelBuilder.Entity<SP>().ToTable("SP");
            modelBuilder.Entity<Tinh>().ToTable("Tinh");
            modelBuilder.Entity<XaPhuong>().ToTable("XaPhuong");
            modelBuilder.Entity<PhongBan>().ToTable("PhongBan");
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
            modelBuilder.Entity<Quyen>().ToTable("Quyen");
            modelBuilder.Entity<PhanQuyen>().ToTable("PhanQuyen");
            modelBuilder.Entity<NhaCC>().ToTable("NhaCC");
            modelBuilder.Entity<DonMH>().ToTable("DonMH");
            modelBuilder.Entity<CTMH>().ToTable("CTMH");
            modelBuilder.Entity<KhachHang>().ToTable("KhachHang");
            modelBuilder.Entity<DonBH>().ToTable("DonBH");
            modelBuilder.Entity<CTBH>().ToTable("CTBH");
        }

        // I. Đơn vị tính
        public DbSet<DonViTinh> DonViTinhs { get; set; }

        public List<DonViTinh> DonViTinh_DS()
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_DS").ToList();
        }

        public List<DonViTinh> DonViTinh_CT(byte? madvt)
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_CT @MaDVT = {0}", madvt).ToList();
        }

        public int DonViTinh_Them(DonViTinh donvitinh)
        {
            var pTenDVT = new SqlParameter("@TenDVT", System.Data.SqlDbType.NVarChar, 50)
            {
                Value = (object?)donvitinh.TenDVT ?? DBNull.Value
            };

            return Database.ExecuteSqlRaw("EXEC DonViTinh_Them @TenDVT", pTenDVT);
        }

        public int DonViTinh_Sua(DonViTinh donvitinh)
        {
            return Database.ExecuteSqlRaw("EXEC DonViTinh_Sua @MaDVT = {0}, @TenDVT = {1}", donvitinh.MaDVT, donvitinh.TenDVT);
        }

        public int DonViTinh_Xoa(byte? madvt)
        {
            return Database.ExecuteSqlRaw("EXEC DonViTinh_Xoa @MaDVT = {0}", madvt);
        }

        // ----------------------------------------------------------------------------------------------------
        // II. Nhóm Sản Phẩm
        public DbSet<WebQLBH.Models.NhomSP> NhomSPs { get; set; }

        public List<NhomSP> NhomSP_DS()
        {
            return NhomSPs.FromSqlRaw("EXEC NhomSP_DS").ToList();
        }

        public int NhomSP_Them(NhomSP nhomSP)
        {
            return Database.ExecuteSqlRaw("EXEC NhomSP_Them @TenNSP = {0}", nhomSP.TenNSP);
        }

        public int NhomSP_Sua(NhomSP nhomSP)
        {
            return Database.ExecuteSqlRaw("EXEC NhomSP_Sua @MaNSP = {0}, @TenNSP = {1}", nhomSP.MaNSP, nhomSP.TenNSP);
        }

        public int NhomSP_Xoa(byte? maNSP)
        {
            return Database.ExecuteSqlRaw("EXEC NhomSP_Xoa @MaNSP = {0}", maNSP);
        }

        // =====================================================================
        // III. Loại Sản Phẩm
        // =====================================================================
        public DbSet<LoaiSP> LoaiSPs { get; set; }

        public List<LoaiSP> LoaiSP_DS()
        {
            List<LoaiSP> ds = LoaiSPs.FromSqlRaw("EXEC LoaiSP_DS").ToList();
            foreach (var item in ds)
            {
                item.NhomSP = NhomSP_CT(item.MaNSP);
            }
            return ds;
        }

        public NhomSP? NhomSP_CT(byte? id)
        {
            if (id == null) return null;
            return NhomSPs.FromSqlRaw("EXEC NhomSP_CT @MaNSP = {0}", id).AsEnumerable().FirstOrDefault();
        }

        // Đã sửa lại tham số thành short MaLSP để khớp mẫu bài thực hành của giáo viên
        public LoaiSP? LoaiSP_CT(short MaLSP)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", MaLSP)
            };
            var loaiSP = LoaiSPs.FromSqlRaw("EXEC LoaiSP_CT @MaLSP", p).ToList().FirstOrDefault();
            if (loaiSP != null)
            {
                loaiSP.NhomSP = NhomSP_CT(loaiSP.MaNSP);
            }
            return loaiSP;
        }

        public int LoaiSP_Them(LoaiSP loaiSP)
        {
            return Database.ExecuteSqlRaw("EXEC LoaiSP_Them @TenLSP = {0}, @MaNSP = {1}",
                loaiSP.TenLSP, loaiSP.MaNSP);
        }

        public int LoaiSP_Sua(LoaiSP loaiSP)
        {
            return Database.ExecuteSqlRaw("EXEC LoaiSP_Sua @MaLSP = {0}, @TenLSP = {1}, @MaNSP = {2}",
                loaiSP.MaLSP, loaiSP.TenLSP, loaiSP.MaNSP);
        }

        public int LoaiSP_Xoa(short id)
        {
            return Database.ExecuteSqlRaw("EXEC LoaiSP_Xoa @MaLSP = {0}", id);
        }

        // ==========================================
        // IV. Sản Phẩm
        // ==========================================
        public DbSet<SP> SP { get; set; }

        public List<SP> SP_DS()
        {
            List<SP> ds = SP.FromSqlRaw("EXEC SP_DS").ToList();
            foreach (var item in ds)
            {
                item.LoaiSP = LoaiSP_CT(item.MaLSP);
                item.DonViTinh = DonViTinh_CT(item.MaDVT)?.FirstOrDefault();
            }
            return ds;
        }

        public SP? SP_CT(string? id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var sp = SP.FromSqlRaw("EXEC SP_CT @MaSP = {0}", id.Trim()).AsEnumerable().FirstOrDefault();
            if (sp != null)
            {
                sp.LoaiSP = LoaiSP_CT(sp.MaLSP);
                sp.DonViTinh = DonViTinh_CT(sp.MaDVT)?.FirstOrDefault();
            }
            return sp;
        }

        public int SP_Them(SP sp)
        {
            var pMaSP = new Microsoft.Data.SqlClient.SqlParameter("@MaSP", System.Data.SqlDbType.Char, 9) { Value = (object?)sp.MaSP?.Trim() ?? DBNull.Value };
            var pTenSP = new Microsoft.Data.SqlClient.SqlParameter("@TenSP", System.Data.SqlDbType.NVarChar, 50) { Value = (object?)sp.TenSanPham ?? DBNull.Value };
            var pDonGia = new Microsoft.Data.SqlClient.SqlParameter("@DonGia", System.Data.SqlDbType.Money) { Value = sp.DonGia };
            var pAnhSP = new Microsoft.Data.SqlClient.SqlParameter("@AnhSP", System.Data.SqlDbType.NVarChar, -1) { Value = (object?)sp.AnhSP ?? DBNull.Value };
            var pMoTaTT = new Microsoft.Data.SqlClient.SqlParameter("@MoTaTT", System.Data.SqlDbType.NText) { Value = (object?)sp.MoTaTT ?? DBNull.Value };
            var pThongTinCT = new Microsoft.Data.SqlClient.SqlParameter("@ThongTinCT", System.Data.SqlDbType.NText) { Value = (object?)sp.ThongTinCT ?? DBNull.Value };
            var pMaLSP = new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", System.Data.SqlDbType.SmallInt) { Value = sp.MaLSP };
            var pMaDVT = new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", System.Data.SqlDbType.TinyInt) { Value = sp.MaDVT };

            return Database.ExecuteSqlRaw(
                "EXEC SP_Them @MaSP, @TenSP, @DonGia, @AnhSP, @MoTaTT, @ThongTinCT, @MaLSP, @MaDVT",
                pMaSP, pTenSP, pDonGia, pAnhSP, pMoTaTT, pThongTinCT, pMaLSP, pMaDVT
            );
        }

        public int SP_Sua(SP sp)
        {
            var pMaSP = new Microsoft.Data.SqlClient.SqlParameter("@MaSP", System.Data.SqlDbType.Char, 9) { Value = (object?)sp.MaSP?.Trim() ?? DBNull.Value };
            var pTenSP = new Microsoft.Data.SqlClient.SqlParameter("@TenSP", System.Data.SqlDbType.NVarChar, 50) { Value = (object?)sp.TenSanPham ?? DBNull.Value };
            var pDonGia = new Microsoft.Data.SqlClient.SqlParameter("@DonGia", System.Data.SqlDbType.Money) { Value = sp.DonGia };
            var pAnhSP = new Microsoft.Data.SqlClient.SqlParameter("@AnhSP", System.Data.SqlDbType.NVarChar, -1) { Value = (object?)sp.AnhSP ?? DBNull.Value };
            var pMoTaTT = new Microsoft.Data.SqlClient.SqlParameter("@MoTaTT", System.Data.SqlDbType.NText) { Value = (object?)sp.MoTaTT ?? DBNull.Value };
            var pThongTinCT = new Microsoft.Data.SqlClient.SqlParameter("@ThongTinCT", System.Data.SqlDbType.NText) { Value = (object?)sp.ThongTinCT ?? DBNull.Value };
            var pMaLSP = new Microsoft.Data.SqlClient.SqlParameter("@MaLSP", System.Data.SqlDbType.SmallInt) { Value = sp.MaLSP };
            var pMaDVT = new Microsoft.Data.SqlClient.SqlParameter("@MaDVT", System.Data.SqlDbType.TinyInt) { Value = sp.MaDVT };

            return Database.ExecuteSqlRaw(
                "EXEC SP_Sua @MaSP, @TenSP, @DonGia, @AnhSP, @MoTaTT, @ThongTinCT, @MaLSP, @MaDVT",
                pMaSP, pTenSP, pDonGia, pAnhSP, pMoTaTT, pThongTinCT, pMaLSP, pMaDVT
            );
        }

        public int SP_Xoa(string? id)
        {
            if (string.IsNullOrEmpty(id)) return 0;
            return Database.ExecuteSqlRaw("EXEC SP_Xoa @MaSP = {0}", id.Trim());
        }

        // ==========================================
        // V. Tinh
        //5.Lap trinh cac ham thao tac tren bang Tinh
        public DbSet<Tinh> Tinhs { get; set; }
        public List<Tinh> Tinh_DS()
        {
            var ds = Tinhs.FromSqlRaw("EXEC Tinh_DS").ToList();
            return ds;
        }
        public Tinh? Tinh_CT(string MaTinh)
        {
            var p = new[]
            {
                new SqlParameter("@MaTinh", MaTinh)
            };
            var obj = Tinhs.FromSqlRaw("EXEC Tinh_CT @MaTinh", p).ToList().FirstOrDefault();
            return obj;
        }
        public int Tinh_Them(Tinh tinh)
        {
            var p = new[]
            {
                new SqlParameter("@TenTinh", (object?)tinh.TenTinh ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC Tinh_Them @TenTinh", p);
        }
        public int Tinh_Sua(Tinh tinh)
        {
            var p = new[]
            {
                new SqlParameter("@MaTinh", (object?)tinh.MaTinh ?? DBNull.Value),
                new SqlParameter("@TenTinh", (object?)tinh.TenTinh ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC Tinh_Sua @MaTinh, @TenTinh", p);
        }
        public int Tinh_Xoa(string MaTinh)
        {
            var p = new[]
            {
                new SqlParameter("@MaTinh", MaTinh)
            };
            return Database.ExecuteSqlRaw("EXEC Tinh_Xoa @MaTinh", p);
        }
        //6.Lap trinh cac ham thao tac tren bang XaPhuong
        public DbSet<XaPhuong> XaPhuongs { get; set; }
        public List<XaPhuong> XaPhuong_DS()
        {
            var ds = XaPhuongs.FromSqlRaw("EXEC XaPhuong_DS").ToList();
            var tinh = Tinh_DS().ToDictionary(x => x.MaTinh.Trim());   // nạp danh sách tỉnh 1 lần, không truy vấn lại cho từng dòng
            foreach (var item in ds)
            {
                item.Tinh = tinh.TryGetValue(item.MaTinh.Trim(), out var t) ? t : null!;
            }
            return ds;
        }
        public XaPhuong? XaPhuong_CT(string MaXP)
        {
            var p = new[]
            {
                new SqlParameter("@MaXP", MaXP)
            };
            var obj = XaPhuongs.FromSqlRaw("EXEC XaPhuong_CT @MaXP", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.Tinh = Tinh_CT(obj.MaTinh);
            }
            return obj;
        }
        public int XaPhuong_Them(XaPhuong xaphuong)
        {
            var p = new[]
            {
                new SqlParameter("@TenXP", (object?)xaphuong.TenXP ?? DBNull.Value),
                new SqlParameter("@MaTinh", (object?)xaphuong.MaTinh ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC XaPhuong_Them @TenXP, @MaTinh", p);
        }
        public int XaPhuong_Sua(XaPhuong xaphuong)
        {
            var p = new[]
            {
                new SqlParameter("@MaXP", (object?)xaphuong.MaXP ?? DBNull.Value),
                new SqlParameter("@TenXP", (object?)xaphuong.TenXP ?? DBNull.Value),
                new SqlParameter("@MaTinh", (object?)xaphuong.MaTinh ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC XaPhuong_Sua @MaXP, @TenXP, @MaTinh", p);
        }
        public int XaPhuong_Xoa(string MaXP)
        {
            var p = new[]
            {
                new SqlParameter("@MaXP", MaXP)
            };
            return Database.ExecuteSqlRaw("EXEC XaPhuong_Xoa @MaXP", p);
        }
        //7.Lap trinh cac ham thao tac tren bang PhongBan
        public DbSet<PhongBan> PhongBans { get; set; }
        public List<PhongBan> PhongBan_DS()
        {
            var ds = PhongBans.FromSqlRaw("EXEC PhongBan_DS").ToList();
            return ds;
        }
        public PhongBan? PhongBan_CT(byte MaPB)
        {
            var p = new[]
            {
                new SqlParameter("@MaPB", MaPB)
            };
            var obj = PhongBans.FromSqlRaw("EXEC PhongBan_CT @MaPB", p).ToList().FirstOrDefault();
            return obj;
        }
        public int PhongBan_Them(PhongBan phongban)
        {
            var p = new[]
            {
                new SqlParameter("@TenPB", (object?)phongban.TenPB ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC PhongBan_Them @TenPB", p);
        }
        public int PhongBan_Sua(PhongBan phongban)
        {
            var p = new[]
            {
                new SqlParameter("@MaPB", phongban.MaPB),
                new SqlParameter("@TenPB", (object?)phongban.TenPB ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC PhongBan_Sua @MaPB, @TenPB", p);
        }
        public int PhongBan_Xoa(byte MaPB)
        {
            var p = new[]
            {
                new SqlParameter("@MaPB", MaPB)
            };
            return Database.ExecuteSqlRaw("EXEC PhongBan_Xoa @MaPB", p);
        }
        //8.Lap trinh cac ham thao tac tren bang NhanVien
        public DbSet<NhanVien> NhanViens { get; set; }
        public List<NhanVien> NhanVien_DS()
        {
            var ds = NhanViens.FromSqlRaw("EXEC NhanVien_DS").ToList();
            foreach (var item in ds)
            {
                item.PhongBan = PhongBan_CT(item.MaPB);
            }
            return ds;
        }
        public NhanVien? NhanVien_CT(byte MaNV)
        {
            var p = new[]
            {
                new SqlParameter("@MaNV", MaNV)
            };
            var obj = NhanViens.FromSqlRaw("EXEC NhanVien_CT @MaNV", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.PhongBan = PhongBan_CT(obj.MaPB);
            }
            return obj;
        }
        public int NhanVien_Them(NhanVien nhanvien)
        {
            var p = new[]
            {
                new SqlParameter("@HoNV", (object?)nhanvien.HoNV ?? DBNull.Value),
                new SqlParameter("@TenNV", (object?)nhanvien.TenNV ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)nhanvien.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nhanvien.Email ?? DBNull.Value),
                new SqlParameter("@TenDN", (object?)nhanvien.TenDN ?? DBNull.Value),
                new SqlParameter("@AnhNV", (object?)nhanvien.AnhNV ?? DBNull.Value),
                new SqlParameter("@MaPB", nhanvien.MaPB)
            };
            // Không có mật khẩu: procedure tự đặt mật khẩu mặc định = tên đăng nhập
            return Database.ExecuteSqlRaw("EXEC NhanVien_Them @HoNV, @TenNV, @DienThoai, @Email, @TenDN, @AnhNV, @MaPB", p);
        }
        public int NhanVien_Sua(NhanVien nhanvien)
        {
            var p = new[]
            {
                new SqlParameter("@MaNV", nhanvien.MaNV),
                new SqlParameter("@HoNV", (object?)nhanvien.HoNV ?? DBNull.Value),
                new SqlParameter("@TenNV", (object?)nhanvien.TenNV ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)nhanvien.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nhanvien.Email ?? DBNull.Value),
                new SqlParameter("@TenDN", (object?)nhanvien.TenDN ?? DBNull.Value),
                new SqlParameter("@MatKhau", (object?)nhanvien.MatKhau ?? DBNull.Value),
                new SqlParameter("@AnhNV", (object?)nhanvien.AnhNV ?? DBNull.Value),
                new SqlParameter("@MaPB", nhanvien.MaPB)
            };
            return Database.ExecuteSqlRaw("EXEC NhanVien_Sua @MaNV, @HoNV, @TenNV, @DienThoai, @Email, @TenDN, @MatKhau, @AnhNV, @MaPB", p);
        }
        public int NhanVien_Xoa(byte MaNV)
        {
            var p = new[]
            {
                new SqlParameter("@MaNV", MaNV)
            };
            return Database.ExecuteSqlRaw("EXEC NhanVien_Xoa @MaNV", p);
        }

        // ===== Đăng nhập / phiên làm việc của nhân viên =====
        public byte NhanVien_DangNhap(string TenDN, string MatKhau) //Trả về Mã nhân viên nếu đăng nhập thành công, sai thì trả về 0
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_DangNhap";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhau", MatKhau));
            Database.OpenConnection();
            try
            {
                using var reader = cmd.ExecuteReader();
                if (reader.Read())//Nếu có dữ liệu để đọc
                {
                    return byte.Parse(reader["MaNV"].ToString()!);
                }
                return 0;
            }
            finally
            {
                Database.CloseConnection();
            }
        }
        // Thông tin nhân viên + có phải quản trị không. Trả về null nếu nhân viên không còn tồn tại.
        public PhienNV? NhanVien_PhienLamViec(byte MaNV)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_PhienLamViec";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNV", MaNV));
            Database.OpenConnection();
            try
            {
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                return new PhienNV
                {
                    MaNV = MaNV,
                    HoTen = (reader["HoTen"]?.ToString() ?? "").Trim(),
                    TenDN = (reader["TenDN"]?.ToString() ?? "").Trim(),
                    LaQuanTri = Convert.ToBoolean(reader["LaQuanTri"])
                };
            }
            finally
            {
                Database.CloseConnection();
            }
        }
        public int NhanVien_DemQuanTri()
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_DemQuanTri";
            cmd.CommandType = CommandType.StoredProcedure;
            Database.OpenConnection();
            try
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            finally
            {
                Database.CloseConnection();
            }
        }
        public int NhanVien_DoiMatKhau(string TenDN, string MatKhauCu, string MatKhauMoi)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_DoiMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            cmd.Parameters.Add(new SqlParameter("@MatKhauCu", MatKhauCu));
            cmd.Parameters.Add(new SqlParameter("@MatKhauMoi", MatKhauMoi));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }
        public int NhanVien_ResetMatKhau(string TenDN)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhanVien_ResetMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDN", TenDN));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        //9.Lap trinh cac ham thao tac tren bang Quyen
        public DbSet<Quyen> Quyens { get; set; }
        public List<Quyen> Quyen_DS()
        {
            var ds = Quyens.FromSqlRaw("EXEC Quyen_DS").ToList();
            return ds;
        }
        public Quyen? Quyen_CT(byte MaQuyen)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", MaQuyen)
            };
            var obj = Quyens.FromSqlRaw("EXEC Quyen_CT @MaQuyen", p).ToList().FirstOrDefault();
            return obj;
        }
        public int Quyen_Them(Quyen quyen)
        {
            var p = new[]
            {
                new SqlParameter("@TenQuyen", (object?)quyen.TenQuyen ?? DBNull.Value),
                new SqlParameter("@MoTa", (object?)quyen.MoTa ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC Quyen_Them @TenQuyen, @MoTa", p);
        }
        public int Quyen_Sua(Quyen quyen)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", quyen.MaQuyen),
                new SqlParameter("@TenQuyen", (object?)quyen.TenQuyen ?? DBNull.Value),
                new SqlParameter("@MoTa", (object?)quyen.MoTa ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC Quyen_Sua @MaQuyen, @TenQuyen, @MoTa", p);
        }
        public int Quyen_Xoa(byte MaQuyen)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", MaQuyen)
            };
            return Database.ExecuteSqlRaw("EXEC Quyen_Xoa @MaQuyen", p);
        }
        //10.Lap trinh cac ham thao tac tren bang PhanQuyen
        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public List<PhanQuyen> PhanQuyen_DS()
        {
            var ds = PhanQuyens.FromSqlRaw("EXEC PhanQuyen_DS").ToList();
            foreach (var item in ds)
            {
                item.Quyen = Quyen_CT(item.MaQuyen);
                item.NhanVien = NhanVien_CT(item.MaNV);
            }
            return ds;
        }
        public PhanQuyen? PhanQuyen_CT(byte MaQuyen, byte MaNV)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", MaQuyen),
                new SqlParameter("@MaNV", MaNV)
            };
            var obj = PhanQuyens.FromSqlRaw("EXEC PhanQuyen_CT @MaQuyen, @MaNV", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.Quyen = Quyen_CT(obj.MaQuyen);
                obj.NhanVien = NhanVien_CT(obj.MaNV);
            }
            return obj;
        }
        public int PhanQuyen_Them(PhanQuyen phanquyen)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", phanquyen.MaQuyen),
                new SqlParameter("@MaNV", phanquyen.MaNV)
            };
            return Database.ExecuteSqlRaw("EXEC PhanQuyen_Them @MaQuyen, @MaNV", p);
        }
        public int PhanQuyen_Sua(byte MaQuyenCu, byte MaNVCu, PhanQuyen phanquyen)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyenCu", MaQuyenCu),
                new SqlParameter("@MaNVCu", MaNVCu),
                new SqlParameter("@MaQuyen", phanquyen.MaQuyen),
                new SqlParameter("@MaNV", phanquyen.MaNV)
            };
            return Database.ExecuteSqlRaw("EXEC PhanQuyen_Sua @MaQuyenCu, @MaNVCu, @MaQuyen, @MaNV", p);
        }
        public int PhanQuyen_Xoa(byte MaQuyen, byte MaNV)
        {
            var p = new[]
            {
                new SqlParameter("@MaQuyen", MaQuyen),
                new SqlParameter("@MaNV", MaNV)
            };
            return Database.ExecuteSqlRaw("EXEC PhanQuyen_Xoa @MaQuyen, @MaNV", p);
        }
        //11.Lap trinh cac ham thao tac tren bang NhaCC
        public DbSet<NhaCC> NhaCCs { get; set; }
        public List<NhaCC> NhaCC_DS()
        {
            var ds = NhaCCs.FromSqlRaw("EXEC NhaCC_DS").ToList();
            foreach (var item in ds)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return ds;
        }
        public NhaCC? NhaCC_CT(short MaNCC)
        {
            var p = new[]
            {
                new SqlParameter("@MaNCC", MaNCC)
            };
            var obj = NhaCCs.FromSqlRaw("EXEC NhaCC_CT @MaNCC", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.XaPhuong = XaPhuong_CT(obj.MaXP);
            }
            return obj;
        }
        public int NhaCC_Them(NhaCC nhacc)
        {
            var p = new[]
            {
                new SqlParameter("@TenNCC", (object?)nhacc.TenNCC ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)nhacc.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nhacc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)nhacc.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)nhacc.MaXP ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC NhaCC_Them @TenNCC, @DienThoai, @Email, @DiaChi, @MaXP", p);
        }
        public int NhaCC_Sua(NhaCC nhacc)
        {
            var p = new[]
            {
                new SqlParameter("@MaNCC", nhacc.MaNCC),
                new SqlParameter("@TenNCC", (object?)nhacc.TenNCC ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)nhacc.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)nhacc.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)nhacc.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)nhacc.MaXP ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC NhaCC_Sua @MaNCC, @TenNCC, @DienThoai, @Email, @DiaChi, @MaXP", p);
        }
        public int NhaCC_Xoa(short MaNCC)
        {
            var p = new[]
            {
                new SqlParameter("@MaNCC", MaNCC)
            };
            return Database.ExecuteSqlRaw("EXEC NhaCC_Xoa @MaNCC", p);
        }
        //12.Lap trinh cac ham thao tac tren bang DonMH
        public DbSet<DonMH> DonMHs { get; set; }
        public List<DonMH> DonMH_DS()
        {
            var ds = DonMHs.FromSqlRaw("EXEC DonMH_DS").ToList();
            foreach (var item in ds)
            {
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.NhaCC = NhaCC_CT(item.MaNCC);
            }
            return ds;
        }
        public DonMH? DonMH_CT(string MaDMH)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", MaDMH)
            };
            var obj = DonMHs.FromSqlRaw("EXEC DonMH_CT @MaDMH", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.NhanVien = NhanVien_CT(obj.MaNV);
                obj.NhaCC = NhaCC_CT(obj.MaNCC);
            }
            return obj;
        }
        public int DonMH_Them(DonMH donmh)
        {
            var p = new[]
            {
                new SqlParameter("@NgayDat", donmh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)donmh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@MaNV", donmh.MaNV),
                new SqlParameter("@MaNCC", donmh.MaNCC)
            };
            return Database.ExecuteSqlRaw("EXEC DonMH_Them @NgayDat, @NgayGiao, @MaNV, @MaNCC", p);
        }
        public int DonMH_Sua(DonMH donmh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", (object?)donmh.MaDMH ?? DBNull.Value),
                new SqlParameter("@NgayDat", donmh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)donmh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@MaNV", donmh.MaNV),
                new SqlParameter("@MaNCC", donmh.MaNCC)
            };
            return Database.ExecuteSqlRaw("EXEC DonMH_Sua @MaDMH, @NgayDat, @NgayGiao, @MaNV, @MaNCC", p);
        }
        public int DonMH_Xoa(string MaDMH)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", MaDMH)
            };
            return Database.ExecuteSqlRaw("EXEC DonMH_Xoa @MaDMH", p);
        }

        //13.Lap trinh cac ham thao tac tren bang CTMH
        public DbSet<CTMH> CTMHs { get; set; }
        public List<CTMH> CTMH_DS()
        {
            var ds = CTMHs.FromSqlRaw("EXEC CTMH_DS").ToList();
            foreach (var item in ds)
            {
                item.DonMH = DonMH_CT(item.MaDMH);
                item.SP = SP_CT(item.MaSP);
            }
            return ds;
        }
        public CTMH? CTMH_CT(string MaDMH, string MaSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", MaDMH),
                new SqlParameter("@MaSP", MaSP)
            };
            var obj = CTMHs.FromSqlRaw("EXEC CTMH_CT @MaDMH, @MaSP", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.DonMH = DonMH_CT(obj.MaDMH);
                obj.SP = SP_CT(obj.MaSP);
            }
            return obj;
        }
        public int CTMH_Them(CTMH ctmh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", (object?)ctmh.MaDMH ?? DBNull.Value),
                new SqlParameter("@MaSP", (object?)ctmh.MaSP ?? DBNull.Value),
                new SqlParameter("@SLM", ctmh.SLM),
                new SqlParameter("@DGM", ctmh.DGM)
            };
            return Database.ExecuteSqlRaw("EXEC CTMH_Them @MaDMH, @MaSP, @SLM, @DGM", p);
        }
        public int CTMH_Sua(string MaDMHCu, string MaSPCu, CTMH ctmh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMHCu", MaDMHCu),
                new SqlParameter("@MaSPCu", MaSPCu),
                new SqlParameter("@MaDMH", (object?)ctmh.MaDMH ?? DBNull.Value),
                new SqlParameter("@MaSP", (object?)ctmh.MaSP ?? DBNull.Value),
                new SqlParameter("@SLM", ctmh.SLM),
                new SqlParameter("@DGM", ctmh.DGM)
            };
            return Database.ExecuteSqlRaw("EXEC CTMH_Sua @MaDMHCu, @MaSPCu, @MaDMH, @MaSP, @SLM, @DGM", p);
        }
        public int CTMH_Xoa(string MaDMH, string MaSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaDMH", MaDMH),
                new SqlParameter("@MaSP", MaSP)
            };
            return Database.ExecuteSqlRaw("EXEC CTMH_Xoa @MaDMH, @MaSP", p);
        }
        //14.Lap trinh cac ham thao tac tren bang KhachHang
        public DbSet<KhachHang> KhachHangs { get; set; }
        public List<KhachHang> KhachHang_DS()
        {
            var ds = KhachHangs.FromSqlRaw("EXEC KhachHang_DS").ToList();
            foreach (var item in ds)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
            }
            return ds;
        }
        public KhachHang? KhachHang_CT(short MaKH)
        {
            var p = new[]
            {
                new SqlParameter("@MaKH", MaKH)
            };
            var obj = KhachHangs.FromSqlRaw("EXEC KhachHang_CT @MaKH", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.XaPhuong = XaPhuong_CT(obj.MaXP);
            }
            return obj;
        }
        public int KhachHang_Them(KhachHang khachhang)
        {
            var p = new[]
            {
                new SqlParameter("@HoKH", (object?)khachhang.HoKH ?? DBNull.Value),
                new SqlParameter("@TenKH", (object?)khachhang.TenKH ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)khachhang.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)khachhang.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)khachhang.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)khachhang.MaXP ?? DBNull.Value),
                new SqlParameter("@TenDN", (object?)khachhang.TenDN ?? DBNull.Value),
                new SqlParameter("@MatKhau", (object?)khachhang.MatKhau ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC KhachHang_Them @HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN, @MatKhau", p);
        }
        public int KhachHang_Sua(KhachHang khachhang)
        {
            var p = new[]
            {
                new SqlParameter("@MaKH", khachhang.MaKH),
                new SqlParameter("@HoKH", (object?)khachhang.HoKH ?? DBNull.Value),
                new SqlParameter("@TenKH", (object?)khachhang.TenKH ?? DBNull.Value),
                new SqlParameter("@DienThoai", (object?)khachhang.DienThoai ?? DBNull.Value),
                new SqlParameter("@Email", (object?)khachhang.Email ?? DBNull.Value),
                new SqlParameter("@DiaChi", (object?)khachhang.DiaChi ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)khachhang.MaXP ?? DBNull.Value),
                new SqlParameter("@TenDN", (object?)khachhang.TenDN ?? DBNull.Value),
                new SqlParameter("@MatKhau", (object?)khachhang.MatKhau ?? DBNull.Value)
            };
            return Database.ExecuteSqlRaw("EXEC KhachHang_Sua @MaKH, @HoKH, @TenKH, @DienThoai, @Email, @DiaChi, @MaXP, @TenDN, @MatKhau", p);
        }
        // Khách tự đổi mật khẩu: trả về 0 nếu mật khẩu cũ sai
        public int KhachHang_DoiMatKhau(short MaKH, string MatKhauCu, string MatKhauMoi)
        {
            var p = new[]
            {
                new SqlParameter("@MaKH", MaKH),
                new SqlParameter("@MatKhauCu", SqlDbType.NVarChar, 50) { Value = MatKhauCu },
                new SqlParameter("@MatKhauMoi", SqlDbType.NVarChar, 50) { Value = MatKhauMoi }
            };
            return Database.ExecuteSqlRaw("EXEC KhachHang_DoiMatKhau @MaKH, @MatKhauCu, @MatKhauMoi", p);
        }

        public int KhachHang_Xoa(short MaKH)
        {
            var p = new[]
            {
                new SqlParameter("@MaKH", MaKH)
            };
            return Database.ExecuteSqlRaw("EXEC KhachHang_Xoa @MaKH", p);
        }

        //15.Lap trinh cac ham thao tac tren bang DonBH
        public DbSet<DonBH> DonBHs { get; set; }
        public List<DonBH> DonBH_DS()
        {
            var ds = DonBHs.FromSqlRaw("EXEC DonBH_DS").ToList();
            GanTrangThaiHuy(ds);
            foreach (var item in ds)
            {
                item.XaPhuong = XaPhuong_CT(item.MaXP);
                item.NhanVien = NhanVien_CT(item.MaNV);
                item.KhachHang = KhachHang_CT(item.MaKH);
            }
            return ds;
        }

        // ---- Hủy đơn: lưu trong bảng riêng DonBH_Huy (tự tạo nếu chưa có), không sửa bảng DonBH ----
        private static bool _bangHuyDaCo;
        private static readonly object _khoaBangHuy = new();
        private void DamBaoBangHuy()
        {
            if (_bangHuyDaCo) return;
            lock (_khoaBangHuy)
            {
                if (_bangHuyDaCo) return;
                Database.ExecuteSqlRaw(@"IF OBJECT_ID(N'dbo.DonBH_Huy', N'U') IS NULL
CREATE TABLE dbo.DonBH_Huy (
    MaDBH   char(9)  NOT NULL CONSTRAINT PK_DonBH_Huy PRIMARY KEY,
    NgayHuy datetime NOT NULL CONSTRAINT DF_DonBH_Huy_NgayHuy DEFAULT (GETDATE())
)");
                _bangHuyDaCo = true;
            }
        }

        // Gán ngày hủy (nếu có) cho các đơn trong danh sách
        public void GanTrangThaiHuy(IEnumerable<DonBH> ds)
        {
            var list = ds.ToList();
            if (list.Count == 0) return;
            DamBaoBangHuy();
            var huy = Database.SqlQueryRaw<DonBHHuyRow>("SELECT MaDBH, NgayHuy FROM dbo.DonBH_Huy").ToList()
                .ToDictionary(x => x.MaDBH.Trim(), x => x.NgayHuy);
            foreach (var d in list)
                d.NgayHuy = huy.TryGetValue((d.MaDBH ?? "").Trim(), out var n) ? n : null;
        }

        // Khách hủy đơn: chỉ hủy được đơn của chính khách và còn đang xử lý (chưa có ngày giao). Trả về số dòng hủy được (0 = không hủy được).
        public int DonBH_Huy(string maDBH, short maKH)
        {
            DamBaoBangHuy();
            var p = new[]
            {
                new SqlParameter("@ma", SqlDbType.Char, 9) { Value = (maDBH ?? "").Trim() },
                new SqlParameter("@kh", SqlDbType.SmallInt) { Value = maKH }
            };
            return Database.ExecuteSqlRaw(@"INSERT INTO dbo.DonBH_Huy (MaDBH, NgayHuy)
SELECT d.MaDBH, GETDATE() FROM dbo.DonBH d
WHERE d.MaDBH = @ma AND d.MaKH = @kh AND d.NgayGiao IS NULL
  AND NOT EXISTS (SELECT 1 FROM dbo.DonBH_Huy h WHERE h.MaDBH = d.MaDBH)", p);
        }

        public DonBH? DonBH_CT(string MaDBH)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBH", MaDBH)
            };
            var obj = DonBHs.FromSqlRaw("EXEC DonBH_CT @MaDBH", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                DamBaoBangHuy();
                var h = Database.SqlQueryRaw<DonBHHuyRow>("SELECT MaDBH, NgayHuy FROM dbo.DonBH_Huy WHERE MaDBH = @ma",
                    new SqlParameter("@ma", SqlDbType.Char, 9) { Value = (obj.MaDBH ?? "").Trim() }).ToList().FirstOrDefault();
                obj.NgayHuy = h?.NgayHuy;
                obj.XaPhuong = XaPhuong_CT(obj.MaXP);
                obj.NhanVien = NhanVien_CT(obj.MaNV);
                obj.KhachHang = KhachHang_CT(obj.MaKH);
            }
            return obj;
        }
        public int DonBH_Them(DonBH donbh)
        {
            var p = new[]
            {
                new SqlParameter("@NgayDat", donbh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)donbh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@DCGH", (object?)donbh.DCGH ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)donbh.MaXP ?? DBNull.Value),
                new SqlParameter("@MaNV", donbh.MaNV),
                new SqlParameter("@MaKH", donbh.MaKH)
            };
            return Database.ExecuteSqlRaw("EXEC DonBH_Them @NgayDat, @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH", p);
        }
        public int DonBH_Sua(DonBH donbh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBH", (object?)donbh.MaDBH ?? DBNull.Value),
                new SqlParameter("@NgayDat", donbh.NgayDat),
                new SqlParameter("@NgayGiao", (object?)donbh.NgayGiao ?? DBNull.Value),
                new SqlParameter("@DCGH", (object?)donbh.DCGH ?? DBNull.Value),
                new SqlParameter("@MaXP", (object?)donbh.MaXP ?? DBNull.Value),
                new SqlParameter("@MaNV", donbh.MaNV),
                new SqlParameter("@MaKH", donbh.MaKH)
            };
            return Database.ExecuteSqlRaw("EXEC DonBH_Sua @MaDBH, @NgayDat, @NgayGiao, @DCGH, @MaXP, @MaNV, @MaKH", p);
        }
        // Đánh dấu đã xử lý = ghi ngày giao là hôm nay (chỉ khi đơn chưa có ngày giao)
        public int DonBH_DanhDauDaXuLy(string MaDBH)
        {
            var p = new[] { new SqlParameter("@MaDBH", SqlDbType.Char, 9) { Value = MaDBH } };
            return Database.ExecuteSqlRaw("EXEC DonBH_DanhDauDaXuLy @MaDBH", p);
        }

        // Đơn đang vận chuyển -> ghi ngày giao là bây giờ = đã giao
        public int DonBH_DanhDauDaGiao(string MaDBH)
        {
            var p = new[] { new SqlParameter("@MaDBH", SqlDbType.Char, 9) { Value = MaDBH } };
            return Database.ExecuteSqlRaw("EXEC DonBH_DanhDauDaGiao @MaDBH", p);
        }

        public int DonBH_Xoa(string MaDBH)
        {
            DamBaoBangHuy();
            // Cùng một giao dịch: nếu xóa đơn thất bại (vướng khóa ngoại) thì dấu "đã hủy" cũng được hoàn lại, không bị mất
            using var gd = Database.BeginTransaction();
            Database.ExecuteSqlRaw("DELETE FROM dbo.DonBH_Huy WHERE MaDBH = @ma",
                new SqlParameter("@ma", SqlDbType.Char, 9) { Value = (MaDBH ?? "").Trim() });
            var p = new[]
            {
                new SqlParameter("@MaDBH", MaDBH)
            };
            var kq = Database.ExecuteSqlRaw("EXEC DonBH_Xoa @MaDBH", p);
            gd.Commit();
            return kq;
        }
        //16.Lap trinh cac ham thao tac tren bang CTBH
        public DbSet<CTBH> CTBHs { get; set; }
        public List<CTBH> CTBH_DS()
        {
            var ds = CTBHs.FromSqlRaw("EXEC CTBH_DS").ToList();
            foreach (var item in ds)
            {
                item.DonBH = DonBH_CT(item.MaDBH);
                item.SP = SP_CT(item.MaSP);
            }
            return ds;
        }
        public CTBH? CTBH_CT(string MaDBH, string MaSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBH", MaDBH),
                new SqlParameter("@MaSP", MaSP)
            };
            var obj = CTBHs.FromSqlRaw("EXEC CTBH_CT @MaDBH, @MaSP", p).ToList().FirstOrDefault();
            if (obj != null)
            {
                obj.DonBH = DonBH_CT(obj.MaDBH);
                obj.SP = SP_CT(obj.MaSP);
            }
            return obj;
        }
        public int CTBH_Them(CTBH ctbh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBH", (object?)ctbh.MaDBH ?? DBNull.Value),
                new SqlParameter("@MaSP", (object?)ctbh.MaSP ?? DBNull.Value),
                new SqlParameter("@SLB", ctbh.SLB),
                new SqlParameter("@DGB", ctbh.DGB)
            };
            return Database.ExecuteSqlRaw("EXEC CTBH_Them @MaDBH, @MaSP, @SLB, @DGB", p);
        }
        public int CTBH_Sua(string MaDBHCu, string MaSPCu, CTBH ctbh)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBHCu", MaDBHCu),
                new SqlParameter("@MaSPCu", MaSPCu),
                new SqlParameter("@MaDBH", (object?)ctbh.MaDBH ?? DBNull.Value),
                new SqlParameter("@MaSP", (object?)ctbh.MaSP ?? DBNull.Value),
                new SqlParameter("@SLB", ctbh.SLB),
                new SqlParameter("@DGB", ctbh.DGB)
            };
            return Database.ExecuteSqlRaw("EXEC CTBH_Sua @MaDBHCu, @MaSPCu, @MaDBH, @MaSP, @SLB, @DGB", p);
        }
        public int CTBH_Xoa(string MaDBH, string MaSP)
        {
            var p = new[]
            {
                new SqlParameter("@MaDBH", MaDBH),
                new SqlParameter("@MaSP", MaSP)
            };
            return Database.ExecuteSqlRaw("EXEC CTBH_Xoa @MaDBH, @MaSP", p);
        }
    }
}