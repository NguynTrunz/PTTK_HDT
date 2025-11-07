using System;
using System.Collections.Generic;


namespace MilkTeaAPI.Models
{
    public class NguyenLieu
    {
        public string IdNL { get; set; }
        public string TenNL { get; set; }
        public decimal SoLuongTon { get; set; }
        public string DonVi { get; set; }
        public DateTime? HanSuDung { get; set; }

        public virtual ICollection<DinhLuongCongThuc> DinhLuongCongThucs { get; set; }
        public virtual ICollection<NhaCungCap> NhaCungCaps { get; set; }  // Many-to-Many

        public NguyenLieu()
        {
            DinhLuongCongThucs = new List<DinhLuongCongThuc>();
            NhaCungCaps = new List<NhaCungCap>();
        }
    }
}
