using System;
using System.Collections.Generic;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Models
{
    public class DonHang
    {
        public string IdDH { get; set; }
        public string IdKH { get; set; }
        public string IdNV { get; set; }
        public DateTime NgayDat { get; set; }
        public TrangThaiDonHang TrangThai { get; set; }
        public string HinhThucThanhToan { get; set; }
        public float TongTien { get; set; }
        public string GhiChu { get; set; }
        public string IdKM { get; set; }

        public virtual KhachHang KhachHang { get; set; }
        public virtual NhanVien NhanVien { get; set; }
        public virtual KhuyenMai KhuyenMai { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }

        public DonHang()
        {
            ChiTietDonHangs = new List<ChiTietDonHang>();
            NgayDat = DateTime.Now;
            TrangThai = TrangThaiDonHang.ChoXacNhan;
        }

        public float TinhTongTien()
        {
            float tong = 0;
            foreach (var ct in DanhSachChiTiet)
            {
                tong += ct.TinhThanhTien();
            }
            return tong;
        }

        public void HuyDonHang()
        {
            TrangThai = TrangThaiDonHang.DaHuy;
        }
    }
}
