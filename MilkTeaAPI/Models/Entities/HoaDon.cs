using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    public class HoaDon
    {
        public string MaHD { get; set; }
        public string IdDonHang { get; set; }
        public string PhuongThuc { get; set; }
        public decimal SoTien { get; set; }
        public DateTime Ngay { get; set; }

        public virtual DonHang DonHang { get; set; }

        public HoaDon()
        {
            Ngay = DateTime.Now;
        }
    }
}
