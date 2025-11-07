using System;
using System.Collections.Generic;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Models
{
    public class ThucUong : SanPham
    {
        public SizeThucUong Size { get; set; }
        public MucDo Duong { get; set; }
        public MucDo Da { get; set; }

        public ThucUong()
        {
            // Mặc định
            Size = SizeThucUong.M;
            Duong = MucDo.Vua;
            Da = MucDo.Vua;
        }

        public void ChonSize(SizeThucUong size) => Size = size;
        public void ChonMucDuong(MucDo duong) => Duong = duong;
        public void ChonMucDa(MucDo da) => Da = da;
    }
}
