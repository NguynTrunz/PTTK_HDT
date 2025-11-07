using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MilkTeaAPI.Services
{
    public class QuanLyKhuyenMai : IQuanLy<KhuyenMai>
    {
        private readonly ApplicationDbContext _context;

        public QuanLyKhuyenMai(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ danh sách khuyến mãi
        public async Task<IEnumerable<KhuyenMai>> GetAllAsync()
        {
            return await _context.KhuyenMais
                .Where(km => km.NgayKetThuc >= DateTime.Now)
                .ToListAsync();
        }

        // Lấy khuyến mãi theo ID
        public async Task<KhuyenMai?> GetByIdAsync(string id)
        {
            return await _context.KhuyenMais.FindAsync(id);
        }

        // Thêm khuyến mãi mới
        public async Task<KhuyenMai> CreateAsync(KhuyenMai entity)
        {
            // Nếu ngày kết thúc < ngày bắt đầu thì không hợp lệ
            if (entity.NgayKetThuc < entity.NgayBatDau)
                throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu");

            _context.KhuyenMais.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        // Cập nhật thông tin khuyến mãi
        public async Task<KhuyenMai> UpdateAsync(string id, KhuyenMai entity)
        {
            var existing = await _context.KhuyenMais.FindAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Không tìm thấy khuyến mãi {id}");

            existing.TenKM = entity.TenKM;
            existing.PhanTramGiam = entity.PhanTramGiam;
            existing.NgayBatDau = entity.NgayBatDau;
            existing.NgayKetThuc = entity.NgayKetThuc;

            await _context.SaveChangesAsync();
            return existing;
        }

        // Xóa khuyến mãi
        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.KhuyenMais.FindAsync(id);
            if (entity == null) return false;

            _context.KhuyenMais.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        // Tìm kiếm khuyến mãi theo tên
        public async Task<IEnumerable<KhuyenMai>> SearchAsync(string keyword)
        {
            return await _context.KhuyenMais
                .Where(km => km.TenKM.Contains(keyword))
                .ToListAsync();
        }

        // Kiểm tra khuyến mãi còn hiệu lực không
        public async Task<IEnumerable<KhuyenMai>> LayKhuyenMaiConHieuLucAsync()
        {
            var today = DateTime.Now.Date;
            return await _context.KhuyenMais
                .Where(km => km.NgayBatDau <= today && km.NgayKetThuc >= today)
                .ToListAsync();
        }
    }
}
