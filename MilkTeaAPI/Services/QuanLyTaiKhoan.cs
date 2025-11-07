using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLyTaiKhoan : IQuanLy<TaiKhoan>
    {
        private readonly ApplicationDbContext _context;

        public QuanLyTaiKhoan(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaiKhoan>> GetAllAsync()
        {
            return await _context.TaiKhoans
                .OrderBy(tk => tk.TenTK)
                .ToListAsync();
        }

        public async Task<TaiKhoan?> GetByIdAsync(string id)
        {
            return await _context.TaiKhoans.FindAsync(id);
        }

        public async Task<TaiKhoan> CreateAsync(TaiKhoan entity)
        {
            // TODO: Hash password trước khi lưu
            _context.TaiKhoans.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<TaiKhoan> UpdateAsync(string id, TaiKhoan entity)
        {
            var existing = await _context.TaiKhoans.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Không tìm thấy tài khoản {id}");

            existing.TenTK = entity.TenTK;
            existing.DiaChi = entity.DiaChi;
            existing.SoDienThoai = entity.SoDienThoai;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.TaiKhoans.FindAsync(id);
            if (entity == null) return false;

            _context.TaiKhoans.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaiKhoan>> SearchAsync(string keyword)
        {
            return await _context.TaiKhoans
                .Where(tk => tk.TenTK.Contains(keyword) ||
                            tk.TenDangNhap.Contains(keyword))
                .ToListAsync();
        }

        public async Task<bool> KhoaTaiKhoanAsync(string id)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return false;

            taiKhoan.BiKhoa = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MoKhoaTaiKhoanAsync(string id)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return false;

            taiKhoan.BiKhoa = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
