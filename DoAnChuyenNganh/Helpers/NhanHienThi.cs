using System.Globalization;
using System.Security.Claims;

namespace DoAnChuyenNganh.Helpers;

public static class NhanHienThi
{
    private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

    public static string TrangThaiDH(string s) => s switch
    {
        "ChoXacNhan" => "Chờ xác nhận",
        "DangLamBanh" => "Đang làm bánh",
        "DangGiaoHang" => "Đang giao hàng",
        "HoanThanh" => "Hoàn thành",
        "DaHuy" => "Đã hủy",
        _ => s
    };

    public static string MauTrangThaiDH(string s) => s switch
    {
        "ChoXacNhan" => "bg-warning text-dark",
        "DangLamBanh" => "bg-info text-dark",
        "DangGiaoHang" => "bg-primary",
        "HoanThanh" => "bg-success",
        "DaHuy" => "bg-danger",
        _ => "bg-secondary"
    };

    public static string TrangThaiTT(string s) => s switch
    {
        "ChuaThanhToan" => "Chưa thanh toán",
        "DaThanhToan" => "Đã thanh toán",
        "DaHoanTien" => "Đã hoàn tiền",
        _ => s
    };

    public static string PhuongThucTT(string s) => s switch
    {
        "TienMatKhiNhan" => "Tiền mặt khi nhận hàng",
        "ChuyenKhoan" => "Chuyển khoản",
        _ => s
    };

    public static string TrangThaiSP(string s) => s == "DangKinhDoanh" ? "Đang kinh doanh" : "Tạm ngưng";
    public static string TrangThaiDM(string s) => s == "HienThi" ? "Hiển thị" : "Ẩn";
    public static string TrangThaiTK(string s) => s == "HoatDong" ? "Hoạt động" : "Bị khóa";
    public static string Tien(decimal v) => v.ToString("N0", Vi) + " đ";
    public static string Ngay(DateTime d) => d.ToString("dd/MM/yyyy HH:mm");
    public static string Ngay(DateTime? d) => d.HasValue ? d.Value.ToString("dd/MM/yyyy HH:mm") : "";
}

public static class MoRongNguoiDung
{
    public static int MaTK(this ClaimsPrincipal u)
    {
        var v = u.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(v, out var id) ? id : 0;
    }
}