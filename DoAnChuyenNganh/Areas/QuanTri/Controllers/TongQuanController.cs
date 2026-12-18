using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class TongQuanController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public TongQuanController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach()
    {
        var homNay = DateTime.Today;
        var ngayDauThang = new DateTime(homNay.Year, homNay.Month, 1);
        var duLieu = new TongQuanVM
        {
            ChoXacNhan = _csdl.DonHang.Count(d => d.TrangThaiDH == "ChoXacNhan"),
            DangLamBanh = _csdl.DonHang.Count(d => d.TrangThaiDH == "DangLamBanh"),
            CanGiaoHomNay = _csdl.DonHang.Count(d => d.ThoiGianNhan >= homNay && d.ThoiGianNhan < homNay.AddDays(1)
                && (d.TrangThaiDH == "ChoXacNhan" || d.TrangThaiDH == "DangLamBanh" || d.TrangThaiDH == "DangGiaoHang")),
            DoanhThuThang = _csdl.DonHang.Where(d => d.TrangThaiDH == "HoanThanh" && d.TrangThaiThanhToan == "DaThanhToan"
                && d.NgayHoanThanh >= ngayDauThang && d.NgayHoanThanh < ngayDauThang.AddMonths(1))
                .Sum(d => (decimal?)d.TongTien) ?? 0,
            DonMoiNhat = _csdl.DonHang.OrderByDescending(d => d.NgayDat).Take(5).ToList()
        };
        return View(duLieu);
    }
}