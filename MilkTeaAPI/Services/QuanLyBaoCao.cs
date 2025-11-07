using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLyBaoCao
    {
        private readonly ApplicationDbContext _context;

        public QuanLyBaoCao(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> BaoCaoDoanhThuAsync(DateTime tuNgay, DateTime denNgay)
        {
            return await _context.DonHangs
                .Where(d => d.NgayDat >= tuNgay &&
                            d.NgayDat <= denNgay &&
                            d.TrangThai == "HoanThanh")
                .SumAsync(d => d.TongTien ?? 0);
        }

        public async Task<IEnumerable<object>> ThongKeSPBanChayAsync(int top = 10)
        {
            return await _context.ChiTietDonHangs
                .Include(ct => ct.SanPham)
                .Include(ct => ct.DonHang)
                .Where(ct => ct.DonHang!.TrangThai == "HoanThanh")
                .GroupBy(ct => new { ct.IdSP, ct.SanPham!.TenSP })
                .Select(g => new
                {
                    IdSP = g.Key.IdSP,
                    TenSP = g.Key.TenSP,
                    SoLuongBan = g.Sum(ct => ct.SoLuong),
                    DoanhThu = g.Sum(ct => ct.ThanhTien)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(top)
                .ToListAsync();
        }

        public async Task<IEnumerable<NguyenLieu>> BaoCaoTonKhoAsync()
        {
            return await _context.NguyenLieus
                .OrderBy(nl => nl.SoLuongTon)
                .ToListAsync();
        }

        public async Task<decimal> BaoCaoChiPhiAsync(DateTime tuNgay, DateTime denNgay)
        {
            // Tính tổng chi phí nhập nguyên liệu (giả định có bảng PhieuNhap)
            // Đây là ví dụ đơn giản
            var tongLuong = await _context.NhanViens.SumAsync(nv => nv.Luong ?? 0);
            return tongLuong;
        }
    }
}
