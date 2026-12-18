using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DoAnChuyenNganh.Models;

public class DangNhapVM
{
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string MatKhau { get; set; } = "";
    public string? DuongDanQuayLai { get; set; }
}

public class DangKyVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên"), StringLength(100)]
    public string HoTen { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và có 10–11 chữ số")]
    public string SoDienThoai { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập email"), EmailAddress(ErrorMessage = "Email không hợp lệ"), StringLength(100)]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu"), MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string MatKhau { get; set; } = "";
    [Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string XacNhanMatKhau { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ"), StringLength(255)]
    public string DiaChi { get; set; } = "";
}

public class ThongTinCaNhanVM
{
    public string HoTen { get; set; } = "";
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và có 10–11 chữ số")]
    public string SoDienThoai { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ"), StringLength(255)]
    public string DiaChi { get; set; } = "";
}

public class DoiMatKhauVM
{
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu cũ")]
    public string MatKhauCu { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới"), MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    public string MatKhauMoi { get; set; } = "";
    [Compare("MatKhauMoi", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    public string XacNhan { get; set; } = "";
}

public class MucGioHang
{
    public int MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public string? HinhAnh { get; set; }
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; } = 1;
    public string? LoiChuc { get; set; }
    public decimal ThanhTien => DonGia * SoLuong;
}

public class DatHangVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận"), StringLength(100)]
    public string HoTenNhan { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại người nhận")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng 0 và có 10–11 chữ số")]
    public string SdtNhan { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận hàng"), StringLength(255)]
    public string DiaChiNhan { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng chọn thời gian nhận bánh")]
    public DateTime? ThoiGianNhan { get; set; }
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    public string PhuongThucThanhToan { get; set; } = "TienMatKhiNhan";

    public List<MucGioHang> GioHang { get; set; } = new();
    public List<string> DanhSachLoi { get; set; } = new();
    public decimal PhiGiaoHang { get; set; }
    public decimal TamTinh => GioHang.Sum(c => c.ThanhTien);
    public string GioNhanSomNhat { get; set; } = "";
    public string GioNhanMuonNhat { get; set; } = "";
}

public class SanPhamFormVM
{
    public int MaSP { get; set; }
    [Required(ErrorMessage = "Vui lòng nhập tên bánh"), StringLength(150)]
    public string TenSP { get; set; } = "";
    [Required(ErrorMessage = "Vui lòng chọn danh mục")]
    public int MaDM { get; set; }
    [Range(1, 100000000, ErrorMessage = "Giá bán phải lớn hơn 0")]
    public decimal GiaBan { get; set; }
    public string? MoTa { get; set; }
    [StringLength(500, ErrorMessage = "Cách bảo quản tối đa 500 ký tự")]
    public string? CachBaoQuan { get; set; }
    public string TrangThai { get; set; } = "DangKinhDoanh";
    public string? HinhAnhHienTai { get; set; }
    public IFormFile? HinhAnhFile { get; set; }
}

public class TongQuanVM
{
    public int ChoXacNhan { get; set; }
    public int DangLamBanh { get; set; }
    public int CanGiaoHomNay { get; set; }
    public decimal DoanhThuThang { get; set; }
    public List<DonHang> DonMoiNhat { get; set; } = new();
}

public class DongBaoCao
{
    public string Nhan { get; set; } = "";
    public int SoDon { get; set; }
    public decimal TienBanh { get; set; }
    public decimal PhiGiao { get; set; }
    public decimal Tong => TienBanh + PhiGiao;
}

public class BaoCaoVM
{
    public string CheDo { get; set; } = "range";
    public DateTime Tu { get; set; }
    public DateTime Den { get; set; }
    public int Thang { get; set; }
    public int Nam { get; set; }
    public string TieuDe { get; set; } = "";
    public List<DongBaoCao> CacDong { get; set; } = new();
    public List<DonHang> ChuaThuTien { get; set; } = new();
    public decimal TongTienBanh => CacDong.Sum(r => r.TienBanh);
    public decimal TongPhiGiao => CacDong.Sum(r => r.PhiGiao);
    public decimal TongDoanhThu => TongTienBanh + TongPhiGiao;
}

public class ChiTietKhachHangVM
{
    public TaiKhoan KhachHang { get; set; } = null!;
    public List<DonHang> DonHang { get; set; } = new();
    public int SoDon => DonHang.Count;
    public int SoDonHuy => DonHang.Count(d => d.TrangThaiDH == "DaHuy");
}

public class LoiVM
{
    public string? MaYeuCau { get; set; }
    public bool HienMaYeuCau => !string.IsNullOrEmpty(MaYeuCau);
}