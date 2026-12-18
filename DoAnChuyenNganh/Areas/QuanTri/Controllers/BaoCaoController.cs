using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnChuyenNganh.Areas.QuanTri.Controllers;

[Area("QuanTri"), Authorize(Roles = "Admin")]
public class BaoCaoController : Controller
{
    private readonly CuaHangDbContext _csdl;

    public BaoCaoController(CuaHangDbContext csdl) { _csdl = csdl; }

    public IActionResult DanhSach(string cheDo = "khoang", DateTime? tu = null, DateTime? den = null, int? thang = null, int? nam = null)
        => View(TaoBaoCao(cheDo, tu, den, thang, nam));

    public IActionResult XuatExcel(string cheDo = "khoang", DateTime? tu = null, DateTime? den = null, int? thang = null, int? nam = null)
    {
        var duLieu = TaoBaoCao(cheDo, tu, den, thang, nam);
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Doanh thu");
        ws.Cell(1, 1).Value = "BÁO CÁO DOANH THU - " + duLieu.TieuDe;
        ws.Cell(3, 1).Value = "Thời gian";
        ws.Cell(3, 2).Value = "Số đơn";
        ws.Cell(3, 3).Value = "Tiền bánh";
        ws.Cell(3, 4).Value = "Phí giao hàng";
        ws.Cell(3, 5).Value = "Tổng doanh thu";
        ws.Range(3, 1, 3, 5).Style.Font.Bold = true;
        var r = 4;
        foreach (var row in duLieu.CacDong)
        {
            ws.Cell(r, 1).Value = row.Nhan;
            ws.Cell(r, 2).Value = row.SoDon;
            ws.Cell(r, 3).Value = row.TienBanh;
            ws.Cell(r, 4).Value = row.PhiGiao;
            ws.Cell(r, 5).Value = row.Tong;
            r++;
        }
        ws.Cell(r, 1).Value = "TỔNG";
        ws.Cell(r, 2).Value = duLieu.CacDong.Sum(x => x.SoDon);
        ws.Cell(r, 3).Value = duLieu.TongTienBanh;
        ws.Cell(r, 4).Value = duLieu.TongPhiGiao;
        ws.Cell(r, 5).Value = duLieu.TongDoanhThu;
        ws.Range(r, 1, r, 5).Style.Font.Bold = true;
        ws.Range(4, 3, r, 5).Style.NumberFormat.Format = "#,##0";
        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return File(ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"DoanhThu_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }
    private BaoCaoVM TaoBaoCao(string cheDo, DateTime? tu, DateTime? den, int? thang, int? nam)
    {
        var homNay = DateTime.Today;
        var duLieu = new BaoCaoVM
        {
            CheDo = cheDo,
            Tu = new DateTime(homNay.Year, homNay.Month, 1),
            Den = homNay,
            Thang = homNay.Month,
            Nam = homNay.Year
        };
        DateTime batDau, ketThucLoaiTru;
        var theoThang = false;

        if (cheDo == "thang")
        {
            duLieu.Nam = Math.Clamp(nam ?? homNay.Year, 2000, 2100);
            duLieu.Thang = Math.Clamp(thang ?? homNay.Month, 1, 12);
            batDau = new DateTime(duLieu.Nam, duLieu.Thang, 1);
            ketThucLoaiTru = batDau.AddMonths(1);
            duLieu.TieuDe = $"Tháng {duLieu.Thang}/{duLieu.Nam}";
        }
        else if (cheDo == "nam")
        {
            duLieu.Nam = Math.Clamp(nam ?? homNay.Year, 2000, 2100);
            batDau = new DateTime(duLieu.Nam, 1, 1);
            ketThucLoaiTru = batDau.AddYears(1);
            theoThang = true;
            duLieu.TieuDe = $"Năm {duLieu.Nam}";
        }
        else
        {
            duLieu.CheDo = "khoang";
            var t = (tu ?? duLieu.Tu).Date;
            var d = (den ?? duLieu.Den).Date;
            if (d < t) d = t;
            duLieu.Tu = t; duLieu.Den = d;
            batDau = t; ketThucLoaiTru = d.AddDays(1);
            duLieu.TieuDe = $"Từ {t:dd/MM/yyyy} đến {d:dd/MM/yyyy}";
        }

        var dsDon = _csdl.DonHang
            .Where(d => d.TrangThaiDH == "HoanThanh" && d.TrangThaiThanhToan == "DaThanhToan"
                        && d.NgayHoanThanh >= batDau && d.NgayHoanThanh < ketThucLoaiTru)
            .ToList();

        var cacNhom = theoThang
            ? dsDon.GroupBy(o => o.NgayHoanThanh!.Value.ToString("MM/yyyy"))
            : dsDon.GroupBy(o => o.NgayHoanThanh!.Value.ToString("dd/MM/yyyy"));

        duLieu.CacDong = cacNhom.OrderBy(g => g.Min(o => o.NgayHoanThanh))
            .Select(g => new DongBaoCao
            {
                Nhan = g.Key,
                SoDon = g.Count(),
                TienBanh = g.Sum(o => o.TongTien - o.PhiGiaoHang),
                PhiGiao = g.Sum(o => o.PhiGiaoHang)
            }).ToList();
        duLieu.ChuaThuTien = _csdl.DonHang
            .Where(d => d.TrangThaiDH == "HoanThanh" && d.TrangThaiThanhToan == "ChuaThanhToan")
            .OrderBy(d => d.NgayHoanThanh).ToList();
        return duLieu;
    }
}