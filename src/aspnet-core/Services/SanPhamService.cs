// Code mẫu minh họa cấu trúc đồ án để tham khảo cách tổ chức thư mục, không phải source đầy đủ của sản phẩm. Bản đầy đủ kèm báo cáo Word, slide và hướng dẫn cài đặt xem tại https://hotrolaptrinh.github.io/

using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Services;

public class SanPhamService
{
    private readonly AppDbContext _db;

    public SanPhamService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<SanPham>> TimKiemAsync(string? tuKhoa)
    {
        var query = _db.SanPhams.AsQueryable();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            query = query.Where(e => e.Ten.Contains(tuKhoa.Trim()));
        }
        return await query.OrderByDescending(e => e.NgayTao).ToListAsync();
    }

    public async Task<SanPham?> LayTheoIdAsync(int id)
    {
        return await _db.SanPhams.FindAsync(id);
    }

    public async Task<SanPham> LuuAsync(SanPham duLieu)
    {
        if (duLieu.Id == 0)
        {
            _db.SanPhams.Add(duLieu);
        }
        else
        {
            _db.SanPhams.Update(duLieu);
        }
        await _db.SaveChangesAsync();
        return duLieu;
    }

    public async Task<bool> XoaAsync(int id)
    {
        var duLieu = await LayTheoIdAsync(id);
        if (duLieu is null)
        {
            return false;
        }
        _db.SanPhams.Remove(duLieu);
        await _db.SaveChangesAsync();
        return true;
    }
}
