using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace back_end_.Models
{
    public class CartItem
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; }
        public string AnhBia { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }

        // Thành tiền = Giá bán x Số lượng
        public decimal ThanhTien
        {
            get { return SoLuong * GiaBan; }
        }

        // Hàm khởi tạo khi thêm sách vào giỏ
        public CartItem(int maSach)
        {
            MaSach = maSach;
            var book = new BookHubEntities().Books.SingleOrDefault(s => s.MaSach == maSach);
            if (book != null)
            {
                TenSach = book.TenSach;
                AnhBia = book.AnhBia;
                GiaBan = (decimal)book.GiaBan; // Hoặc book.GiaBan nếu đã là decimal
                SoLuong = 1;
            }
        }
    }
}