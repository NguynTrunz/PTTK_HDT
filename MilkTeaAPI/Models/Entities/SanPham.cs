using System;
using System.Collections.Generic;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Models
{
    public class SanPham
    {
        public string IdSP { get; set; }
        public string TenSP { get; set; }
        public float GiaSP { get; set; }
        public LoaiSanPham LoaiSP { get; set; }
        public string MoTa { get; set; }
        public bool TinhTrang { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }
        public virtual ICollection<DinhLuongCongThuc> DinhLuongCongThucs { get; set; }

        public SanPham()
        {
            ChiTietDonHangs = new List<ChiTietDonHang>();
            DinhLuongCongThucs = new List<DinhLuongCongThuc>();
        }

        public float GetGiaSP() => GiaSP;
        public void SetGiaSP(float giaSP) => GiaSP = giaSP;
        public void SetTinhTrang(bool tinhTrang) => TinhTrang = tinhTrang;
    }
}
