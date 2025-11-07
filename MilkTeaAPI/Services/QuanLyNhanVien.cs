using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLyNhanVien : IQuanLy<NhanVien>
    {
        private readonly ApplicationDbContext _context;

        public QuanLyNhanVien(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NhanVien>> GetAllAsync()
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .OrderBy(nv => nv.TaiKhoan!.TenTK)
                .ToListAsync();
        }

        public async Task<NhanVien?> GetByIdAsync(string id)
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Include(nv => nv.DonHangs)
                .FirstOrDefaultAsync(nv => nv.IdTK == id);
        }

        public async Task<NhanVien> CreateAsync(NhanVien entity)
        {
            _context.NhanViens.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<NhanVien> UpdateAsync(string id, NhanVien entity)
        {
            var existing = await _context.NhanViens.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Không tìm thấy nhân viên {id}");

            existing.ChucVu = entity.ChucVu;
            existing.CaLam = entity.CaLam;
            existing.Luong = entity.Luong;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.NhanViens.FindAsync(id);
            if (entity == null) return false;

            _context.NhanViens.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NhanVien>> SearchAsync(string keyword)
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Where(nv => nv.TaiKhoan!.TenTK.Contains(keyword) ||
                            nv.ChucVu!.Contains(keyword))
                .ToListAsync();
        }

        public async Task<bool> QuanLyCaLamAsync(string IdTK, string caLam)
        {
            var nhanVien = await _context.NhanViens.FindAsync(IdTK);
            if (nhanVien == null) return false;

            nhanVien.CaLam = caLam;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> TinhLuongThuongAsync(string IdTK)
        {
            var nhanVien = await GetByIdAsync(IdTK);
            if (nhanVien == null) return 0;

            var luongCoBan = nhanVien.Luong ?? 0;
            var soDonHangThangNay = await _context.DonHangs
                .Where(d => d.IdTK == IdTK &&
                           d.NgayDat.Month == DateTime.Now.Month &&
                           d.NgayDat.Year == DateTime.Now.Year)
                .CountAsync();

            // Thưởng 50k cho mỗi 10 đơn hàng
            var thuong = (soDonHangThangNay / 10) * 50000;
            return luongCoBan + thuong;
        }
    }
}
