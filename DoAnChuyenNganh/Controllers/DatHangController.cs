using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

[Authorize(Roles = "KhachHang")]
public class DatHangController : Controller
{
    private readonly CuaHangDbContext _csdl;
    private readonly GioHangService _gioHang;
    private readonly DonHangService _dichVuDonHang;

    public DatHangController(CuaHangDbContext csdl, GioHangService gio, DonHangService dichVuDonHang)
    {
        _csdl = csdl; _gioHang = gio; _dichVuDonHang = dichVuDonHang;
    }

    private void DienDuLieuHienThi(DatHangVM duLieu)
    {
        duLieu.GioHang = _gioHang.LayGioHangDaChon();      
        duLieu.PhiGiaoHang = DonHangService.PhiGiaoHang;
        duLieu.GioNhanSomNhat = DonHangService.LamTron30Phut(DateTime.Now.AddHours(DonHangService.SoGioToiThieu)).ToString("yyyy-MM-ddTHH:mm");
        duLieu.GioNhanMuonNhat = DateTime.Now.AddDays(DonHangService.SoNgayToiDa).ToString("yyyy-MM-ddTHH:mm");
    }

    [HttpGet]
    public IActionResult NhapThongTin()
    {
        var gio = _gioHang.LayGioHangDaChon();
        if (gio.Count == 0)
        {
            TempData["Loi"] = "Vui lòng tick chọn ít nhất một bánh trong giỏ để đặt hàng.";
            return RedirectToAction("DanhSach", "GioHang");
        }
        var tk = _csdl.TaiKhoan.Find(User.MaTK());
        var duLieu = new DatHangVM
        {
            HoTenNhan = tk?.HoTen ?? "",
            SdtNhan = tk?.SoDienThoai ?? "",
            DiaChiNhan = tk?.DiaChi ?? ""
        };
        DienDuLieuHienThi(duLieu);
        return View(duLieu);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult XacNhanDatHang(DatHangVM duLieu)
    {
        var gio = _gioHang.LayGioHangDaChon();
        if (gio.Count == 0)
        {
            TempData["Loi"] = "Vui lòng tick chọn ít nhất một bánh trong giỏ để đặt hàng.";
            return RedirectToAction("DanhSach", "GioHang");
        }
        DienDuLieuHienThi(duLieu);
        if (!ModelState.IsValid) return View("NhapThongTin", duLieu);

        var kq = _dichVuDonHang.DatHang(User.MaTK(), duLieu, gio);
        if (kq.DanhSachLoi.Count > 0)
        {
            duLieu.DanhSachLoi = kq.DanhSachLoi;
            return View("NhapThongTin", duLieu);
        }
        _gioHang.XoaDaChon();  
        return RedirectToAction("ThanhCong", new { id = kq.DonDaTao!.MaDH });
    }

    public IActionResult ThanhCong(int id)
    {
        var don = _csdl.DonHang.Include(d => d.ChiTietDonHang).ThenInclude(c => c.SanPham)
            .FirstOrDefault(d => d.MaDH == id && d.MaTK == User.MaTK());
        if (don == null) return NotFound();
        return View(don);
    }
}