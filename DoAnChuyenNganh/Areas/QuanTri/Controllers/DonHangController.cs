using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class DonHangController : Controller
{
    private readonly CuaHangDbContext _csdl;
    private readonly DonHangService _dichVuDonHang;
    public DonHangController(CuaHangDbContext csdl, DonHangService dichVuDonHang) { _csdl = csdl; _dichVuDonHang = dichVuDonHang; }

    public IActionResult DanhSach(string? tuKhoa, string? trangThai, DateTime? tuNgay, DateTime? denNgay, string sapXep = "moi")
    {
        IQueryable<DonHang> truyVan = _csdl.DonHang;
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tuKhoaDaCat = tuKhoa.Trim();
            if (int.TryParse(tuKhoaDaCat, out var maDon)) truyVan = truyVan.Where(d => d.MaDH == maDon || d.SdtNhan.Contains(tuKhoaDaCat));
            else truyVan = truyVan.Where(d => d.SdtNhan.Contains(tuKhoaDaCat));
        }
        if (!string.IsNullOrEmpty(trangThai)) truyVan = truyVan.Where(d => d.TrangThaiDH == trangThai);
        if (tuNgay.HasValue) truyVan = truyVan.Where(d => d.NgayDat >= tuNgay.Value.Date);
        if (denNgay.HasValue) truyVan = truyVan.Where(d => d.NgayDat < denNgay.Value.Date.AddDays(1));
        truyVan = sapXep == "giao" ? truyVan.OrderBy(d => d.ThoiGianNhan) : truyVan.OrderByDescending(d => d.NgayDat);

        ViewBag.TuKhoa = tuKhoa; ViewBag.TrangThai = trangThai; ViewBag.SapXep = sapXep;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd"); ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
        return View(truyVan.Take(300).ToList());
    }

    public IActionResult ChiTiet(int id)
    {
        var o = _csdl.DonHang.Include(d => d.TaiKhoan).Include(d => d.ChiTietDonHang).ThenInclude(c => c.SanPham)
             .Include(d => d.LichSus).Include(d => d.GiaoDichs)
             .FirstOrDefault(d => d.MaDH == id);
        if (o == null) return NotFound();
        return View(o);
    }

    private IActionResult QuayLai(int id, string? loi, string okMsg)
    {
        if (loi != null) TempData["Loi"] = loi; else TempData["ThanhCong"] = okMsg;
        return RedirectToAction("ChiTiet", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ChuyenBuocTiep(int id)
    {
        var o = _csdl.DonHang.Find(id);
        if (o == null) return NotFound();
        return QuayLai(id, _dichVuDonHang.ChuyenTrangThaiKeTiep(o), "Đã chuyển sang trạng thái kế tiếp.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Huy(int id, string? lyDo)
    {
        var o = _csdl.DonHang.Find(id);
        if (o == null) return NotFound();
        return QuayLai(id, _dichVuDonHang.Huy(o, lyDo, laAdmin: true), "Đã hủy đơn hàng.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ThanhToan(int id, string hanhDong)
    {
        var o = _csdl.DonHang.Find(id);
        if (o == null) return NotFound();
        return QuayLai(id, _dichVuDonHang.CapNhatThanhToan(o, hanhDong), "Đã cập nhật thanh toán.");
    }
}