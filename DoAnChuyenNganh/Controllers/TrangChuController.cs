using System.Diagnostics;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

public class TrangChuController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public TrangChuController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach(string? tuKhoa, int? maDM)
    {
        IQueryable<SanPham> truyVan = _csdl.SanPham.Include(s => s.DanhMuc)
            .Where(s => s.TrangThai == "DangKinhDoanh" && s.DanhMuc.TrangThai == "HienThi");
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            truyVan = truyVan.Where(s => s.TenSP.Contains(tuKhoa.Trim()));
        if (maDM.HasValue)
            truyVan = truyVan.Where(s => s.MaDM == maDM.Value);

        ViewBag.DsDanhMuc = _csdl.DanhMuc.Where(d => d.TrangThai == "HienThi").OrderBy(d => d.TenDM).ToList();
        ViewBag.TuKhoa = tuKhoa;
        ViewBag.MaDM = maDM;
        return View(truyVan.OrderBy(s => s.TenSP).ToList());
    }

    public IActionResult GioiThieu() => View();

    public IActionResult HuongDan() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Loi()
    {
        return View(new LoiVM { MaYeuCau = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}