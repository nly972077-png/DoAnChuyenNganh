namespace DoAnChuyenNganh.Models;

public class NhatKyDong
{
    public int MaNK { get; set; }
    public DateTime ThoiGian { get; set; }
    public string NguoiThucHien { get; set; } = "";
    public string HanhDong { get; set; } = "";
    public string BangTacDong { get; set; } = "";
    public int? MaDoiTuong { get; set; }
    public string? NoiDung { get; set; }

    public string NhanHanhDong => HanhDong switch
    {
        "KhoaTaiKhoan" => "Khóa tài khoản",
        "MoKhoaTaiKhoan" => "Mở khóa tài khoản",
        "DoiGia" => "Đổi giá bán",
        "DoiTrangThaiSP" => "Đổi trạng thái bánh",
        "AnHienDanhMuc" => "Ẩn / hiện danh mục",
        "DoiCauHinh" => "Đổi cấu hình cửa hàng",
        "AnHienDanhGia" => "Ẩn / hiện đánh giá",
        "PhanHoiDanhGia" => "Phản hồi đánh giá",
        _ => HanhDong
    };
}