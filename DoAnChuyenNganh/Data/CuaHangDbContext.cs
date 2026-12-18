using DoAnChuyenNganh.Models;
using Microsoft.EntityFrameworkCore;

namespace DoAnChuyenNganh.Data;

public class CuaHangDbContext : DbContext
{
    public CuaHangDbContext(DbContextOptions<CuaHangDbContext> options) : base(options) { }
    public DbSet<TaiKhoan> TaiKhoan => Set<TaiKhoan>();
    public DbSet<DanhMuc> DanhMuc => Set<DanhMuc>();
    public DbSet<SanPham> SanPham => Set<SanPham>();
    public DbSet<DonHang> DonHang => Set<DonHang>();
    public DbSet<ChiTietDonHang> ChiTietDonHang => Set<ChiTietDonHang>();
    public DbSet<GioHangLuuTru> GioHangLuuTru => Set<GioHangLuuTru>();
    public DbSet<ChiTietGioHangLuuTru> ChiTietGioHangLuuTru => Set<ChiTietGioHangLuuTru>();
    public DbSet<LichSuTrangThaiDon> LichSuTrangThaiDon => Set<LichSuTrangThaiDon>();
    public DbSet<GiaoDichThanhToan> GiaoDichThanhToan => Set<GiaoDichThanhToan>();
    public DbSet<CauHinh> CauHinh => Set<CauHinh>();
    public DbSet<NhatKyHeThong> NhatKyHeThong => Set<NhatKyHeThong>();
    public DbSet<DanhGia> DanhGia => Set<DanhGia>();
}