using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class DanhMucController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public DanhMucController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach() => View(_csdl.DanhMuc.Include(d => d.SanPhams).OrderBy(d => d.TenDM).ToList());

    [HttpGet]
    public IActionResult ThemMoi() => View(new DanhMuc());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ThemMoi(string tenDM)
    {
        tenDM = (tenDM ?? "").Trim();
        if (tenDM.Length == 0 || tenDM.Length > 100)
        {
            ModelState.AddModelError("", "Tên danh mục không được để trống và tối đa 100 ký tự.");
            return View(new DanhMuc { TenDM = tenDM });
        }
        if (_csdl.DanhMuc.Any(d => d.TenDM == tenDM))
        {
            ModelState.AddModelError("", "Tên danh mục đã tồn tại.");
            return View(new DanhMuc { TenDM = tenDM });
        }
        _csdl.DanhMuc.Add(new DanhMuc { TenDM = tenDM, TrangThai = "HienThi" });
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã thêm danh mục.";
        return RedirectToAction("DanhSach");
    }

    [HttpGet]
    public IActionResult Sua(int id)
    {
        var dm = _csdl.DanhMuc.Find(id);
        if (dm == null) return NotFound();
        return View(dm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Sua(int id, string tenDM)
    {
        var dm = _csdl.DanhMuc.Find(id);
        if (dm == null) return NotFound();
        tenDM = (tenDM ?? "").Trim();
        if (tenDM.Length == 0 || tenDM.Length > 100)
        {
            ModelState.AddModelError("", "Tên danh mục không được để trống và tối đa 100 ký tự.");
            return View(dm);
        }
        if (_csdl.DanhMuc.Any(d => d.TenDM == tenDM && d.MaDM != id))
        {
            ModelState.AddModelError("", "Tên danh mục đã tồn tại.");
            return View(dm);
        }
        dm.TenDM = tenDM;
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã cập nhật danh mục.";
        return RedirectToAction("DanhSach");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AnHien(int id)
    {
        var dm = _csdl.DanhMuc.Find(id);
        if (dm == null) return NotFound();
        dm.TrangThai = dm.TrangThai == "HienThi" ? "An" : "HienThi";
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "AnHienDanhMuc", "DANHMUC", id, $"{dm.TenDM} -> {dm.TrangThai}"));
        _csdl.SaveChanges();
        return RedirectToAction("DanhSach");
    }
}