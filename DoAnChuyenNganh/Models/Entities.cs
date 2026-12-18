using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DoAnChuyenNganh.Models;
[Table("TAIKHOAN")]
public class TaiKhoan
{
    [Key] public int MaTK { get; set; }
    public string Email { get; set; } = "";
    public string MatKhau { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string SoDienThoai { get; set; } = "";
    public string? DiaChi { get; set; }
    public string VaiTro { get; set; } = "KhachHang";
    public string TrangThai { get; set; } = "HoatDong";
    public string? LyDoKhoa { get; set; }
    public DateTime? NgayKhoa { get; set; }
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}

[Table("DANHMUC")]
public class DanhMuc
{
    [Key] public int MaDM { get; set; }
    public string TenDM { get; set; } = "";
    public string TrangThai { get; set; } = "HienThi";
    public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}

[Table("SANPHAM")]
public class SanPham
{
    [Key] public int MaSP { get; set; }
    public int MaDM { get; set; }
    public string TenSP { get; set; } = "";
    public string? HinhAnh { get; set; }
    public string? MoTa { get; set; }
    public string? CachBaoQuan { get; set; }         
    [Column(TypeName = "decimal(18,0)")] public decimal GiaBan { get; set; }
    public string TrangThai { get; set; } = "DangKinhDoanh";
    [ForeignKey("MaDM")] public DanhMuc DanhMuc { get; set; } = null!;
}

[Table("DONHANG")]
public class DonHang
{
    [Key] public int MaDH { get; set; }
    public int MaTK { get; set; }
    public DateTime NgayDat { get; set; } = DateTime.Now;
    public DateTime ThoiGianNhan { get; set; }
    public DateTime? NgayHoanThanh { get; set; }
    public string HoTenNhan { get; set; } = "";
    public string SdtNhan { get; set; } = "";
    public string DiaChiNhan { get; set; } = "";
    public string PhuongThucThanhToan { get; set; } = "TienMatKhiNhan";
    public string TrangThaiThanhToan { get; set; } = "ChuaThanhToan";
    [Column(TypeName = "decimal(18,0)")] public decimal PhiGiaoHang { get; set; }
    [Column(TypeName = "decimal(18,0)")] public decimal TongTien { get; set; }
    public string TrangThaiDH { get; set; } = "ChoXacNhan";
    public string? LyDoHuy { get; set; }
    [ForeignKey("MaTK")] public TaiKhoan TaiKhoan { get; set; } = null!;
    public ICollection<ChiTietDonHang> ChiTietDonHang { get; set; } = new List<ChiTietDonHang>();
    public ICollection<LichSuTrangThaiDon> LichSus { get; set; } = new List<LichSuTrangThaiDon>();
    public ICollection<GiaoDichThanhToan> GiaoDichs { get; set; } = new List<GiaoDichThanhToan>();
}

[Table("CHITIETDONHANG")]
public class ChiTietDonHang
{
    [Key] public int MaCT { get; set; }
    public int MaDH { get; set; }
    public int MaSP { get; set; }
    public int SoLuong { get; set; }
    [Column(TypeName = "decimal(18,0)")] public decimal DonGia { get; set; }
    public string? LoiChuc { get; set; }
    [ForeignKey("MaDH")] public DonHang DonHang { get; set; } = null!;
    [ForeignKey("MaSP")] public SanPham SanPham { get; set; } = null!;
}


[Table("GIOHANG")]
public class GioHangLuuTru
{
    [Key] public int MaGH { get; set; }
    public int MaTK { get; set; }
    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    public ICollection<ChiTietGioHangLuuTru> ChiTiets { get; set; } = new List<ChiTietGioHangLuuTru>();
}

[Table("CHITIETGIOHANG")]
public class ChiTietGioHangLuuTru
{
    [Key] public int MaCTGH { get; set; }
    public int MaGH { get; set; }
    public int MaSP { get; set; }
    public int SoLuong { get; set; }
    public string? LoiChuc { get; set; }
    public DateTime NgayThem { get; set; } = DateTime.Now;
    [ForeignKey("MaGH")] public GioHangLuuTru GioHang { get; set; } = null!;
}

[Table("LICHSU_TRANGTHAI_DON")]
public class LichSuTrangThaiDon
{
    [Key] public int MaLS { get; set; }
    public int MaDH { get; set; }
    public string? TrangThaiCu { get; set; }
    public string TrangThaiMoi { get; set; } = "";
    public int? MaTK_ThucHien { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string? GhiChu { get; set; }
    [ForeignKey("MaDH")] public DonHang DonHang { get; set; } = null!;
}

[Table("GIAODICH_THANHTOAN")]
public class GiaoDichThanhToan
{
    [Key] public int MaGD { get; set; }
    public int MaDH { get; set; }
    public string LoaiGiaoDich { get; set; } = "Thu";          
    public string PhuongThuc { get; set; } = "TienMatKhiNhan";
    [Column(TypeName = "decimal(18,0)")] public decimal SoTien { get; set; }
    public int? MaTK_XacNhan { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;
    public string? GhiChu { get; set; }
    [ForeignKey("MaDH")] public DonHang DonHang { get; set; } = null!;
}

[Table("CAUHINH")]
public class CauHinh
{
    [Key] public string Khoa { get; set; } = "";
    public string GiaTri { get; set; } = "";
    public string? MoTa { get; set; }
    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
}

[Table("NHATKY_HETHONG")]
public class NhatKyHeThong
{
    [Key] public int MaNK { get; set; }
    public int? MaTK { get; set; }
    public string HanhDong { get; set; } = "";
    public string BangTacDong { get; set; } = "";
    public int? MaDoiTuong { get; set; }
    public string? NoiDung { get; set; }
    public DateTime ThoiGian { get; set; } = DateTime.Now;


    public static NhatKyHeThong Tao(int maTK, string hanhDong, string bang, int? maDoiTuong, string? noiDung)
    {
        if (noiDung != null && noiDung.Length > 500) noiDung = noiDung.Substring(0, 500);
        return new NhatKyHeThong
        {
            MaTK = maTK > 0 ? maTK : null,
            HanhDong = hanhDong,
            BangTacDong = bang,
            MaDoiTuong = maDoiTuong,
            NoiDung = noiDung,
            ThoiGian = DateTime.Now
        };
    }
}

[Table("DANHGIA")]
public class DanhGia
{
    [Key] public int MaDG { get; set; }
    public int MaSP { get; set; }
    public int MaTK { get; set; }
    public int MaDH { get; set; }
    public int SoSao { get; set; }
    public string? NoiDung { get; set; }
    public DateTime NgayDanhGia { get; set; } = DateTime.Now;
    public string TrangThai { get; set; } = "HienThi";      
    public string? PhanHoiAdmin { get; set; }
    public DateTime? NgayPhanHoi { get; set; }
    [ForeignKey("MaSP")] public SanPham SanPham { get; set; } = null!;
    [ForeignKey("MaTK")] public TaiKhoan TaiKhoan { get; set; } = null!;
}