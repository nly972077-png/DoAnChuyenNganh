using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.ViewComponents;

public class DanhGiaViewComponent : ViewComponent
{
    private readonly CuaHangDbContext _csdl;
    public DanhGiaViewComponent(CuaHangDbContext csdl) { _csdl = csdl; }

    public IViewComponentResult Invoke(int maSP)
    {
        var ds = _csdl.DanhGia.Include(d => d.TaiKhoan)
            .Where(d => d.MaSP == maSP && d.TrangThai == "HienThi")
            .OrderByDescending(d => d.NgayDanhGia).ToList();

        var vm = new DanhGiaSanPhamVM
        {
            MaSP = maSP,
            SoLuot = ds.Count,
            DiemTrungBinh = ds.Count == 0 ? 0 : Math.Round(ds.Average(d => d.SoSao), 1),
            DanhSach = ds
        };
        for (var s = 1; s <= 5; s++) vm.PhanBo[s] = ds.Count(d => d.SoSao == s);

        var nguoiDung = UserClaimsPrincipal;
        if (nguoiDung.Identity?.IsAuthenticated == true && nguoiDung.IsInRole("KhachHang"))
        {
            vm.LaKhachHang = true;
            var maTK = nguoiDung.MaTK();
          
            var daDanhGia = _csdl.DanhGia.Where(d => d.MaTK == maTK && d.MaSP == maSP).Select(d => d.MaDH).ToList();
            vm.MaDHDeDanhGia = _csdl.ChiTietDonHang
                .Where(c => c.MaSP == maSP && c.DonHang.MaTK == maTK && c.DonHang.TrangThaiDH == "HoanThanh" && !daDanhGia.Contains(c.MaDH))
                .OrderByDescending(c => c.DonHang.NgayHoanThanh)
                .Select(c => c.MaDH).FirstOrDefault();
        }
        return View(vm);
    }
}