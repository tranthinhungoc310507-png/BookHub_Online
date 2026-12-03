using back_end_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace back_end_.Controllers
{
    public class CartController : Controller
    {
        private BookHubEntities db = new BookHubEntities();


        public ActionResult ThemGioHang(int? id = null, int soLuong = 1)
        {
            if (id == null)
            {
                return RedirectToAction("DanhSachSach", "Books");
            }
            var sach = db.Books.Find(id);
            if (sach == null)
            {
                return HttpNotFound();
            }
            var cart = Session["Cart"] as List<CartItems>;
            if (cart == null)
            {
                cart = new List<CartItems>();
                Session["Cart"] = cart;
            }

            var item = cart.FirstOrDefault(c => c.MaSach == id);
            if (item != null)
            {
                item.SoLuong += soLuong;
            }
            else
            {
                cart.Add(new CartItems
                {
                    MaSach = sach.MaSach,
                    TenSach = sach.TenSach,
                    AnhBia = sach.AnhBia,
                    GiaBan = sach.GiaBan,
                    SoLuong = soLuong,
                    NgayThem = DateTime.Now
                });
            }

            return RedirectToAction("Cart", "Cart");
        }
        // 1. Lấy giỏ hàng từ Session
        public List<CartItem> GetCart()
        {
            List<CartItem> listCart = Session["Cart"] as List<CartItem>;
            if (listCart == null)
            {
                listCart = new List<CartItem>();
                Session["Cart"] = listCart;
            }
            return listCart;
        }
        // 2. Thêm sản phẩm vào giỏ hàng
        public ActionResult AddToCart(int maSach, string strURL)
        {
            List<CartItem> listCart = GetCart();
            CartItem product = listCart.Find(p => p.MaSach == maSach);

            if (product == null)
            {
                product = new CartItem(maSach);
                listCart.Add(product);
            }
            else
            {
                product.SoLuong++; // Nếu đã có thì tăng số lượng lên 1
            }
            return Redirect(strURL);
        }

        // 3. Hiển thị trang Giỏ hàng
        public ActionResult Cart()
        {
            List<CartItem> listCart = GetCart();
            if (listCart.Count == 0)
            {
                return RedirectToAction("EmptyCart", "Cart");
            }
            ViewBag.TotalNumber = TotalNumber();
            ViewBag.TotalPrice = TotalPrice();
            return View(listCart);
        }

        // Tính tổng số lượng sản phẩm
        private int TotalNumber()
        {
            int totalNumber = 0;
            List<CartItem> listCart = Session["Cart"] as List<CartItem>;
            if (listCart != null)
            {
                totalNumber = listCart.Sum(p => p.SoLuong);
            }
            return totalNumber;
        }

        // Tính tổng tiền giỏ hàng
        private decimal TotalPrice()
        {
            decimal totalPrice = 0;
            List<CartItem> listCart = Session["Cart"] as List<CartItem>;
            if (listCart != null)
            {
                totalPrice = listCart.Sum(p => p.ThanhTien);
            }
            return totalPrice;
        }

        // Giao diện giỏ hàng trống
        public ActionResult EmptyCart()
        {
            return View();
        }

        // 4. Xóa sản phẩm khỏi giỏ hàng
        public ActionResult RemoveCart(int maSach)
        {
            List<CartItem> listCart = GetCart();
            CartItem product = listCart.Find(p => p.MaSach == maSach);
            if (product != null)
            {
                listCart.Remove(product);
            }
            return RedirectToAction("Cart");
        }
        // 5. CẬP NHẬT SỐ LƯỢNG
        [HttpPost]
        public ActionResult UpdateCart(int maSach, FormCollection collection)
        {
            List<CartItem> listCart = GetCart();
            CartItem product = listCart.Find(s => s.MaSach == maSach);
            if (product != null)
            {
                product.SoLuong = int.Parse(collection["txtSoLuong"].ToString());
            }
            return RedirectToAction("Cart");
        }

        // GET: Cart
        public ActionResult Index()
        {
            return View();
        }
    }
}