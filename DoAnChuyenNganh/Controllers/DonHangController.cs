
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

[Authorize(Roles = "KhachHang")]
public class DonHangController : Controller
{
    private readonly CuaHangDbContext _csdl;
    private readonly DonHangService _dichVuDonHang;
    public DonHangController(CuaHangDbContext csdl, DonHangService dichVuDonHang) { _csdl = csdl; _dichVuDonHang = dichVuDonHang; }

    public IActionResult DanhSach()
    {
        var ds = _csdl.DonHang.Where(d => d.MaTK == User.MaTK()).OrderByDescending(d => d.NgayDat).ToList();
        return View(ds);
    }

    public IActionResult ChiTiet(int id)
    {
        var don = _csdl.DonHang.Include(d => d.ChiTietDonHang).ThenInclude(c => c.SanPham)
            .Include(d => d.LichSus)
            .FirstOrDefault(d => d.MaDH == id && d.MaTK == User.MaTK());
        if (don == null) return NotFound();
        return View(don);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Huy(int id, string? lyDo)
    {
        var don = _csdl.DonHang.FirstOrDefault(d => d.MaDH == id && d.MaTK == User.MaTK());
        if (don == null) return NotFound();
        var loi = _dichVuDonHang.Huy(don, lyDo, laAdmin: false);
        if (loi != null) TempData["Loi"] = loi;
        else TempData["ThanhCong"] = "Đã hủy đơn hàng.";
        return RedirectToAction("ChiTiet", new { id });
    }
}