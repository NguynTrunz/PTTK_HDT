using System;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Models
{
    public class ChiTietDonHang
    {
        public int IdChiTiet { get; set; }
        public string IdDonHang { get; set; }
        public string IdSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        // Properties cho Thức uống
        public SizeThucUong Size { get; set; } = SizeThucUong.M;
        public int Duong { get; set; } = 100;  // 0, 50, 100, 150
        public int Da { get; set; } = 100;     // 0, 50, 100, 150

        public virtual DonHang DonHang { get; set; }
        public virtual SanPham SanPham { get; set; }

        public decimal ThanhTien => DonGia * SoLuong;

        /// <summary>
        /// Tính thành tiền = DonGia * SoLuong
        /// </summary>
        public float TinhThanhTien()
        {
            return (float)(DonGia * SoLuong);
        }
    }
}