// Code mẫu minh họa cấu trúc đồ án để tham khảo cách tổ chức thư mục, không phải source đầy đủ của sản phẩm. Bản đầy đủ kèm báo cáo Word, slide và hướng dẫn cài đặt xem tại https://hotrolaptrinh.github.io/

using System.ComponentModel.DataAnnotations;

namespace QuanLyDoAn.Models;

public class SanPham
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm không được để trống.")]
    [StringLength(255)]
    public string Ten { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Giá không được âm.")]
    public decimal Gia { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được âm.")]
    public int SoLuong { get; set; }

    public bool TrangThai { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.Now;
}
