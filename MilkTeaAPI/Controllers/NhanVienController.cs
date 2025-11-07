using Microsoft.AspNetCore.Mvc;
using MilkTeaAPI.Models;
using MilkTeaAPI.Services;

namespace MilkTeaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NhanVienController : ControllerBase
    {
        private readonly QuanLyNhanVien _service;

        // ✅ Dependency Injection
        public NhanVienController(QuanLyNhanVien service)
        {
            _service = service;
        }

        /// <summary>
        /// Lấy tất cả nhân viên
        /// GET: api/NhanVien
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
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Lấy nhân viên theo ID
        /// GET: api/NhanVien/NV001
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> LayTheoId(string id)
        {
            try
            {
                var nv = await _service.TimKiem(id);
                if (nv == null)
                    return NotFound(new { message = $"Không tìm thấy nhân viên {id}" });

                return Ok(nv);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Thêm nhân viên mới
        /// POST: api/NhanVien
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Them([FromBody] NhanVien nhanVien)
        {
            try
            {
                var result = await _service.Them(nhanVien);
                return CreatedAtAction(nameof(LayTheoId), new { id = result.IdNV }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Cập nhật nhân viên
        /// PUT: api/NhanVien/NV001
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Sua(string id, [FromBody] NhanVien nhanVien)
        {
            try
            {
                var result = await _service.Sua(id, nhanVien);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Xóa nhân viên
        /// DELETE: api/NhanVien/NV001
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Xoa(string id)
        {
            try
            {
                var result = await _service.Xoa(id);
                if (!result)
                    return NotFound(new { message = $"Không tìm thấy nhân viên {id}" });

                return Ok(new { message = "Xóa nhân viên thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Cập nhật ca làm việc
        /// PUT: api/NhanVien/NV001/ca-lam
        /// </summary>
        [HttpPut("{id}/ca-lam")]
        public async Task<IActionResult> CapNhatCaLam(string id, [FromBody] string caLam)
        {
            try
            {
                var result = await _service.QuanLyCaLam(id, caLam);
                if (!result)
                    return NotFound(new { message = $"Không tìm thấy nhân viên {id}" });

                return Ok(new { message = "Cập nhật ca làm thành công" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Tính lương + thưởng
        /// GET: api/NhanVien/NV001/luong-thuong?soGioLamThem=10
        /// </summary>
        [HttpGet("{id}/luong-thuong")]
        public async Task<IActionResult> TinhLuongThuong(string id, [FromQuery] float soGioLamThem = 0)
        {
            try
            {
                var luong = await _service.TinhLuongThuong(id, soGioLamThem);
                return Ok(new { IdNV = id, SoGioLamThem = soGioLamThem, TongLuong = luong });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Lấy nhân viên theo ca làm
        /// GET: api/NhanVien/ca-lam/Ca 1 (6h-14h)
        /// </summary>
        [HttpGet("ca-lam/{caLam}")]
        public async Task<IActionResult> LayTheoCaLam(string caLam)
        {
            try
            {
                var result = await _service.LayTheoCaLam(caLam);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }

        /// <summary>
        /// Tìm kiếm nhân viên theo tên
        /// GET: api/NhanVien/search?keyword=Phạm
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> TimKiemTheoTen([FromQuery] string keyword)
        {
            try
            {
                var result = await _service.TimKiemTheoTen(keyword);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Có lỗi xảy ra", error = ex.Message });
            }
        }
    }
}