using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    public class NhanVien : TaiKhoan
    {
        public string ChucVu { get; set; }
        public string CaLam { get; set; }
        public decimal? Luong { get; set; }

        public virtual ICollection<DonHang> DonHangs { get; set; }

        public NhanVien()
        {
            DonHangs = new List<DonHang>();
        }

        public float TinhLuong(float soGioLamThem)
        {
            // Logic tính lương
            return 0;
        }

        public void CapNhatCaLam()
        {
            // Logic cập nhật ca làm
        }
    }
}
