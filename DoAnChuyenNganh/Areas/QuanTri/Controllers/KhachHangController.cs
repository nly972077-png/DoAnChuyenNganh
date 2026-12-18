using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class KhachHangController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public KhachHangController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach(string? tuKhoa, string? trangThai)
    {
        IQueryable<TaiKhoan> truyVan = _csdl.TaiKhoan.Where(t => t.VaiTro == "KhachHang");
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tuKhoaDaCat = tuKhoa.Trim();
            truyVan = truyVan.Where(t => t.HoTen.Contains(tuKhoaDaCat) || t.Email.Contains(tuKhoaDaCat) || t.SoDienThoai.Contains(tuKhoaDaCat));
        }
        if (!string.IsNullOrEmpty(trangThai)) truyVan = truyVan.Where(t => t.TrangThai == trangThai);
        ViewBag.TuKhoa = tuKhoa; ViewBag.TrangThai = trangThai;
        return View(truyVan.OrderByDescending(t => t.NgayTao).ToList());
    }

    public IActionResult ChiTiet(int id)
    {
        var tk = _csdl.TaiKhoan.Find(id);
        if (tk == null || tk.VaiTro != "KhachHang") return NotFound();
        var duLieu = new ChiTietKhachHangVM
        {
            KhachHang = tk,
            DonHang = _csdl.DonHang.Where(d => d.MaTK == id).OrderByDescending(d => d.NgayDat).ToList()
        };
        return View(duLieu);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Khoa(int id, string? lyDo)
    {
        var tk = _csdl.TaiKhoan.Find(id);
        if (tk == null) return NotFound();
        string? loi = null;
        if (tk.VaiTro == "Admin" || tk.MaTK == User.MaTK())
            loi = "Không được khóa tài khoản Admin hoặc tài khoản của chính mình.";
        else if (_csdl.DonHang.Any(d => d.MaTK == id &&
                 (d.TrangThaiDH == "ChoXacNhan" || d.TrangThaiDH == "DangLamBanh" || d.TrangThaiDH == "DangGiaoHang")))
            loi = "Khách hàng đang có đơn hàng chưa kết thúc, không thể khóa tài khoản (BR-13).";
        else if (string.IsNullOrWhiteSpace(lyDo))
            loi = "Vui lòng nhập lý do khóa tài khoản.";
        else if (lyDo.Trim().Length > 255)
            loi = "Lý do khóa tối đa 255 ký tự.";

        if (loi != null) { TempData["Loi"] = loi; return RedirectToAction("ChiTiet", new { id }); }

        tk.TrangThai = "BiKhoa";
        tk.LyDoKhoa = lyDo!.Trim();
        tk.NgayKhoa = DateTime.Now;
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "KhoaTaiKhoan", "TAIKHOAN", id, "Lý do: " + tk.LyDoKhoa));
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã khóa tài khoản.";
        return RedirectToAction("ChiTiet", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult MoKhoa(int id)
    {
        var tk = _csdl.TaiKhoan.Find(id);
        if (tk == null) return NotFound();
        tk.TrangThai = "HoatDong"; tk.LyDoKhoa = null; tk.NgayKhoa = null;
        _csdl.NhatKyHeThong.Add(NhatKyHeThong.Tao(User.MaTK(), "MoKhoaTaiKhoan", "TAIKHOAN", id, tk.Email));
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Đã mở khóa tài khoản.";
        return RedirectToAction("ChiTiet", new { id });
    }
}