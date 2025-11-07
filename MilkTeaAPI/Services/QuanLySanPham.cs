using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLySanPham : IQuanLy<SanPham>
    {
        private readonly ApplicationDbContext _context;

        public QuanLySanPham(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SanPham>> GetAllAsync()
        {
            return await _context.SanPhams
                .OrderBy(sp => sp.TenSP)
                .ToListAsync();
        }

        public async Task<SanPham?> GetByIdAsync(string id)
        {
            return await _context.SanPhams
                .Include(sp => sp.DinhLuongCongThucs)
                    .ThenInclude(dl => dl.NguyenLieu)
                .FirstOrDefaultAsync(sp => sp.IdSP == id);
        }

        public async Task<T> CreateAsync(SanPham entity)
        {
            // Validate ID không trùng
            var exists = await _context.SanPhams.AnyAsync(sp => sp.IdSP == entity.IdSP);
            if (exists)
            {
                throw new InvalidOperationException($"Mã sản phẩm {entity.IdSP} đã tồn tại");
            }

            _context.SanPhams.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<SanPham> UpdateAsync(string id, SanPham entity)
        {
            var existing = await _context.SanPhams.FindAsync(id);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm {id}");
            }

            // Cập nhật properties
            existing.TenSP = entity.TenSP;
            existing.GiaSP = entity.GiaSP;
            existing.LoaiSP = entity.LoaiSP;
            existing.MoTa = entity.MoTa;
            existing.TinhTrang = entity.TinhTrang;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.SanPhams.FindAsync(id);
            if (entity == null) return false;

            _context.SanPhams.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SanPham>> SearchAsync(string keyword)
        {
            return await _context.SanPhams
                .Where(sp => sp.TenSP.Contains(keyword) ||
                            sp.IdSP.Contains(keyword) ||
                            (sp.MoTa != null && sp.MoTa.Contains(keyword)))
                .ToListAsync();
        }

        // ===== Các phương thức riêng cho Sản phẩm =====

        /// <summary>
        /// Lấy danh sách sản phẩm theo loại (ThucUong/Topping)
        /// </summary>
        public async Task<IEnumerable<SanPham>> GetByLoaiAsync(string loaiSP)
        {
            return await _context.SanPhams
                .Where(sp => sp.LoaiSP == loaiSP && sp.TinhTrang)
                .ToListAsync();
        }

        /// <summary>
        /// Cập nhật tình trạng sản phẩm (còn/hết hàng)
        /// </summary>
        public async Task<bool> UpdateTinhTrangAsync(string id, bool tinhTrang)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return false;

            sanPham.TinhTrang = tinhTrang;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Lấy danh sách sản phẩm đang kinh doanh
        /// </summary>
        public async Task<IEnumerable<SanPham>> GetSanPhamKinhDoanhAsync()
        {
            return await _context.SanPhams
                .Where(sp => sp.TinhTrang == true)
                .OrderBy(sp => sp.TenSP)
                .ToListAsync();
        }

        /// <summary>
        /// Kiểm tra sản phẩm có đủ nguyên liệu để làm không
        /// </summary>
        public async Task<bool> KiemTraNguyenLieuAsync(string idSP, int soLuong)
        {
            var dinhLuongs = await _context.DinhLuongCongThucs
                .Include(dl => dl.NguyenLieu)
                .Where(dl => dl.IdSP == idSP)
                .ToListAsync();

            foreach (var dl in dinhLuongs)
            {
                var soLuongCanDung = dl.SoLuongTieuHao * soLuong;
                if (dl.NguyenLieu!.SoLuongTon < soLuongCanDung)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
