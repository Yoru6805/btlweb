using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BookStore
{
    public class Order
    {
        public string MaDon { get; set; }
        public string DiaChi { get; set; }
        public string TenKhach { get; set; }
        public string TrangThai { get; set; }
        public List<CartItem> SanPham { get; set; }

        // ✅ Thuộc tính hiển thị
        public string SanPhamStr => string.Join("<br/>", SanPham.Select(p => p.TenSach));
        public int SoLuong => SanPham.Sum(p => p.SoLuong);
        public decimal GiaTri => SanPham.Sum(p => p.ThanhTien);
    }
}