using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class SanPhamController : Controller
{
    private readonly CuaHangDbContext _csdl;
    private readonly IWebHostEnvironment _moiTruong;
    public SanPhamController(CuaHangDbContext csdl, IWebHostEnvironment env) { _csdl = csdl; _moiTruong = env; }

    private void LoadDanhMuc(int? selected = null)
    {
        ViewBag.DsDanhMuc = new SelectList(_csdl.DanhMuc.OrderBy(d => d.TenDM).ToList(), "MaDM", "TenDM", selected);
    }

    public IActionResult DanhSach(string? tuKhoa, int? maDM, string? trangThai)
    {
        IQueryable<SanPham> truyVan = _csdl.SanPham.Include(s => s.DanhMuc);
        if (!string.IsNullOrWhiteSpace(tuKhoa)) truyVan = truyVan.Where(s => s.TenSP.Contains(tuKhoa.Trim()));
        if (maDM.HasValue) truyVan = truyVan.Where(s => s.MaDM == maDM.Value);
        if (!string.IsNullOrEmpty(trangThai)) truyVan = truyVan.Where(s => s.TrangThai == trangThai);
        LoadDanhMuc(maDM);
        ViewBag.TuKhoa = tuKhoa; ViewBag.TrangThai = trangThai;
        return View(truyVan.OrderBy(s => s.MaSP).ToList());
    }

    [HttpGet]
    public IActionResult ThemMoi()
    {
        LoadDanhMuc();
        return View(new SanPhamFormVM());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ThemMoi(SanPhamFormVM duLieu)
    {
        var loiAnh = KiemTraAnh(duLieu.HinhAnhFile);
        if (loiAnh != null) ModelState.AddModelError("HinhAnhFile", loiAnh);
        if (!ModelState.IsValid) { LoadDanhMuc(duLieu.MaDM); return View(duLieu); }

        var sp = new SanPham
        {
            TenSP = duLieu.TenSP.Trim(),
            MaDM = duLieu.MaDM,
            GiaBan = duLieu.GiaBan,
            MoTa = duLieu.MoTa,
            CachBaoQuan = string.IsNullOrWhiteSpace(duLieu.CachBaoQuan) ? null : duLieu.CachBaoQuan.Trim(),
            TrangThai = "DangKinhDoanh",
            HinhAnh = LuuAnh(duLieu.HinhAnhFile)
        };
        _csdl.SanPham.Add(sp);
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã thêm sản phẩm.";
        return RedirectToAction("DanhSach");
    }

    [HttpGet]
    public IActionResult Sua(int id)
    {
        var sp = _csdl.SanPham.Find(id);
        if (sp == null) return NotFound();
        LoadDanhMuc(sp.MaDM);
        return View(new SanPhamFormVM
        {
            MaSP = sp.MaSP,
            TenSP = sp.TenSP,
            MaDM = sp.MaDM,
            GiaBan = sp.GiaBan,
            MoTa = sp.MoTa,
            CachBaoQuan = sp.CachBaoQuan,
            TrangThai = sp.TrangThai,
            HinhAnhHienTai = sp.HinhAnh
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Sua(int id, SanPhamFormVM duLieu)
    {
        var sp = _csdl.SanPham.Find(id);
        if (sp == null) return NotFound();
        var loiAnh = KiemTraAnh(duLieu.HinhAnhFile);
        if (loiAnh != null) ModelState.AddModelError("HinhAnhFile", loiAnh);
        if (!ModelState.IsValid)
        {
            duLieu.MaSP = id; duLieu.HinhAnhHienTai = sp.HinhAnh;
            LoadDanhMuc(duLieu.MaDM);
            return View(duLieu);
        }
        if (sp.GiaBan != duLieu.GiaBan)
            _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "DoiGia", "SANPHAM", id, $"{sp.TenSP}: {sp.GiaBan:N0} -> {duLieu.GiaBan:N0}"));
        sp.TenSP = duLieu.TenSP.Trim(); sp.MaDM = duLieu.MaDM; sp.GiaBan = duLieu.GiaBan; sp.MoTa = duLieu.MoTa;
        sp.CachBaoQuan = string.IsNullOrWhiteSpace(duLieu.CachBaoQuan) ? null : duLieu.CachBaoQuan.Trim();
        var anhMoi = LuuAnh(duLieu.HinhAnhFile);
        if (anhMoi != null) sp.HinhAnh = anhMoi;
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction("DanhSach");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DoiTrangThai(int id)
    {
        var sp = _csdl.SanPham.Find(id);
        if (sp == null) return NotFound();
        sp.TrangThai = sp.TrangThai == "DangKinhDoanh" ? "TamNgung" : "DangKinhDoanh";
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "DoiTrangThaiSP", "SANPHAM", id, $"{sp.TenSP} -> {sp.TrangThai}"));
        _csdl.SaveChanges();
        return RedirectToAction("DanhSach");
    }  
    private static readonly string[] DuoiAnh = { ".jpg", ".jpeg", ".png", ".webp" };

    private static string? KiemTraAnh(IFormFile? f)
    {
        if (f == null || f.Length == 0) return null;
        var duoiFile = Path.GetExtension(f.FileName).ToLower();
        if (!DuoiAnh.Contains(duoiFile)) return "Chỉ chấp nhận ảnh .jpg, .jpeg, .png, .webp.";
        if (f.Length > 2 * 1024 * 1024) return "Ảnh tối đa 2MB.";
        return null;
    }

    private string? LuuAnh(IFormFile? f)
    {
        if (f == null || f.Length == 0) return null;
        var thuMuc = Path.Combine(_moiTruong.WebRootPath, "images", "products");
        Directory.CreateDirectory(thuMuc);
        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLower();
        using (var fs = new FileStream(Path.Combine(thuMuc, name), FileMode.Create))
        {
            f.CopyTo(fs);
        }
        return "/images/products/" + name;
    }
}