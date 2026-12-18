using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoAnChuyenNganh.Controllers;

public class TaiKhoanController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public TaiKhoanController(CuaHangDbContext csdl) { _csdl = csdl; }

    [HttpGet]
    public IActionResult DangKy() => View(new DangKyVM());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DangKy(DangKyVM duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        var email = duLieu.Email.Trim().ToLower();
        var sdt = duLieu.SoDienThoai.Trim();
        if (_csdl.TaiKhoan.Any(t => t.Email == email))
            ModelState.AddModelError("Email", "Email này đã được đăng ký.");
        if (_csdl.TaiKhoan.Any(t => t.SoDienThoai == sdt))
            ModelState.AddModelError("SoDienThoai", "Số điện thoại này đã được đăng ký.");
        if (!ModelState.IsValid) return View(duLieu);

        _csdl.TaiKhoan.Add(new TaiKhoan
        {
            Email = email,
            MatKhau = BCrypt.Net.BCrypt.HashPassword(duLieu.MatKhau), 
            HoTen = duLieu.HoTen.Trim(),
            SoDienThoai = sdt,
            DiaChi = duLieu.DiaChi.Trim(),
            VaiTro = "KhachHang",
            TrangThai = "HoatDong"
        });
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đăng ký thành công! Hãy đăng nhập.";
        return RedirectToAction("DangNhap");
    }

    [HttpGet]
    public IActionResult DangNhap(string? duongDanQuayLai) => View(new DangNhapVM { DuongDanQuayLai = duongDanQuayLai });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangNhap(DangNhapVM duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        var email = duLieu.Email.Trim().ToLower();
        var tk = _csdl.TaiKhoan.FirstOrDefault(t => t.Email == email);
        if (tk == null || !BCrypt.Net.BCrypt.Verify(duLieu.MatKhau, tk.MatKhau))
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(duLieu);
        }
        if (tk.TrangThai == "BiKhoa")
        {
            ModelState.AddModelError("", "Tài khoản của bạn đã bị khóa. Lý do: " + (tk.LyDoKhoa ?? "vi phạm chính sách cửa hàng") + ".");
            return View(duLieu);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, tk.MaTK.ToString()),
            new Claim(ClaimTypes.Name, tk.HoTen),
            new Claim(ClaimTypes.Email, tk.Email),
            new Claim(ClaimTypes.Role, tk.VaiTro)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        if (tk.VaiTro == "Admin") return RedirectToAction("DanhSach", "TongQuan", new { area = "QuanTri" });
        if (!string.IsNullOrEmpty(duLieu.DuongDanQuayLai) && Url.IsLocalUrl(duLieu.DuongDanQuayLai)) return Redirect(duLieu.DuongDanQuayLai);
        return RedirectToAction("DanhSach", "TrangChu");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction("DanhSach", "TrangChu");
    }

    public IActionResult TuChoiTruyCap() => View();

    [Authorize, HttpGet]
    public IActionResult ThongTinCaNhan()
    {
        var tk = _csdl.TaiKhoan.Find(User.MaTK());
        if (tk == null) return NotFound();
        return View(new ThongTinCaNhanVM { HoTen = tk.HoTen, Email = tk.Email, SoDienThoai = tk.SoDienThoai, DiaChi = tk.DiaChi ?? "" });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult ThongTinCaNhan(ThongTinCaNhanVM duLieu)
    {
        var tk = _csdl.TaiKhoan.Find(User.MaTK());
        if (tk == null) return NotFound();
        duLieu.HoTen = tk.HoTen; duLieu.Email = tk.Email;
        if (!ModelState.IsValid) return View(duLieu);
        var sdt = duLieu.SoDienThoai.Trim();
        if (_csdl.TaiKhoan.Any(t => t.SoDienThoai == sdt && t.MaTK != tk.MaTK))
        {
            ModelState.AddModelError("SoDienThoai", "Số điện thoại này đã được tài khoản khác sử dụng.");
            return View(duLieu);
        }
        tk.SoDienThoai = sdt;
        tk.DiaChi = duLieu.DiaChi.Trim();
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã cập nhật thông tin.";
        return RedirectToAction("ThongTinCaNhan");
    }

    [Authorize, HttpGet]
    public IActionResult DoiMatKhau() => View(new DoiMatKhauVM());

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public IActionResult DoiMatKhau(DoiMatKhauVM duLieu)
    {
        if (!ModelState.IsValid) return View(duLieu);
        var tk = _csdl.TaiKhoan.Find(User.MaTK());
        if (tk == null) return NotFound();
        if (!BCrypt.Net.BCrypt.Verify(duLieu.MatKhauCu, tk.MatKhau))
        {
            ModelState.AddModelError("MatKhauCu", "Mật khẩu cũ không đúng.");
            return View(duLieu);
        }
        tk.MatKhau = BCrypt.Net.BCrypt.HashPassword(duLieu.MatKhauMoi);
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
        return RedirectToAction("DoiMatKhau");
    }
}