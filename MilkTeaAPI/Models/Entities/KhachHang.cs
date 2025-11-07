using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    public class KhachHang : TaiKhoan
    {
        public int DiemTichLuy { get; set; }
        public LoaiKhachHang LoaiKH { get; set; }

        public virtual ICollection<DonHang> DonHangs { get; set; }

        public KhachHang()
        {
            DonHangs = new List<DonHang>();
        }

        public KhuyenMai TichDiem(string idTk)
        {
            // Logic tích điểm
            return null;
        }

        public KhuyenMai DoiDiem(string idTK)
        {
            // Logic đổi điểm
            return null;
        }
    }
}
