using DoAnChuyenNganh.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Controllers;

public class HomeController : Controller
{
    private readonly CuaHangDbContext _db;
    public HomeController(CuaHangDbContext db) => _db = db;

    public IActionResult Index()
    {
        var ds = _db.SanPham.Include(s => s.DanhMuc)
            .Where(s => s.TrangThai == "DangKinhDoanh" && s.DanhMuc.TrangThai == "HienThi")
            .ToList();
        return View(ds);
    }
}