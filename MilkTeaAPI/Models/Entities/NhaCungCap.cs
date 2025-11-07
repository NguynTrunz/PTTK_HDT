using System;
using System.Collections.Generic;


namespace MilkTeaAPI.Models
{
    public class NhaCungCap
    {
        public string IdNCC { get; set; }
        public string TenNCC { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string Email { get; set; }
        public List<string> MatHangCungCap { get; set; }

        public virtual ICollection<NguyenLieu> NguyenLieus { get; set; }  // Many-to-Many

        public NhaCungCap()
        {
            NguyenLieus = new List<NguyenLieu>();
        }

        public void CapNhatThongTin(NhaCungCap thongTinMoi)
        {
            TenNCC = thongTinMoi.TenNCC;
            SoDienThoai = thongTinMoi.SoDienThoai;
            DiaChi = thongTinMoi.DiaChi;
            Email = thongTinMoi.Email;
        }

        public void ThemMatHang(string tenMatHang)
        {
            MatHangCungCap.Add(tenMatHang);
        }
    }
}
