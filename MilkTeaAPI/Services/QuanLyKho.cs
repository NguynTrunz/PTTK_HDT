using MilkTeaAPI.Models;

namespace MilkTeaAPI.Services
{
    public class QuanLyKho
    {
        private readonly ApplicationDbContext _context;
        private const decimal NGUONG_CANH_BAO = 10; // Cảnh báo khi nguyên liệu < 10 đơn vị

        public QuanLyKho(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== QUẢN LÝ NGUYÊN LIỆU =====

        /// <summary>
        /// Nhập kho nguyên liệu
        /// </summary>
        public async Task<bool> NhapKhoAsync(string idNL, decimal soLuong, string idNCC)
        {
            var nguyenLieu = await _context.NguyenLieus.FindAsync(idNL);
            if (nguyenLieu == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nguyên liệu {idNL}");
            }

            nguyenLieu.SoLuongTon += soLuong;
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Xuất kho nguyên liệu (sử dụng thủ công)
        /// </summary>
        public async Task<bool> XuatKhoAsync(string idNL, decimal soLuong)
        {
            var nguyenLieu = await _context.NguyenLieus.FindAsync(idNL);
            if (nguyenLieu == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nguyên liệu {idNL}");
            }

            if (nguyenLieu.SoLuongTon < soLuong)
            {
                throw new InvalidOperationException($"Không đủ {nguyenLieu.TenNL} trong kho");
            }

            nguyenLieu.SoLuongTon -= soLuong;
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Tự động trừ kho khi có đơn hàng
        /// </summary>
        public async Task TuDongTruKhoAsync(DonHang donHang)
        {
            if (donHang.ChiTietDonHangs == null) return;

            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                // Lấy công thức của sản phẩm
                var dinhLuongs = await _context.DinhLuongCongThucs
                    .Where(dl => dl.IdSP == chiTiet.IdSP)
                    .Include(dl => dl.NguyenLieu)
                    .ToListAsync();

                // Trừ nguyên liệu theo công thức
                foreach (var dinhLuong in dinhLuongs)
                {
                    var soLuongCanDung = dinhLuong.SoLuongTieuHao * chiTiet.SoLuong;
                    dinhLuong.NguyenLieu!.SoLuongTon -= soLuongCanDung;
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Kiểm tra nguyên liệu đủ để làm đơn hàng không
        /// </summary>
        public async Task<bool> KiemTraNguyenLieuDuDungAsync(DonHang donHang)
        {
            if (donHang.ChiTietDonHangs == null) return true;

            foreach (var chiTiet in donHang.ChiTietDonHangs)
            {
                var dinhLuongs = await _context.DinhLuongCongThucs
                    .Where(dl => dl.IdSP == chiTiet.IdSP)
                    .Include(dl => dl.NguyenLieu)
                    .ToListAsync();

                foreach (var dinhLuong in dinhLuongs)
                {
                    var soLuongCanDung = dinhLuong.SoLuongTieuHao * chiTiet.SoLuong;
                    if (dinhLuong.NguyenLieu!.SoLuongTon < soLuongCanDung)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Cảnh báo nguyên liệu sắp hết
        /// </summary>
        public async Task<IEnumerable<NguyenLieu>> CanhBaoHetHangAsync()
        {
            return await _context.NguyenLieus
                .Where(nl => nl.SoLuongTon <= NGUONG_CANH_BAO)
                .OrderBy(nl => nl.SoLuongTon)
                .ToListAsync();
        }

        /// <summary>
        /// Cảnh báo nguyên liệu sắp hết hạn (trong 7 ngày)
        /// </summary>
        public async Task<IEnumerable<NguyenLieu>> CanhBaoHetHanAsync()
        {
            var ngayGioiHan = DateTime.Now.AddDays(7);

            return await _context.NguyenLieus
                .Where(nl => nl.HanSuDung.HasValue && nl.HanSuDung.Value <= ngayGioiHan)
                .OrderBy(nl => nl.HanSuDung)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy danh sách tất cả nguyên liệu
        /// </summary>
        public async Task<IEnumerable<NguyenLieu>> GetAllNguyenLieuAsync()
        {
            return await _context.NguyenLieus
                .OrderBy(nl => nl.TenNL)
                .ToListAsync();
        }

        /// <summary>
        /// Thêm nguyên liệu mới
        /// </summary>
        public async Task<NguyenLieu> ThemNguyenLieuAsync(NguyenLieu nguyenLieu)
        {
            var exists = await _context.NguyenLieus.AnyAsync(nl => nl.IdNL == nguyenLieu.IdNL);
            if (exists)
            {
                throw new InvalidOperationException($"Mã nguyên liệu {nguyenLieu.IdNL} đã tồn tại");
            }

            _context.NguyenLieus.Add(nguyenLieu);
            await _context.SaveChangesAsync();
            return nguyenLieu;
        }

        /// <summary>
        /// Cập nhật thông tin nguyên liệu
        /// </summary>
        public async Task<NguyenLieu> CapNhatNguyenLieuAsync(string idNL, NguyenLieu nguyenLieu)
        {
            var existing = await _context.NguyenLieus.FindAsync(idNL);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nguyên liệu {idNL}");
            }

            existing.TenNL = nguyenLieu.TenNL;
            existing.SoLuongTon = nguyenLieu.SoLuongTon;
            existing.DonVi = nguyenLieu.DonVi;
            existing.HanSuDung = nguyenLieu.HanSuDung;

            await _context.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Xóa nguyên liệu
        /// </summary>
        public async Task<bool> XoaNguyenLieuAsync(string idNL)
        {
            var nguyenLieu = await _context.NguyenLieus.FindAsync(idNL);
            if (nguyenLieu == null) return false;

            _context.NguyenLieus.Remove(nguyenLieu);
            await _context.SaveChangesAsync();
            return true;
        }

        // ===== QUẢN LÝ NHÀ CUNG CẤP =====

        /// <summary>
        /// Lấy danh sách nhà cung cấp
        /// </summary>
        public async Task<IEnumerable<NhaCungCap>> GetAllNhaCungCapAsync()
        {
            return await _context.NhaCungCaps
                .Include(ncc => ncc.NguyenLieus)
                .OrderBy(ncc => ncc.TenNCC)
                .ToListAsync();
        }

        /// <summary>
        /// Thêm nhà cung cấp mới
        /// </summary>
        public async Task<NhaCungCap> ThemNhaCungCapAsync(NhaCungCap nhaCungCap)
        {
            var exists = await _context.NhaCungCaps.AnyAsync(ncc => ncc.IdNCC == nhaCungCap.IdNCC);
            if (exists)
            {
                throw new InvalidOperationException($"Mã nhà cung cấp {nhaCungCap.IdNCC} đã tồn tại");
            }

            _context.NhaCungCaps.Add(nhaCungCap);
            await _context.SaveChangesAsync();
            return nhaCungCap;
        }

        /// <summary>
        /// Cập nhật thông tin nhà cung cấp
        /// </summary>
        public async Task<NhaCungCap> CapNhatNhaCungCapAsync(string idNCC, NhaCungCap nhaCungCap)
        {
            var existing = await _context.NhaCungCaps.FindAsync(idNCC);
            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà cung cấp {idNCC}");
            }

            existing.TenNCC = nhaCungCap.TenNCC;
            existing.SoDienThoai = nhaCungCap.SoDienThoai;
            existing.DiaChi = nhaCungCap.DiaChi;
            existing.Email = nhaCungCap.Email;

            await _context.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Xóa nhà cung cấp
        /// </summary>
        public async Task<bool> XoaNhaCungCapAsync(string idNCC)
        {
            var ncc = await _context.NhaCungCaps.FindAsync(idNCC);
            if (ncc == null) return false;

            _context.NhaCungCaps.Remove(ncc);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Báo cáo tồn kho chi tiết
        /// </summary>
        public async Task<object> BaoCaoTonKhoAsync()
        {
            var nguyenLieus = await _context.NguyenLieus.ToListAsync();

            return new
            {
                TongSoLoai = nguyenLieus.Count,
                SapHetHang = nguyenLieus.Count(nl => nl.SoLuongTon <= NGUONG_CANH_BAO),
                SapHetHan = nguyenLieus.Count(nl =>
                    nl.HanSuDung.HasValue &&
                    nl.HanSuDung.Value <= DateTime.Now.AddDays(7)),
                ChiTiet = nguyenLieus.Select(nl => new
                {
                    nl.IdNL,
                    nl.TenNL,
                    nl.SoLuongTon,
                    nl.DonVi,
                    nl.HanSuDung,
                    TinhTrang = nl.SoLuongTon <= NGUONG_CANH_BAO ? "Sắp hết" :
                               nl.HanSuDung.HasValue && nl.HanSuDung.Value <= DateTime.Now.AddDays(7) ? "Sắp hết hạn" :
                               "Bình thường"
                })
            };
        }
    }
}
