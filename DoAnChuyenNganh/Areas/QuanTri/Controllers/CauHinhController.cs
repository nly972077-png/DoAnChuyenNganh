using System.Globalization;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class CauHinhController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public CauHinhController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach() => View(_csdl.CauHinh.OrderBy(c => c.Khoa).ToList());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Luu(string khoa, string giaTri)
    {
        var ch = _csdl.CauHinh.Find(khoa);
        if (ch == null) return NotFound();
        giaTri = (giaTri ?? "").Trim();

        var loi = KiemTra(khoa, giaTri);
        if (loi != null) { TempData["Loi"] = loi; return RedirectToAction("DanhSach"); }

        var cu = ch.GiaTri;
        ch.GiaTri = giaTri;
        ch.NgayCapNhat = DateTime.Now;
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "DoiCauHinh", "CAUHINH", null, $"{khoa}: {cu} -> {giaTri}"));
        _csdl.SaveChanges();
        DonHangService.LamMoiCauHinh(); 
        TempData["ThanhCong"] = $"Đã cập nhật \"{khoa}\".";
        return RedirectToAction("DanhSach");
    }
    private string? KiemTra(string khoa, string v)
    {
        switch (khoa)
        {
            case "PhiGiaoHang":
                if (!decimal.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var phi) || phi > 1_000_000)
                    return "Phí giao hàng chỉ nhập chữ số (không dấu chấm, dấu phẩy), từ 0 đến 1.000.000.";
                return null;
            case "GioMoCua":
            case "GioDongCua":
                if (!TimeSpan.TryParseExact(v, @"hh\:mm", CultureInfo.InvariantCulture, out var gio))
                    return "Giờ phải theo dạng HH:mm, ví dụ 08:00 hoặc 21:00.";
                var khoaKia = khoa == "GioMoCua" ? "GioDongCua" : "GioMoCua";
                var giaTriKia = _csdl.CauHinh.Find(khoaKia)?.GiaTri;
                if (giaTriKia != null && TimeSpan.TryParseExact(giaTriKia, @"hh\:mm", CultureInfo.InvariantCulture, out var gioKia))
                {
                    var mo = khoa == "GioMoCua" ? gio : gioKia;
                    var dong = khoa == "GioMoCua" ? gioKia : gio;
                    if (mo >= dong) return "Giờ mở cửa phải sớm hơn giờ đóng cửa.";
                }
                return null;
            case "SoGioToiThieu":
                return int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var g) && g <= 72 ? null : "Số giờ tối thiểu là số nguyên từ 0 đến 72.";
            case "SoNgayToiDa":
                return int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n >= 1 && n <= 365 ? null : "Số ngày tối đa là số nguyên từ 1 đến 365.";
            case "BuocPhut":
                return v is "5" or "10" or "15" or "20" or "30" or "60" ? null : "Bước nhảy chỉ nhận 5, 10, 15, 20, 30 hoặc 60 phút.";
            default:
                return "Tham số không được phép sửa.";
        }
    }
}