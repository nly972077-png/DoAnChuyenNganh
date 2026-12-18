using DoAnChuyenNganh.Data;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.ViewComponents;

public class DiemCuaHangViewComponent : ViewComponent
{
    private readonly CuaHangDbContext _csdl;
    public DiemCuaHangViewComponent(CuaHangDbContext csdl) { _csdl = csdl; }

    public IViewComponentResult Invoke()
    {
        var ds = _csdl.DanhGia.Where(d => d.TrangThai == "HienThi").Select(d => d.SoSao).ToList();
        var soLuot = ds.Count;
        double diem = soLuot == 0 ? 0 : Math.Round(ds.Average(), 1);
        return View((diem, soLuot));
    }
}