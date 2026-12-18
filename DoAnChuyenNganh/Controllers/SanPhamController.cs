using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

public class SanPhamController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public SanPhamController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult ChiTiet(int id)
    {
        var sp = _csdl.SanPham.Include(s => s.DanhMuc).FirstOrDefault(s => s.MaSP == id);
        if (sp == null || sp.TrangThai != "DangKinhDoanh" || sp.DanhMuc.TrangThai != "HienThi")
            return NotFound();
        ViewBag.SanPhamTuongTu = _csdl.SanPham.Include(s => s.DanhMuc)
            .Where(s => s.MaDM == sp.MaDM && s.MaSP != sp.MaSP
                        && s.TrangThai == "DangKinhDoanh" && s.DanhMuc.TrangThai == "HienThi")
            .OrderBy(s => s.TenSP).Take(4).ToList();
        return View(sp);
    }
}