using System.Globalization;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Services;

public class KetQuaDatHang
{
    public List<string> DanhSachLoi { get; set; } = new();
    public DonHang? DonDaTao { get; set; }
}

public class DonHangService
{
    public static decimal PhiGiaoHang { get; private set; } = 20000;
    public static TimeSpan GioMoCua { get; private set; } = TimeSpan.FromHours(8);
    public static TimeSpan GioDongCua { get; private set; } = TimeSpan.FromHours(21);
    public static int SoGioToiThieu { get; private set; } = 4;
    public static int SoNgayToiDa { get; private set; } = 30;
    public static int BuocPhut { get; private set; } = 30;

    public static readonly string[] LuongTrangThai = { "ChoXacNhan", "DangLamBanh", "DangGiaoHang", "HoanThanh" };

    private static DateTime _lanNapCuoi = DateTime.MinValue;
    private static readonly object _khoaNap = new();

    private readonly CuaHangDbContext _csdl;
    private readonly IHttpContextAccessor _httpCtx;

    public DonHangService(CuaHangDbContext csdl, IHttpContextAccessor http)
    {
        _csdl = csdl;
        _httpCtx = http;
        NapCauHinh();
    }

    private void NapCauHinh()
    {
        lock (_khoaNap)
        {
            if ((DateTime.Now - _lanNapCuoi).TotalSeconds < 60) return;
            try
            {
                var ds = _csdl.CauHinh.AsNoTracking().ToDictionary(c => c.Khoa, c => c.GiaTri);
                if (ds.TryGetValue("PhiGiaoHang", out var a) && decimal.TryParse(a, NumberStyles.Number, CultureInfo.InvariantCulture, out var phi) && phi >= 0) PhiGiaoHang = phi;
                if (ds.TryGetValue("GioMoCua", out var b) && TimeSpan.TryParse(b, CultureInfo.InvariantCulture, out var mo)) GioMoCua = mo;
                if (ds.TryGetValue("GioDongCua", out var c2) && TimeSpan.TryParse(c2, CultureInfo.InvariantCulture, out var dong)) GioDongCua = dong;
                if (ds.TryGetValue("SoGioToiThieu", out var d) && int.TryParse(d, out var gio) && gio >= 0) SoGioToiThieu = gio;
                if (ds.TryGetValue("SoNgayToiDa", out var e) && int.TryParse(e, out var ngay) && ngay >= 1) SoNgayToiDa = ngay;
                if (ds.TryGetValue("BuocPhut", out var f) && int.TryParse(f, out var buoc) && buoc >= 1 && buoc <= 60) BuocPhut = buoc;
            }
            catch {  }
            _lanNapCuoi = DateTime.Now;
        }
    }

    public static void LamMoiCauHinh()
    {
        lock (_khoaNap) { _lanNapCuoi = DateTime.MinValue; }
    }

    private int? NguoiThaoTac()
    {
        var u = _httpCtx.HttpContext?.User;
        if (u?.Identity?.IsAuthenticated != true) return null;
        var id = u.MaTK();
        return id > 0 ? id : null;
    }

    private void GhiLichSu(DonHang don, string? cu, string moi, string? ghiChu = null)
    {
        _csdl.LichSuTrangThaiDon.Add(new LichSuTrangThaiDon
        {
            DonHang = don,
            TrangThaiCu = cu,
            TrangThaiMoi = moi,
            MaTK_ThucHien = NguoiThaoTac(),
            ThoiGian = DateTime.Now,
            GhiChu = ghiChu
        });
    }

    private void GhiGiaoDich(DonHang don, string loai, string? ghiChu = null)
    {
        _csdl.GiaoDichThanhToan.Add(new GiaoDichThanhToan
        {
            DonHang = don,
            LoaiGiaoDich = loai,                       
            PhuongThuc = don.PhuongThucThanhToan,
            SoTien = don.TongTien,
            MaTK_XacNhan = NguoiThaoTac(),
            ThoiGian = DateTime.Now,
            GhiChu = ghiChu
        });
    }

    public static DateTime LamTron30Phut(DateTime d)
    {
        var ticks = TimeSpan.FromMinutes(BuocPhut).Ticks;
        return new DateTime(((d.Ticks + ticks - 1) / ticks) * ticks, d.Kind);
    }

    
    public static List<string> KiemTraThoiGianNhan(DateTime gioNhan, DateTime bayGio)
    {
        var dsLoi = new List<string>();
        if (gioNhan <= bayGio)
            dsLoi.Add("Thời gian nhận bánh không được ở quá khứ.");
        else if (gioNhan < bayGio.AddHours(SoGioToiThieu))
            dsLoi.Add($"Thời gian nhận bánh phải cách thời điểm đặt tối thiểu {SoGioToiThieu} giờ.");
        if (gioNhan > bayGio.AddDays(SoNgayToiDa))
            dsLoi.Add($"Thời gian nhận bánh không được vượt quá {SoNgayToiDa} ngày kể từ ngày đặt.");
        var gioTrongNgay = gioNhan.TimeOfDay;
        if (gioTrongNgay < GioMoCua || gioTrongNgay > GioDongCua)
            dsLoi.Add($"Thời gian nhận bánh phải nằm trong giờ mở cửa ({GioMoCua:hh\\:mm} – {GioDongCua:hh\\:mm}).");
        if (((int)gioTrongNgay.TotalMinutes) % BuocPhut != 0 || gioNhan.Second != 0)
            dsLoi.Add($"Thời gian nhận bánh phải chọn theo bước {BuocPhut} phút.");
        return dsLoi;
    }

    public KetQuaDatHang DatHang(int maTK, DatHangVM duLieu, List<MucGioHang> gio)
    {
        var kq = new KetQuaDatHang();
        var bayGio = DateTime.Now;
        var gioNhan = duLieu.ThoiGianNhan ?? DateTime.MinValue;

        kq.DanhSachLoi.AddRange(KiemTraThoiGianNhan(gioNhan, bayGio));

        var tk = _csdl.TaiKhoan.Find(maTK);
        if (tk == null || tk.TrangThai != "HoatDong" || tk.VaiTro != "KhachHang")
            kq.DanhSachLoi.Add("Tài khoản không hợp lệ hoặc đã bị khóa.");
        if (duLieu.PhuongThucThanhToan != "TienMatKhiNhan" && duLieu.PhuongThucThanhToan != "ChuyenKhoan")
            kq.DanhSachLoi.Add("Phương thức thanh toán không hợp lệ.");
        if (gio.Count == 0)
            kq.DanhSachLoi.Add("Giỏ hàng đang trống.");

        var dsMa = gio.Select(c => c.MaSP).Distinct().ToList();
        var dsSanPham = _csdl.SanPham.Include(s => s.DanhMuc).Where(s => dsMa.Contains(s.MaSP)).ToList();
        foreach (var c in gio)
        {
            var sp = dsSanPham.FirstOrDefault(s => s.MaSP == c.MaSP);
            if (sp == null || sp.TrangThai != "DangKinhDoanh" || sp.DanhMuc.TrangThai != "HienThi")
                kq.DanhSachLoi.Add($"Sản phẩm \"{c.TenSP}\" hiện không còn bán, vui lòng xóa khỏi giỏ hàng.");
            if (c.SoLuong < 1 || c.SoLuong > 50)
                kq.DanhSachLoi.Add($"Số lượng của \"{c.TenSP}\" phải từ 1 đến 50.");
            if (c.LoiChuc != null && c.LoiChuc.Length > 200)
                kq.DanhSachLoi.Add($"Lời chúc của \"{c.TenSP}\" tối đa 200 ký tự.");
        }
        if (kq.DanhSachLoi.Count > 0) return kq;

        var don = new DonHang
        {
            MaTK = maTK,
            NgayDat = bayGio,
            ThoiGianNhan = gioNhan,
            HoTenNhan = duLieu.HoTenNhan.Trim(),
            SdtNhan = duLieu.SdtNhan.Trim(),
            DiaChiNhan = duLieu.DiaChiNhan.Trim(),
            PhuongThucThanhToan = duLieu.PhuongThucThanhToan,
            TrangThaiThanhToan = "ChuaThanhToan",
            TrangThaiDH = "ChoXacNhan",
            PhiGiaoHang = PhiGiaoHang
        };
        decimal tong = 0;
        foreach (var c in gio)
        {
            var sp = dsSanPham.First(s => s.MaSP == c.MaSP);
            don.ChiTietDonHang.Add(new ChiTietDonHang
            {
                MaSP = sp.MaSP,
                SoLuong = c.SoLuong,
                DonGia = sp.GiaBan,
                LoiChuc = string.IsNullOrWhiteSpace(c.LoiChuc) ? null : c.LoiChuc.Trim()
            });
            tong += sp.GiaBan * c.SoLuong;
        }
        don.TongTien = tong + PhiGiaoHang;
        _csdl.DonHang.Add(don);
        GhiLichSu(don, null, "ChoXacNhan", "Khách vừa đặt đơn");   
        _csdl.SaveChanges();
        kq.DonDaTao = don;
        return kq;
    }

    public string? ChuyenTrangThaiKeTiep(DonHang o)
    {
        var i = Array.IndexOf(LuongTrangThai, o.TrangThaiDH);
        if (i < 0 || i >= LuongTrangThai.Length - 1)
            return "Đơn hàng đã ở trạng thái cuối, không thể chuyển tiếp.";
        var cu = o.TrangThaiDH;
        o.TrangThaiDH = LuongTrangThai[i + 1];
        if (o.TrangThaiDH == "HoanThanh") o.NgayHoanThanh = DateTime.Now;
        GhiLichSu(o, cu, o.TrangThaiDH);                         
        _csdl.SaveChanges();
        return null;
    }

    public string? Huy(DonHang o, string? lyDo, bool laAdmin)
    {
        if (string.IsNullOrWhiteSpace(lyDo)) return "Vui lòng nhập lý do hủy đơn.";
        if (lyDo.Trim().Length > 255) return "Lý do hủy tối đa 255 ký tự.";
        if (o.TrangThaiDH == "DaHuy") return "Đơn hàng đã bị hủy trước đó.";
        if (o.TrangThaiDH == "HoanThanh") return "Không thể hủy đơn đã hoàn thành.";
        if (!laAdmin && o.TrangThaiDH != "ChoXacNhan")
            return "Bạn chỉ được hủy đơn khi đơn đang ở trạng thái Chờ xác nhận.";
        var cu = o.TrangThaiDH;
        o.TrangThaiDH = "DaHuy";
        o.LyDoHuy = lyDo.Trim();
        GhiLichSu(o, cu, "DaHuy", (laAdmin ? "Admin hủy: " : "Khách hủy: ") + o.LyDoHuy);  
        if (o.TrangThaiThanhToan == "DaThanhToan")
        {
            o.TrangThaiThanhToan = "DaHoanTien";
            GhiGiaoDich(o, "HoanTien", "Hoàn tiền do hủy đơn");                            
        }
        _csdl.SaveChanges();
        return null;
    }

    public string? CapNhatThanhToan(DonHang o, string hanhDong)
    {
        if (hanhDong == "thu")
        {
            if (o.TrangThaiDH == "DaHuy") return "Đơn đã hủy, không thể xác nhận thanh toán.";
            if (o.TrangThaiThanhToan != "ChuaThanhToan") return "Đơn này không ở trạng thái Chưa thanh toán.";
            o.TrangThaiThanhToan = "DaThanhToan";
            GhiGiaoDich(o, "Thu");                                                           
        }
        else if (hanhDong == "hoantien")
        {
            if (o.TrangThaiDH != "DaHuy") return "Chỉ hoàn tiền cho đơn đã hủy.";
            if (o.TrangThaiThanhToan != "DaThanhToan") return "Đơn này chưa thanh toán nên không cần hoàn tiền.";
            o.TrangThaiThanhToan = "DaHoanTien";
            GhiGiaoDich(o, "HoanTien");                                                      
        }
        else return "Thao tác không hợp lệ.";
        _csdl.SaveChanges();
        return null;
    }
}