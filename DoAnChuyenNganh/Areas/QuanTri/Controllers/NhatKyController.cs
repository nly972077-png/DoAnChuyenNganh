using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class NhatKyController : Controller
{
    private readonly CuaHangDbContext _csdl;
    public NhatKyController(CuaHangDbContext csdl) { _csdl = csdl; }
    public IActionResult DanhSach(string? hanhDong, DateTime? tuNgay, DateTime? denNgay)
    {
        IQueryable<NhatKyHeThong> truyVan = _csdl.NhatKyHeThong;
        if (!string.IsNullOrEmpty(hanhDong)) truyVan = truyVan.Where(n => n.HanhDong == hanhDong);
        if (tuNgay.HasValue) truyVan = truyVan.Where(n => n.ThoiGian >= tuNgay.Value.Date);
        if (denNgay.HasValue) truyVan = truyVan.Where(n => n.ThoiGian < denNgay.Value.Date.AddDays(1));

        var dong = truyVan.OrderByDescending(n => n.ThoiGian).Take(200).ToList();
        var dsMa = dong.Where(n => n.MaTK.HasValue).Select(n => n.MaTK!.Value).Distinct().ToList();
        var tenTheoMa = _csdl.TaiKhoan.Where(t => dsMa.Contains(t.MaTK)).ToDictionary(t => t.MaTK, t => t.HoTen);

        var ds = dong.Select(n => new NhatKyDong
        {
            MaNK = n.MaNK,
            ThoiGian = n.ThoiGian,
            NguoiThucHien = n.MaTK.HasValue && tenTheoMa.ContainsKey(n.MaTK.Value) ? tenTheoMa[n.MaTK.Value] : "(không rõ)",
            HanhDong = n.HanhDong,
            BangTacDong = n.BangTacDong,
            MaDoiTuong = n.MaDoiTuong,
            NoiDung = n.NoiDung
        }).ToList();

        ViewBag.DsHanhDong = _csdl.NhatKyHeThong.Select(n => n.HanhDong).Distinct().OrderBy(x => x).ToList();
        ViewBag.HanhDong = hanhDong;
        ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
        ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
        return View(ds);
    }
}