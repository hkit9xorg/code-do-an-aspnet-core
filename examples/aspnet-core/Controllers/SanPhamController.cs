// Code mẫu minh họa cấu trúc đồ án để tham khảo cách tổ chức thư mục, không phải source đầy đủ của sản phẩm. Bản đầy đủ kèm báo cáo Word, slide và hướng dẫn cài đặt xem tại https://hotrolaptrinh.github.io/

using Microsoft.AspNetCore.Mvc;
using QuanLyDoAn.Models;
using QuanLyDoAn.Services;

namespace QuanLyDoAn.Controllers;

[ApiController]
[Route("api/san-pham")]
public class SanPhamController : ControllerBase
{
    private readonly SanPhamService _service;

    public SanPhamController(SanPhamService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<SanPham>>> DanhSach([FromQuery] string? q)
    {
        return Ok(await _service.TimKiemAsync(q));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SanPham>> ChiTiet(int id)
    {
        var duLieu = await _service.LayTheoIdAsync(id);
        return duLieu is null ? NotFound() : Ok(duLieu);
    }

    [HttpPost]
    public async Task<ActionResult<SanPham>> Them(SanPham duLieu)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var daLuu = await _service.LuuAsync(duLieu);
        return CreatedAtAction(nameof(ChiTiet), new { id = daLuu.Id }, daLuu);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Xoa(int id)
    {
        return await _service.XoaAsync(id) ? NoContent() : NotFound();
    }
}
