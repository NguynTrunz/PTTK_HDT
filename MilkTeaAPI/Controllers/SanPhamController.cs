using Microsoft.AspNetCore.Mvc;
using MilkTeaAPI.Models;
using MilkTeaAPI.Services;

namespace MilkTeaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly QuanLySanPham _quanLySanPham;

        public SanPhamController(QuanLySanPham quanLySanPham)
        {
            _quanLySanPham = quanLySanPham;
        }

        /// <summary>
        /// Lấy tất cả sản phẩm
        /// GET: api/SanPham
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<SanPhamResponse>>>> GetAll()
        {
            try
            {
                var sanPhams = await _quanLySanPham.GetAllAsync();
                var response = sanPhams.Select(sp => new SanPhamResponse
                {
                    IdSP = sp.IdSP,
                    TenSP = sp.TenSP,
                    GiaSP = sp.GiaSP,
                    LoaiSP = sp.LoaiSP,
                    MoTa = sp.MoTa,
                    TinhTrang = sp.TinhTrang
                });

                return Ok(ApiResponse<IEnumerable<SanPhamResponse>>.SuccessResponse(
                    response, "Lấy danh sách sản phẩm thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<SanPhamResponse>>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// GET: api/SanPham/TS001
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<SanPhamResponse>>> GetById(string id)
        {
            try
            {
                var sanPham = await _quanLySanPham.GetByIdAsync(id);
                if (sanPham == null)
                {
                    return NotFound(ApiResponse<SanPhamResponse>.ErrorResponse(
                        $"Không tìm thấy sản phẩm {id}"));
                }

                var response = new SanPhamResponse
                {
                    IdSP = sanPham.IdSP,
                    TenSP = sanPham.TenSP,
                    GiaSP = sanPham.GiaSP,
                    LoaiSP = sanPham.LoaiSP,
                    MoTa = sanPham.MoTa,
                    TinhTrang = sanPham.TinhTrang
                };

                return Ok(ApiResponse<SanPhamResponse>.SuccessResponse(
                    response, "Lấy thông tin sản phẩm thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<SanPhamResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Tạo sản phẩm mới
        /// POST: api/SanPham
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<SanPhamResponse>>> Create([FromBody] CreateSanPhamRequest request)
        {
            try
            {
                var sanPham = new SanPham
                {
                    IdSP = request.IdSP,
                    TenSP = request.TenSP,
                    GiaSP = request.GiaSP,
                    LoaiSP = request.LoaiSP,
                    MoTa = request.MoTa,
                    TinhTrang = request.TinhTrang
                };

                var created = await _quanLySanPham.CreateAsync(sanPham);

                var response = new SanPhamResponse
                {
                    IdSP = created.IdSP,
                    TenSP = created.TenSP,
                    GiaSP = created.GiaSP,
                    LoaiSP = created.LoaiSP,
                    MoTa = created.MoTa,
                    TinhTrang = created.TinhTrang
                };

                return CreatedAtAction(nameof(GetById), new { id = created.IdSP },
                    ApiResponse<SanPhamResponse>.SuccessResponse(response, "Tạo sản phẩm thành công"));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<SanPhamResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<SanPhamResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// PUT: api/SanPham/TS001
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<SanPhamResponse>>> Update(
            string id,
            [FromBody] UpdateSanPhamRequest request)
        {
            try
            {
                var sanPham = new SanPham
                {
                    TenSP = request.TenSP,
                    GiaSP = request.GiaSP,
                    LoaiSP = request.LoaiSP,
                    MoTa = request.MoTa,
                    TinhTrang = request.TinhTrang
                };

                var updated = await _quanLySanPham.UpdateAsync(id, sanPham);

                var response = new SanPhamResponse
                {
                    IdSP = updated.IdSP,
                    TenSP = updated.TenSP,
                    GiaSP = updated.GiaSP,
                    LoaiSP = updated.LoaiSP,
                    MoTa = updated.MoTa,
                    TinhTrang = updated.TinhTrang
                };

                return Ok(ApiResponse<SanPhamResponse>.SuccessResponse(
                    response, "Cập nhật sản phẩm thành công"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<SanPhamResponse>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<SanPhamResponse>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Xóa sản phẩm
        /// DELETE: api/SanPham/TS001
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(string id)
        {
            try
            {
                var result = await _quanLySanPham.DeleteAsync(id);
                if (!result)
                {
                    return NotFound(ApiResponse<bool>.ErrorResponse(
                        $"Không tìm thấy sản phẩm {id}"));
                }

                return Ok(ApiResponse<bool>.SuccessResponse(true, "Xóa sản phẩm thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Tìm kiếm sản phẩm
        /// GET: api/SanPham/search?keyword=tra
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SanPhamResponse>>>> Search(
            [FromQuery] string keyword)
        {
            try
            {
                var sanPhams = await _quanLySanPham.SearchAsync(keyword);
                var response = sanPhams.Select(sp => new SanPhamResponse
                {
                    IdSP = sp.IdSP,
                    TenSP = sp.TenSP,
                    GiaSP = sp.GiaSP,
                    LoaiSP = sp.LoaiSP,
                    MoTa = sp.MoTa,
                    TinhTrang = sp.TinhTrang
                });

                return Ok(ApiResponse<IEnumerable<SanPhamResponse>>.SuccessResponse(
                    response, "Tìm kiếm thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<SanPhamResponse>>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Lấy sản phẩm theo loại
        /// GET: api/SanPham/loai/ThucUong
        /// </summary>
        [HttpGet("loai/{loaiSP}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SanPhamResponse>>>> GetByLoai(string loaiSP)
        {
            try
            {
                var sanPhams = await _quanLySanPham.GetByLoaiAsync(loaiSP);
                var response = sanPhams.Select(sp => new SanPhamResponse
                {
                    IdSP = sp.IdSP,
                    TenSP = sp.TenSP,
                    GiaSP = sp.GiaSP,
                    LoaiSP = sp.LoaiSP,
                    MoTa = sp.MoTa,
                    TinhTrang = sp.TinhTrang
                });

                return Ok(ApiResponse<IEnumerable<SanPhamResponse>>.SuccessResponse(
                    response, $"Lấy danh sách {loaiSP} thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<IEnumerable<SanPhamResponse>>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }

        /// <summary>
        /// Cập nhật tình trạng sản phẩm
        /// PATCH: api/SanPham/TS001/tinhtrang
        /// </summary>
        [HttpPatch("{id}/tinhtrang")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateTinhTrang(
            string id,
            [FromBody] bool tinhTrang)
        {
            try
            {
                var result = await _quanLySanPham.UpdateTinhTrangAsync(id, tinhTrang);
                if (!result)
                {
                    return NotFound(ApiResponse<bool>.ErrorResponse(
                        $"Không tìm thấy sản phẩm {id}"));
                }

                return Ok(ApiResponse<bool>.SuccessResponse(
                    true, "Cập nhật tình trạng thành công"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<bool>.ErrorResponse(
                    "Có lỗi xảy ra", new List<string> { ex.Message }));
            }
        }
    }

}
