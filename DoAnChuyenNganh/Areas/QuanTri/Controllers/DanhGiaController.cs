using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class DanhGiaController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public DanhGiaController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach(string? trangThai, int? soSao)
    {
        IQueryable<DanhGia> truyVan = _csdl.DanhGia.Include(d => d.SanPham).Include(d => d.TaiKhoan);
        if (!string.IsNullOrEmpty(trangThai)) truyVan = truyVan.Where(d => d.TrangThai == trangThai);
        if (soSao.HasValue) truyVan = truyVan.Where(d => d.SoSao == soSao.Value);
        ViewBag.TrangThai = trangThai; ViewBag.SoSao = soSao;
        return View(truyVan.OrderByDescending(d => d.NgayDanhGia).Take(300).ToList());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AnHien(int id)
    {
        var dg = _csdl.DanhGia.Find(id);
        if (dg == null) return NotFound();
        dg.TrangThai = dg.TrangThai == "HienThi" ? "An" : "HienThi";
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "AnHienDanhGia", "DANHGIA", id, $"Đánh giá #{id} -> {dg.TrangThai}"));
        _csdl.SaveChanges();
        TempData["ThanhCong"] = dg.TrangThai == "An" ? "Đã ẩn đánh giá." : "Đã hiện lại đánh giá.";
        return RedirectToAction("DanhSach");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult PhanHoi(int id, string? noiDung)
    {
        var dg = _csdl.DanhGia.Find(id);
        if (dg == null) return NotFound();
        noiDung = noiDung?.Trim();
        if (!string.IsNullOrEmpty(noiDung) && noiDung.Length > 500)
        {
            TempData["Loi"] = "Phản hồi tối đa 500 ký tự.";
            return RedirectToAction("DanhSach");
        }
        dg.PhanHoiAdmin = string.IsNullOrEmpty(noiDung) ? null : noiDung;
        dg.NgayPhanHoi = dg.PhanHoiAdmin == null ? null : DateTime.Now;
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "PhanHoiDanhGia", "DANHGIA", id, "Phản hồi đánh giá #" + id));
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã lưu phản hồi.";
        return RedirectToAction("DanhSach");
    }
}