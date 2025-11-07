using Microsoft.AspNetCore.Mvc;
using MilkTeaAPI.Models;
using MilkTeaAPI.Services;
using static MilkTeaAPI.Models.MilkTeaAPI.Models.Enum;

namespace MilkTeaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonHangController : ControllerBase
    {
        private readonly QuanLyDonHang _service;

        // ✅ Dependency Injection
        public DonHangController(QuanLyDonHang service)
        {
            _service = service;
        }

        /// <summary>
        /// Lấy tất cả đơn hàng
        /// GET: api/DonHang
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> LayTatCa()
        {
            try
            {
                var result = await _service.LayTatCa();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra khi lấy danh sách đơn hàng", error = ex.Message });
            }
        }

        /// <summary>
        /// Lấy đơn hàng theo ID
        /// GET: api/DonHang/DH001
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> LayTheoId(string id)
        {
            try
            {
                var dh = await _service.TimKiem(id);
                if (dh == null)
                    return NotFound(new { message = $"Không tìm thấy đơn hàng {id}" });

                return Ok(dh);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy đơn hàng", error = ex.Message });
            }
        }

        /// <summary>
        /// Thêm đơn hàng mới
        /// POST: api/DonHang
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Them([FromBody] DonHang donHang)
        {
            try
            {
                var result = await _service.Them(donHang);
                return CreatedAtAction(nameof(LayTheoId), new { id = result.IdDH }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi thêm đơn hàng", error = ex.Message });
            }
        }

        /// <summary>
        /// Cập nhật đơn hàng
        /// PUT: api/DonHang/DH001
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Sua(string id, [FromBody] DonHang donHang)
        {
            try
            {
                var result = await _service.Sua(id, donHang);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra khi cập nhật", error = ex.Message });
            }
        }

        /// <summary>
        /// Xóa đơn hàng
        /// DELETE: api/DonHang/DH001
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Xoa(string id)
        {
            try
            {
                var result = await _service.Xoa(id);
                if (!result)
                    return NotFound(new { message = $"Không tìm thấy đơn hàng {id}" });

                return Ok(new { message = "Xóa đơn hàng thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi xóa đơn hàng", error = ex.Message });
            }
        }

        /// <summary>
        /// Cập nhật trạng thái đơn hàng
        /// PUT: api/DonHang/DH001/trang-thai
        /// </summary>
        [HttpPut("{id}/trang-thai")]
        public async Task<IActionResult> CapNhatTrangThai(string id, [FromBody] TrangThaiDonHang trangThai)
        {
            try
            {
                var result = await _service.CapNhatTrangThai(id, trangThai);
                if (!result)
                    return NotFound(new { message = $"Không tìm thấy đơn hàng {id}" });

                return Ok(new { message = "Cập nhật trạng thái đơn hàng thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi cập nhật trạng thái", error = ex.Message });
            }
        }

        /// <summary>
        /// Áp dụng khuyến mãi cho đơn hàng
        /// POST: api/DonHang/DH001/ap-khuyen-mai
        /// </summary>
        [HttpPost("{id}/ap-khuyen-mai")]
        public async Task<IActionResult> ApKhuyenMai(string id, [FromBody] KhuyenMai khuyenMai)
        {
            try
            {
                var dh = await _service.TimKiem(id);
                if (dh == null)
                    return NotFound(new { message = $"Không tìm thấy đơn hàng {id}" });

                await _service.ApKhuyenMai(dh, khuyenMai);
                return Ok(new { message = "Áp dụng khuyến mãi thành công", DonHang = dh });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi áp khuyến mãi", error = ex.Message });
            }
        }
    }
}
