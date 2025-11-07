using System;
using System.Collections.Generic;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Models
{
    public class TaiKhoan
    {
        public string IdTK { get; set; }
        public string TenTK { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public VaiTro VaiTro { get; set; }
        public bool BiKhoa { get; set; }
    }
}
