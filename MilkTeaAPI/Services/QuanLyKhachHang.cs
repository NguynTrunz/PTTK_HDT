using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLyKhachHang : IQuanLy<KhachHang>
    {
        private readonly ApplicationDbContext _context;

        public QuanLyKhachHang(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<KhachHang>> GetAllAsync()
        {
            return await _context.KhachHangs
                .Include(kh => kh.TaiKhoan)
                .OrderByDescending(kh => kh.DiemTichLuy)
                .ToListAsync();
        }

        public async Task<KhachHang?> GetByIdAsync(string id)
        {
            return await _context.KhachHangs
                .Include(kh => kh.TaiKhoan)
                .Include(kh => kh.DonHangs)
                .FirstOrDefaultAsync(kh => kh.IdTK == id);
        }

        public async Task<KhachHang> CreateAsync(KhachHang entity)
        {
            _context.KhachHangs.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<KhachHang> UpdateAsync(string id, KhachHang entity)
        {
            var existing = await _context.KhachHangs.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Không tìm thấy khách hàng {id}");

            existing.DiemTichLuy = entity.DiemTichLuy;
            existing.LoaiKH = entity.LoaiKH;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.KhachHangs.FindAsync(id);
            if (entity == null) return false;

            _context.KhachHangs.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<KhachHang>> SearchAsync(string keyword)
        {
            return await _context.KhachHangs
                .Include(kh => kh.TaiKhoan)
                .Where(kh => kh.TaiKhoan!.TenTK.Contains(keyword) ||
                             kh.TaiKhoan.SoDienThoai!.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<DonHang>> XemLichSuMuaHangAsync(string IdTK)
        {
            return await _context.DonHangs
                .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                .Where(d => d.IdTK == IdTK)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }
    }
}
