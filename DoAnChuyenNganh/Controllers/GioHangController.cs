using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

[Authorize(Roles = "KhachHang")]
public class GioHangController : Controller
{
    private readonly CuaHangDbContext _csdl;
    private readonly GioHangService _gioHang;
    public GioHangController(CuaHangDbContext csdl, GioHangService gio) { _csdl = csdl; _gioHang = gio; }

    public IActionResult DanhSach()
    {
        ViewBag.BoChon = _gioHang.LayBoChon();      
        return View(_gioHang.LayGioHang());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Them(int maSP, int soLuong = 1)
    {
        var sp = _csdl.SanPham.Include(s => s.DanhMuc).FirstOrDefault(s => s.MaSP == maSP);
        if (sp == null || sp.TrangThai != "DangKinhDoanh" || sp.DanhMuc.TrangThai != "HienThi")
        {
            TempData["Loi"] = "Sản phẩm không còn bán.";
            return RedirectToAction("DanhSach", "TrangChu");
        }
        if (soLuong < 1) soLuong = 1;
        var gio = _gioHang.LayGioHang();
        var dong = gio.FirstOrDefault(c => c.MaSP == maSP);
        if (dong == null)
        {
            gio.Add(new MucGioHang { MaSP = sp.MaSP, TenSP = sp.TenSP, HinhAnh = sp.HinhAnh, DonGia = sp.GiaBan, SoLuong = Math.Min(soLuong, 50) });
        }
        else
        {
            dong.SoLuong = Math.Min(dong.SoLuong + soLuong, 50);
            dong.DonGia = sp.GiaBan;
        }
        _gioHang.Luu(gio);
        TempData["ThanhCong"] = $"Đã thêm \"{sp.TenSP}\" vào giỏ hàng.";
        return RedirectToAction("DanhSach");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult CapNhat(List<MucGioHang> cacMuc, List<int>? chon, bool chuyenSangDatHang = false)
    {
        cacMuc ??= new List<MucGioHang>();
        chon ??= new List<int>();
        var gio = _gioHang.LayGioHang();
        foreach (var dong in gio)
        {
            var daGui = cacMuc.FirstOrDefault(i => i.MaSP == dong.MaSP);
            if (daGui == null) continue;
            dong.SoLuong = Math.Clamp(daGui.SoLuong, 1, 50);
            var lc = daGui.LoiChuc?.Trim();
            if (!string.IsNullOrEmpty(lc) && lc.Length > 200) lc = lc.Substring(0, 200);
            dong.LoiChuc = string.IsNullOrEmpty(lc) ? null : lc;
        }
        _gioHang.Luu(gio);
        _gioHang.LuuLuaChon(chon, gio);

        if (chuyenSangDatHang)
        {
            if (!gio.Any(c => chon.Contains(c.MaSP)))
            {
                TempData["Loi"] = "Vui lòng tick chọn ít nhất một bánh để đặt hàng.";
                return RedirectToAction("DanhSach");
            }
            return RedirectToAction("NhapThongTin", "DatHang");
        }
        TempData["ThanhCong"] = "Đã cập nhật giỏ hàng.";
        return RedirectToAction("DanhSach");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Xoa(int maSP)
    {
        var gio = _gioHang.LayGioHang();
        gio.RemoveAll(c => c.MaSP == maSP);
        _gioHang.Luu(gio);
        return RedirectToAction("DanhSach");
    }
}