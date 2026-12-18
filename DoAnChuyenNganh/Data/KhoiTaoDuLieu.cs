using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Models;

namespace DoAnChuyenNganh.Data;

public static class KhoiTaoDuLieu
{

    public static void TaoDuLieuMau(CuaHangDbContext csdl)
    {
        if (!csdl.TaiKhoan.Any(t => t.VaiTro == "Admin"))
        {
            csdl.TaiKhoan.Add(new TaiKhoan
            {
                Email = "admin@banhngot.vn",
                MatKhau = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                HoTen = "Quản trị viên",
                SoDienThoai = "0900000000",
                VaiTro = "Admin"
            });
        }
        if (!csdl.TaiKhoan.Any(t => t.Email == "khach@banhngot.vn"))
        {
            csdl.TaiKhoan.Add(new TaiKhoan
            {
                Email = "khach@banhngot.vn",
                MatKhau = BCrypt.Net.BCrypt.HashPassword("Khach@123"),
                HoTen = "Khách hàng mẫu",
                SoDienThoai = "0911111111",
                DiaChi = "12 Nguyễn Huệ, Quận 1, TP.HCM",
                VaiTro = "KhachHang"
            });
        }
        csdl.SaveChanges();
    }
}