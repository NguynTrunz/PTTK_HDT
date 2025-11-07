using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    public class KhuyenMai
    {
        public string IdKM { get; set; }
        public string TenKM { get; set; }
        public decimal PhanTramGiam { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }

        public virtual ICollection<DonHang> DonHangs { get; set; }

        public KhuyenMai()
        {
            DonHangs = new List<DonHang>();
        }
    }
}
