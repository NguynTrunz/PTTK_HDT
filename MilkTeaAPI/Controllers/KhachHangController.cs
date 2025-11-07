using Microsoft.AspNetCore.Mvc;
using MilkTeaAPI.Models;
using MilkTeaAPI.Services;

namespace MilkTeaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhachHangController : ControllerBase
    {
        private readonly QuanLyKhachHang _quanLyKhachHang;

        public KhachHangController(QuanLyKhachHang quanLyKhachHang)
        {
            _quanLyKhachHang = quanLyKhachHang;
        }

        /// <summary>
        /// Lấy danh sách tất cả khách hàng
        /// GET: api/KhachHang
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<KhachHangResponse>>>> GetAll()
        {
            try
            {
                var dsKhachHang = await _quanLyKhachHang.GetAllAsync();
                var response = dsKhachHang.Select(kh => new KhachHangResponse
                {
                    IdTK = kh.IdTK,
                    TenKH = kh.TenKH,
                    DiaChi = kh.DiaChi,
                    SoDienThoai = kh.SoDienThoai,
                    Email = kh.Email,
                    DiemTichLuy = kh.DiemTichLuy
                });

                return Ok(ApiResponse<IEnumerable<KhachHangResponse>>.SuccessResponse(
                    response, "Lấy danh sách khách hàng thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<KhachHangResponse>>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Lấy thông tin khách hàng theo ID
        /// GET: api/KhachHang/KH001
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<KhachHangResponse>>> GetById(string id)
        {
            try
            {
                var khachHang = await _quanLyKhachHang.GetByIdAsync(id);
                if (khachHang == null)
                    return NotFound(ApiResponse<KhachHangResponse>.ErrorResponse($"Không tìm thấy khách hàng {id}"));

                var response = new KhachHangResponse
                {
                    IdTK = khachHang.IdTK,
                    TenKH = khachHang.TenKH,
                    DiaChi = khachHang.DiaChi,
                    SoDienThoai = khachHang.SoDienThoai,
                    Email = khachHang.Email,
                    DiemTichLuy = khachHang.DiemTichLuy
                };

                return Ok(ApiResponse<KhachHangResponse>.SuccessResponse(
                    response, "Lấy thông tin khách hàng thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<KhachHangResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Thêm khách hàng mới
        /// POST: api/KhachHang
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<KhachHangResponse>>> Create([FromBody] CreateKhachHangRequest request)
        {
            try
            {
                var khachHang = new KhachHang
                {
                    IdTK = request.IdTK,
                    TenKH = request.TenKH,
                    DiaChi = request.DiaChi,
                    SoDienThoai = request.SoDienThoai,
                    Email = request.Email,
                    DiemTichLuy = request.DiemTichLuy
                };

                var created = await _quanLyKhachHang.CreateAsync(khachHang);

                var response = new KhachHangResponse
                {
                    IdTK = created.IdTK,
                    TenKH = created.TenKH,
                    DiaChi = created.DiaChi,
                    SoDienThoai = created.SoDienThoai,
                    Email = created.Email,
                    DiemTichLuy = created.DiemTichLuy
                };

                return CreatedAtAction(nameof(GetById), new { id = created.IdTK },
                    ApiResponse<KhachHangResponse>.SuccessResponse(response, "Thêm khách hàng thành công"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<KhachHangResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<KhachHangResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Cập nhật thông tin khách hàng
        /// PUT: api/KhachHang/KH001
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<KhachHangResponse>>> Update(string id, [FromBody] UpdateKhachHangRequest request)
        {
            try
            {
                var khachHang = new KhachHang
                {
                    TenKH = request.TenKH,
                    DiaChi = request.DiaChi,
                    SoDienThoai = request.SoDienThoai,
                    Email = request.Email,
                    DiemTichLuy = request.DiemTichLuy
                };

                var updated = await _quanLyKhachHang.UpdateAsync(id, khachHang);

                var response = new KhachHangResponse
                {
                    IdTK = updated.IdTK,
                    TenKH = updated.TenKH,
                    DiaChi = updated.DiaChi,
                    SoDienThoai = updated.SoDienThoai,
                    Email = updated.Email,
                    DiemTichLuy = updated.DiemTichLuy
                };

                return Ok(ApiResponse<KhachHangResponse>.SuccessResponse(
                    response, "Cập nhật thông tin khách hàng thành công"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<KhachHangResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<KhachHangResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Xóa khách hàng
        /// DELETE: api/KhachHang/KH001
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(string id)
        {
            try
            {
                var result = await _quanLyKhachHang.DeleteAsync(id);
                if (!result)
                    return NotFound(ApiResponse<bool>.ErrorResponse($"Không tìm thấy khách hàng {id}"));

                return Ok(ApiResponse<bool>.SuccessResponse(true, "Xóa khách hàng thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Xem lịch sử mua hàng của khách hàng
        /// GET: api/KhachHang/KH001/lich-su-mua-hang
        /// </summary>
        [HttpGet("{id}/lich-su-mua-hang")]
        public async Task<ActionResult<ApiResponse<IEnumerable<DonHangResponse>>>> GetPurchaseHistory(string id)
        {
            try
            {
                var lichSu = await _quanLyKhachHang.GetPurchaseHistoryAsync(id);
                var response = lichSu.Select(dh => new DonHangResponse
                {
                    IdDH = dh.IdDH,
                    NgayDat = dh.NgayDat,
                    TongTien = dh.TongTien,
                    TrangThai = dh.TrangThai
                });

                return Ok(ApiResponse<IEnumerable<DonHangResponse>>.SuccessResponse(
                    response, "Lấy lịch sử mua hàng thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<DonHangResponse>>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }
    }