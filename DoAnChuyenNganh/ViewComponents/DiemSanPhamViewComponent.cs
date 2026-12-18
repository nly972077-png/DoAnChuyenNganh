using DoAnChuyenNganh.Data;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.ViewComponents;
public class DiemSanPhamViewComponent : ViewComponent
{
    private readonly CuaHangDbContext _csdl;
    public DiemSanPhamViewComponent(CuaHangDbContext csdl) { _csdl = csdl; }

    public IViewComponentResult Invoke(int maSP)
    {
        var ds = _csdl.DanhGia.Where(d => d.MaSP == maSP && d.TrangThai == "HienThi").Select(d => d.SoSao).ToList();
        double diem = ds.Count == 0 ? 0 : Math.Round(ds.Average(), 1);
        return View((diem, ds.Count));
    }
}