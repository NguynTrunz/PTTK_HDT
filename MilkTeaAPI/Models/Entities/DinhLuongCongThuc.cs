using System;
using System.Collections.Generic;


namespace MilkTeaAPI.Models
{
    public class DinhLuongCongThuc
    {
        public string IdSP { get; set; }
        public string IdNL { get; set; }
        public decimal SoLuongTieuHao { get; set; }
        public string DonVi { get; set; }

        public virtual SanPham SanPham { get; set; }
        public virtual NguyenLieu NguyenLieu { get; set; }

        public float TinhSoLuongCanDung(int soLuongSP)
        {
            return (float)SoLuongTieuHao * soLuongSP;
        }
    }
}
