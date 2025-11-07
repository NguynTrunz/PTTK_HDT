namespace MilkTeaAPI.Models.DTOs.NhanVien

{
    public class CreateNhanVienRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public decimal Luong { get; set; }
    }

    public class UpdateNhanVienRequest
    {
        public string? HoTen { get; set; }
        public string? Email { get; set; }
        public string? SoDienThoai { get; set; }
        public string? ChucVu { get; set; }
        public decimal? Luong { get; set; }
    }

    public class NhanVienResponse
    {
        public int Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public decimal Luong { get; set; }
    }
}