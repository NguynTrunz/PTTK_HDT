namespace MilkTeaAPI.Models.DTOs.SanPham
{
    public class CreateSanPhamRequest
    {
        public string TenSanPham { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string? AnhSanPham { get; set; }
    }

    public class UpdateSanPhamRequest
    {
        public string? TenSanPham { get; set; }
        public string? MoTa { get; set; }
        public decimal? Gia { get; set; }
        public int? SoLuong { get; set; }
        public string? AnhSanPham { get; set; }
    }

    public class SanPhamResponse
    {
        public int Id { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string? MoTa { get; set; }
        public string? AnhSanPham { get; set; }
    }
}