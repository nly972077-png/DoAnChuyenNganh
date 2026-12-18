using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Controllers;

[Authorize(Roles = "KhachHang")]
public class DanhGiaController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public DanhGiaController(CuaHangDbContext csdl) { _csdl = csdl; }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Gui(int maSP, int maDH, int soSao, string? noiDung)
    {
        var maTK = User.MaTK();
        noiDung = noiDung?.Trim();
        string? loi = null;

        if (soSao < 1 || soSao > 5)
            loi = "Vui lòng chọn số sao từ 1 đến 5.";
        else if (!string.IsNullOrEmpty(noiDung) && noiDung.Length > 500)
            loi = "Nội dung đánh giá tối đa 500 ký tự.";
        else if (!_csdl.ChiTietDonHang.Any(c => c.MaDH == maDH && c.MaSP == maSP && c.DonHang.MaTK == maTK && c.DonHang.TrangThaiDH == "HoanThanh"))
            loi = "Bạn chỉ đánh giá được bánh đã mua và đã nhận.";
        else if (_csdl.DanhGia.Any(d => d.MaDH == maDH && d.MaSP == maSP))
            loi = "Bạn đã đánh giá bánh này cho đơn hàng này rồi.";

        if (loi != null)
        {
            TempData["Loi"] = loi;
            return RedirectToAction("ChiTiet", "SanPham", new { id = maSP }, "danhgia");
        }

        _csdl.DanhGia.Add(new DanhGia
        {
            MaSP = maSP,
            MaTK = maTK,
            MaDH = maDH,
            SoSao = soSao,
            NoiDung = string.IsNullOrWhiteSpace(noiDung) ? null : noiDung,
            NgayDanhGia = DateTime.Now,
            TrangThai = "HienThi"
        });
        _csdl.SaveChanges();
        TempData["ThanhCong"] = "Cảm ơn bạn đã đánh giá!";
        return RedirectToAction("ChiTiet", "SanPham", new { id = maSP }, "danhgia");
    }
}