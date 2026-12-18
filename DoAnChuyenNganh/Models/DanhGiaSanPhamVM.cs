namespace DoAnChuyenNganh.Models;

public class DanhGiaSanPhamVM
{
    public int MaSP { get; set; }
    public int SoLuot { get; set; }
    public double DiemTrungBinh { get; set; }
    public Dictionary<int, int> PhanBo { get; set; } = new();      
    public List<DanhGia> DanhSach { get; set; } = new();
    public bool LaKhachHang { get; set; }                         
    public int MaDHDeDanhGia { get; set; }                        
}