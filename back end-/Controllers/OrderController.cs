using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using back_end_.Models;

namespace back_end_.Controllers
{
    public class OrderController : Controller
    {
        private BookHubEntities db = new BookHubEntities();
        
        public ActionResult ChiTietDonHang(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("LichSuDonHang");
            }

            var chiTiet = db.OrderDetails.Where(c => c.MaDonHang == id).ToList();
            ViewBag.MaDonHang = id;
            return View(chiTiet);
        }
        public ActionResult LichSuDonHang()
        {
            var orders = db.Orders.OrderByDescending(o => o.MaDonHang).ToList();
            return View(orders);
        }

        // 1. HIỂN THỊ TRANG ĐẶT HÀNG (GET)
        [HttpGet]
        public ActionResult DatHang(int? maSach, int soLuong = 1)
        {
            var lstCart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            if (maSach.HasValue)
            {
                var sach = db.Books.FirstOrDefault(b => b.MaSach == maSach.Value);
                if (sach != null)
                {
                    if (soLuong < 1) { soLuong = 1; }

                    var item = lstCart.FirstOrDefault(x => x.MaSach == maSach.Value);
                    if (item != null)
                    {
                        item.SoLuong += soLuong;
                    }
                    else
                    {
                        var newItem = new CartItem(sach.MaSach);
                        newItem.SoLuong = soLuong;
                        lstCart.Add(newItem);
                    }
                    Session["Cart"] = lstCart;
                }
            }

            if (lstCart.Count == 0)
            {
                return RedirectToAction("Index", "Books");
            }

            ViewBag.CartItems = lstCart;
            return View();
        }

        // 2. XỬ LÝ LƯU ĐƠN HÀNG & CHI TIẾT ĐƠN HÀNG (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(string DiaChiNhan, string DienThoaiNhan)
        {
            var lstCart = Session["Cart"] as List<CartItem>;
            if (lstCart == null || lstCart.Count == 0)
            {
                return RedirectToAction("Index", "Books");
            }

            if (string.IsNullOrWhiteSpace(DiaChiNhan) || string.IsNullOrWhiteSpace(DienThoaiNhan))
            {
                ViewBag.ThongBao = "Vui lòng nhập đầy đủ địa chỉ và số điện thoại nhận hàng!";
                ViewBag.CartItems = lstCart;
                return View();
            }

            // Lưu đơn hàng vào bảng Orders
            Orders dh = new Orders();
            dh.MaKhachHang = 1; // Đổi thành mã khách hàng từ Session nếu bạn đã gắn tài khoản
            dh.NgayDat = DateTime.Now;
            dh.DiaChiGiaoHang = DiaChiNhan.Trim();
            dh.DienThoaiNguoiNhan = DienThoaiNhan.Trim();
            dh.TrangThaiDonHang = "Chờ xác nhận";
            dh.TenNguoiNhan = "Khách hàng test";
            dh.TongTien = lstCart.Sum(s => s.SoLuong * s.GiaBan);

            db.Orders.Add(dh);
            db.SaveChanges(); // Sinh ra dh.MaDonHang

            // Lưu từng sản phẩm vào bảng OrderDetails
            foreach (var item in lstCart)
            {
                OrderDetails ctdh = new OrderDetails();
                ctdh.MaDonHang = dh.MaDonHang;
                ctdh.MaSach = item.MaSach;
                ctdh.SoLuong = item.SoLuong;
                ctdh.DonGia = (decimal)item.GiaBan;

                db.OrderDetails.Add(ctdh);
            }
            db.SaveChanges();

            // Xóa giỏ hàng sau khi đặt thành công và chuyển sang trang xác nhận
            Session["Cart"] = null;
            return RedirectToAction("XacNhanDonHang", "Order");
        }

        // 3. TRANG XÁC NHẬN ĐẶT HÀNG THÀNH CÔNG
        public ActionResult XacNhanDonHang()
        {
            return View();
        }
    }
}