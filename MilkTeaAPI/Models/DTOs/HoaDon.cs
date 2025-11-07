namespace MilkTeaAPI.Models.DTOs.HoaDon
{
    public class CreateHoaDonRequest
    {
        public string IdDonHang { get; set; } = string.Empty;
        public DateTime NgayThanhToan { get; set; } = DateTime.Now;
        public decimal TongTien { get; set; }
        public string PhuongThucThanhToan { get; set; } = string.Empty;
    }

    public class HoaDonResponse
    {
        public string IdHD { get; set; } = string.Empty;
        public string IdDonHang { get; set; } = string.Empty;
        public DateTime NgayThanhToan { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThucThanhToan { get; set; } = string.Empty;
    }
}