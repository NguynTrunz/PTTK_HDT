namespace MilkTeaAPI.Models.DTOs.KhuyenMai
{
    public class CreateKhuyenMaiRequest
    {
        public string TenKhuyenMai { get; set; } = string.Empty;
        public decimal PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
    }

    public class UpdateKhuyenMaiRequest
    {
        public string? TenKhuyenMai { get; set; }
        public decimal? PhanTramGiam { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
    }

    public class KhuyenMaiResponse
    {
        public string IdKM { get; set; } = string.Empty;
        public string TenKhuyenMai { get; set; } = string.Empty;
        public decimal PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
    }
}