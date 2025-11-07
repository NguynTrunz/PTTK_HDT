using MilkTeaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MilkTeaAPI.Services
{
    public class QuanLyHoaDon
    {
        private readonly ApplicationDbContext _context;

        public QuanLyHoaDon(ApplicationDbContext context)
        {
            _context = context;
        }

        // Xử lý thanh toán: tạo hóa đơn mới dựa trên đơn hàng
        public async Task<HoaDon> XuLyThanhToanAsync(DonHang donHang, string phuongThuc)
        {
            if (donHang == null)
                throw new ArgumentNullException(nameof(donHang));

            var hoaDon = new HoaDon
            {
                MaHD = "HD" + DateTime.Now.Ticks,
                IdDonHang = donHang.IdDH,
                PhuongThuc = phuongThuc,
                SoTien = donHang.TongTien,
                Ngay = DateTime.Now
            };

            await LuuGiaoDichAsync(hoaDon);
            return hoaDon;
        }

        // Lưu hóa đơn vào cơ sở dữ liệu
        public async Task LuuGiaoDichAsync(HoaDon hoaDon)
        {
            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();
        }

        // Lấy tất cả hóa đơn
        public async Task<IEnumerable<HoaDon>> LayTatCaAsync()
        {
            return await _context.HoaDons
                .OrderByDescending(hd => hd.Ngay)
                .ToListAsync();
        }

        // Tìm hóa đơn theo mã
        public async Task<HoaDon?> LayTheoMaAsync(string maHD)
        {
            return await _context.HoaDons.FindAsync(maHD);
        }

        // Tìm hóa đơn theo ID đơn hàng
        public async Task<HoaDon?> LayTheoDonHangAsync(string idDonHang)
        {
            return await _context.HoaDons
                .FirstOrDefaultAsync(hd => hd.IdDonHang == idDonHang);
        }
    }
}