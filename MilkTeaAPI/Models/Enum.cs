using System;
using System.Collections.Generic;

namespace MilkTeaAPI.Models
{
    namespace MilkTeaAPI.Models
    {
        public class Enum
        {
            // Loại sản phẩm
            public enum LoaiSanPham
            {
                ThucUong,
                Topping
            }

            // Trạng thái đơn hàng
            public enum TrangThaiDonHang
            {
                ChoXacNhan,
                DangChuanBi,
                HoanThanh,
                DaHuy
            }

            // ✨ Loại khách hàng (membership) ✨
            public enum LoaiKhachHang
            {
                Dong,       // Đồng - Khách hàng mới
                Bac,        // Bạc - Khách hàng thân thiết
                Vang,       // Vàng - Khách hàng VIP
                KimCuong    // Kim Cương - Khách hàng VVIP
            }

            // Vai trò tài khoản
            public enum VaiTro
            {
                QuanLy,
                NhanVien,
                KhachHang
            }

            // Size thức uống
            public enum SizeThucUong
            {
                S,      // Small
                M,      // Medium
                L       // Large
            }

            // Mức độ đường/đá
            public enum MucDo
            {
                Khong = 0,      // 0%
                It = 50,        // 50%
                Vua = 100,      // 100% (mặc định)
                Nhieu = 150     // 150%
            }
        }
    }
}