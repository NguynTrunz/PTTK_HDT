using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    public class Topping : SanPham
    {
        public List<Topping> DanhSachTopping { get; set; }

        public Topping()
        {
            DanhSachTopping = new List<Topping>();
        }
    }
}
