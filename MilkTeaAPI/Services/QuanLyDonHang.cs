using MilkTea_API.Interfaces;
using MilkTeaAPI.Models;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Services
{
    public class QuanLyDonHang : IQuanLy<DonHang>
    {
        private readonly ApplicationDbContext _context;
        private readonly QuanLyKho _quanLyKho;

        public QuanLyDonHang(ApplicationDbContext context, QuanLyKho quanLyKho)
        {
            _context = context;
            _quanLyKho = quanLyKho;
        }

        public async Task<IEnumerable<DonHang>> GetAllAsync()
        {
            return await _context.DonHangs
                .Include(d => d.KhachHang).ThenInclude(k => k!.TaiKhoan)
                .Include(d => d.NhanVien).ThenInclude(n => n!.TaiKhoan)
                .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        public async Task<DonHang?> GetByIdAsync(string id)
        {
            return await _context.DonHangs
                .Include(d => d.KhachHang).ThenInclude(k => k!.TaiKhoan)
                .Include(d => d.NhanVien).ThenInclude(n => n!.TaiKhoan)
                .Include(d => d.ChiTietDonHangs).ThenInclude(ct => ct.SanPham)
                .Include(d => d.KhuyenMai)
                .FirstOrDefaultAsync(d => d.IdDH == id);
        }

        public async Task<DonHang> CreateAsync(DonHang entity)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Tạo ID tự động
                entity.IdDH = await TaoIdDonHangMoiAsync();

                // 2. Kiểm tra nguyên liệu
                if (!await _quanLyKho.KiemTraNguyenLieuDuDungAsync(entity))
                {
                    throw new InvalidOperationException("Không đủ nguyên liệu để thực hiện đơn hàng");
                }

                // 3. Tính tổng tiền
                entity.TongTien = TinhTongTien(entity);

                // 4. Áp dụng khuyến mãi nếu có
                if (!string.IsNullOrEmpty(entity.IdKM))
                {
                    entity.TongTien = await ApDungKhuyenMaiAsync(entity.TongTien.Value, entity.IdKM);
                }

                // 5. Lưu đơn hàng
                _context.DonHangs.Add(entity);
                await _context.SaveChangesAsync();

                // 6. Trừ kho nguyên liệu
                await _quanLyKho.TuDongTruKhoAsync(entity);

                // 7. Tích điểm cho khách hàng
                if (!string.IsNullOrEmpty(entity.IdKH))
                {
                    await TichDiemKhachHangAsync(entity.IdKH, entity.TongTien.Value);
                }

                await transaction.CommitAsync();
                return entity;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DonHang> UpdateAsync(string id, DonHang entity)
        {
            var existing = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.IdDH == id);

            if (existing == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng {id}");
            }

            // Chỉ cho phép cập nhật một số trường
            existing.TrangThai = entity.TrangThai;
            existing.GhiChu = entity.GhiChu;
            existing.HinhThucThanhToan = entity.HinhThucThanhToan;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return false;

            // Chỉ cho phép xóa đơn hàng chưa xử lý
            if (donHang.TrangThai != TrangThaiDonHang.ChoXacNhan)
            {
                throw new InvalidOperationException("Không thể xóa đơn hàng đã được xử lý");
            }

            _context.DonHangs.Remove(donHang);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<DonHang>> SearchAsync(string keyword)
        {
            return await _context.DonHangs
                .Include(d => d.KhachHang).ThenInclude(k => k!.TaiKhoan)
                .Where(d => d.IdDH.Contains(keyword) ||
                           (d.KhachHang != null && d.KhachHang.TaiKhoan!.TenTK.Contains(keyword)))
                .ToListAsync();
        }

        // ===== Các phương thức riêng =====

        /// <summary>
        /// Cập nhật trạng thái đơn hàng
        /// </summary>
        public async Task<bool> CapNhatTrangThaiAsync(string idDH, string trangThaiMoi)
        {
            var donHang = await _context.DonHangs.FindAsync(idDH);
            if (donHang == null) return false;

            // Validate luồng trạng thái
            if (!KiemTraLuongTrangThai(donHang.TrangThai, trangThaiMoi))
            {
                throw new InvalidOperationException($"Không thể chuyển từ '{donHang.TrangThai}' sang '{trangThaiMoi}'");
            }

            donHang.TrangThai = trangThaiMoi;
            await _context.SaveChangesAsync();

            // Nếu hoàn thành, tạo hóa đơn
            if (trangThaiMoi == "HoanThanh")
            {
                await TaoHoaDonAsync(donHang);
            }

            return true;
        }

        /// <summary>
        /// Áp dụng khuyến mãi cho đơn hàng
        /// </summary>
        public async Task<bool> ApKhuyenMaiAsync(string idDH, string idKM)
        {
            var donHang = await _context.DonHangs.FindAsync(idDH);
            if (donHang == null) return false;

            var khuyenMai = await _context.KhuyenMais.FindAsync(idKM);
            if (khuyenMai == null) return false;

            // Kiểm tra thời gian khuyến mãi
            var now = DateTime.Now;
            if (now < khuyenMai.NgayBatDau || now > khuyenMai.NgayKetThuc)
            {
                throw new InvalidOperationException("Khuyến mãi đã hết hạn hoặc chưa bắt đầu");
            }

            donHang.IdKM = idKM;
            donHang.TongTien = await ApDungKhuyenMaiAsync(donHang.TongTien!.Value, idKM);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Lấy đơn hàng theo trạng thái
        /// </summary>
        public async Task<IEnumerable<DonHang>> GetByTrangThaiAsync(string trangThai)
        {
            return await _context.DonHangs
                .Include(d => d.KhachHang).ThenInclude(k => k!.TaiKhoan)
                .Include(d => d.NhanVien).ThenInclude(n => n!.TaiKhoan)
                .Where(d => d.TrangThai == trangThai)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
        }

        /// <summary>
        /// In hóa đơn
        /// </summary>
        public async Task<HoaDon> InHoaDonAsync(string idDH)
        {
            var donHang = await GetByIdAsync(idDH);
            if (donHang == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy đơn hàng {idDH}");
            }

            if (donHang.TrangThai != "HoanThanh")
            {
                throw new InvalidOperationException("Chỉ có thể in hóa đơn cho đơn hàng đã hoàn thành");
            }

            return await TaoHoaDonAsync(donHang);
        }

        // ===== Private Methods =====

        private async Task<string> TaoIdDonHangMoiAsync()
        {
            var lastDH = await _context.DonHangs
                .OrderByDescending(d => d.IdDH)
                .FirstOrDefaultAsync();

            if (lastDH == null) return "DH001";

            var num = int.Parse(lastDH.IdDH.Substring(2)) + 1;
            return $"DH{num:D3}";
        }

        private decimal TinhTongTien(DonHang donHang)
        {
            if (donHang.ChiTietDonHangs == null || !donHang.ChiTietDonHangs.Any())
            {
                return 0;
            }

            return donHang.ChiTietDonHangs.Sum(ct => ct.ThanhTien);
        }

        private async Task<decimal> ApDungKhuyenMaiAsync(decimal tongTien, string idKM)
        {
            var khuyenMai = await _context.KhuyenMais.FindAsync(idKM);
            if (khuyenMai == null) return tongTien;

            var giamGia = tongTien * (khuyenMai.PhanTramGiam / 100);
            return tongTien - giamGia;
        }

        private async Task TichDiemKhachHangAsync(string idKH, decimal tongTien)
        {
            var khachHang = await _context.KhachHangs.FindAsync(idKH);
            if (khachHang == null) return;

            // Quy đổi: 1 điểm = 1000đ
            var diemTichLuy = (int)(tongTien / 1000);
            khachHang.DiemTichLuy += diemTichLuy;

            // Nâng hạng khách hàng
            if (khachHang.DiemTichLuy >= 1000)
                khachHang.LoaiKH = "KimCuong";
            else if (khachHang.DiemTichLuy >= 500)
                khachHang.LoaiKH = "Vang";
            else if (khachHang.DiemTichLuy >= 100)
                khachHang.LoaiKH = "Bac";

            await _context.SaveChangesAsync();
        }

        private bool KiemTraLuongTrangThai(string trangThaiHienTai, string trangThaiMoi)
        {
            var luongHopLe = new Dictionary<string, List<string>>
            {
                { "ChoXacNhan", new List<string> { "DangChuanBi", "DaHuy" } },
                { "DangChuanBi", new List<string> { "HoanThanh", "DaHuy" } },
                { "HoanThanh", new List<string>() },
                { "DaHuy", new List<string>() }
            };

            return luongHopLe.ContainsKey(trangThaiHienTai) &&
                   luongHopLe[trangThaiHienTai].Contains(trangThaiMoi);
        }

        private async Task<HoaDon> TaoHoaDonAsync(DonHang donHang)
        {
            // Kiểm tra đã có hóa đơn chưa
            var existing = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdDonHang == donHang.IdDH);
            if (existing != null) return existing;

            var lastHD = await _context.HoaDons.OrderByDescending(h => h.MaHD).FirstOrDefaultAsync();
            var num = lastHD != null ? int.Parse(lastHD.MaHD.Substring(2)) + 1 : 1;

            var hoaDon = new HoaDon
            {
                MaHD = $"HD{num:D3}",
                IdDonHang = donHang.IdDH,
                PhuongThuc = donHang.HinhThucThanhToan,
                SoTien = donHang.TongTien ?? 0,
                Ngay = DateTime.Now
            };

            _context.HoaDons.Add(hoaDon);
            await _context.SaveChangesAsync();

            return hoaDon;
        }
    }
}
