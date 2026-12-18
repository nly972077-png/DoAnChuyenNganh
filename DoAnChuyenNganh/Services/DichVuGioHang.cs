using System.Text.Json;
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Helpers;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Services;


public class GioHangService
{
    private const string KhoaSession = "GIO_HANG";
    private const string KhoaChu = "GIO_CHU";          
    private const string KhoaBoChon = "GIO_BO_CHON";  
    private readonly IHttpContextAccessor _httpCtx;
    private readonly CuaHangDbContext _csdl;

    public GioHangService(IHttpContextAccessor http, CuaHangDbContext csdl)
    {
        _httpCtx = http;
        _csdl = csdl;
    }

    private ISession Session => _httpCtx.HttpContext!.Session;

    private int MaKhach()
    {
        var u = _httpCtx.HttpContext?.User;
        if (u?.Identity?.IsAuthenticated == true && u.IsInRole("KhachHang")) return u.MaTK();
        return 0;
    }

    public List<MucGioHang> LayGioHang()
    {
        var maTK = MaKhach();
        if (maTK > 0 && Session.GetString(KhoaChu) != maTK.ToString())
        {
            Session.SetString(KhoaChu, maTK.ToString());
            Session.Remove(KhoaBoChon);
            var tuCsdl = NapTuCsdl(maTK);
            Session.SetString(KhoaSession, JsonSerializer.Serialize(tuCsdl));
            return tuCsdl;
        }
        var json = Session.GetString(KhoaSession);
        if (string.IsNullOrEmpty(json)) return new List<MucGioHang>();
        return JsonSerializer.Deserialize<List<MucGioHang>>(json) ?? new List<MucGioHang>();
    }

    public void Luu(List<MucGioHang> gio)
    {
        Session.SetString(KhoaSession, JsonSerializer.Serialize(gio));
        var maTK = MaKhach();
        if (maTK > 0) DongBoCsdl(maTK, gio);
    }

    public void Xoa()
    {
        Session.Remove(KhoaSession);
        Session.Remove(KhoaBoChon);
        var maTK = MaKhach();
        if (maTK > 0) DongBoCsdl(maTK, new List<MucGioHang>());
    }

    public int DemSoLuong() => LayGioHang().Sum(c => c.SoLuong);

    public HashSet<int> LayBoChon()
    {
        var json = Session.GetString(KhoaBoChon);
        if (string.IsNullOrEmpty(json)) return new HashSet<int>();
        try { return JsonSerializer.Deserialize<HashSet<int>>(json) ?? new HashSet<int>(); }
        catch { return new HashSet<int>(); }
    }
    public void LuuLuaChon(IEnumerable<int> maSPDuocChon, List<MucGioHang> gio)
    {
        var chon = new HashSet<int>(maSPDuocChon);
        var boChon = gio.Where(c => !chon.Contains(c.MaSP)).Select(c => c.MaSP).ToList();
        Session.SetString(KhoaBoChon, JsonSerializer.Serialize(boChon));
    }
    public List<MucGioHang> LayGioHangDaChon()
    {
        var boChon = LayBoChon();
        return LayGioHang().Where(c => !boChon.Contains(c.MaSP)).ToList();
    }
    public void XoaDaChon()
    {
        var boChon = LayBoChon();
        var conLai = LayGioHang().Where(c => boChon.Contains(c.MaSP)).ToList();
        Session.Remove(KhoaBoChon);
        Luu(conLai);
    }

    private List<MucGioHang> NapTuCsdl(int maTK)
    {
        var gh = _csdl.GioHangLuuTru.FirstOrDefault(g => g.MaTK == maTK);
        if (gh == null) return new List<MucGioHang>();
        var dong = _csdl.ChiTietGioHangLuuTru.Where(c => c.MaGH == gh.MaGH).OrderBy(c => c.NgayThem).ToList();
        var dsMa = dong.Select(c => c.MaSP).ToList();
        var sp = _csdl.SanPham.Where(s => dsMa.Contains(s.MaSP)).ToDictionary(s => s.MaSP);
        return dong.Where(c => sp.ContainsKey(c.MaSP)).Select(c => new MucGioHang
        {
            MaSP = c.MaSP,
            TenSP = sp[c.MaSP].TenSP,
            HinhAnh = sp[c.MaSP].HinhAnh,
            DonGia = sp[c.MaSP].GiaBan,
            SoLuong = c.SoLuong,
            LoiChuc = c.LoiChuc
        }).ToList();
    }
    private void DongBoCsdl(int maTK, List<MucGioHang> gio)
    {
        var gh = _csdl.GioHangLuuTru.FirstOrDefault(g => g.MaTK == maTK);
        if (gh == null)
        {
            gh = new GioHangLuuTru { MaTK = maTK };
            _csdl.GioHangLuuTru.Add(gh);
            _csdl.SaveChanges();
        }
        var dongCu = _csdl.ChiTietGioHangLuuTru.Where(c => c.MaGH == gh.MaGH).ToList();
        if (dongCu.Count > 0)
        {
            _csdl.ChiTietGioHangLuuTru.RemoveRange(dongCu);
            _csdl.SaveChanges();
        }
        foreach (var m in gio.Where(x => x.SoLuong > 0))
        {
            var loiChuc = string.IsNullOrWhiteSpace(m.LoiChuc) ? null : m.LoiChuc.Trim();
            if (loiChuc != null && loiChuc.Length > 200) loiChuc = loiChuc.Substring(0, 200);
            _csdl.ChiTietGioHangLuuTru.Add(new ChiTietGioHangLuuTru
            {
                MaGH = gh.MaGH,
                MaSP = m.MaSP,
                SoLuong = Math.Clamp(m.SoLuong, 1, 50),
                LoiChuc = loiChuc
            });
        }
        gh.NgayCapNhat = DateTime.Now;
        _csdl.SaveChanges();
    }
}