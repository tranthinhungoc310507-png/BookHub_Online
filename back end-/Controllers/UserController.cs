using back_end_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace back_end_.Controllers
{

    public class UserController : Controller
    {
        // Khai báo sẵn khung kết nối Database (Sau này có DB nó sẽ tự nhận diện)
       private BookHubEntities db = new BookHubEntities();

        // 1. HIỆN TRANG ĐĂNG KÝ
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        // 2. XỬ LÝ ĐĂNG KÝ
        [HttpPost]
        public ActionResult DangKy(KhachHang kh)
        {
            if (ModelState.IsValid)
            {

                // Tạm thời chưa có thì chuyển thẳng về trang đăng nhập để test giao diện
                return RedirectToAction("DangNhap");
            }
            return View();
        }

        // 3. HIỆN TRANG ĐĂNG NHẬP
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        // 4. XỬ LÝ ĐĂNG NHẬP
        [HttpPost]
        public ActionResult DangNhap(FormCollection collection)
        {
            var sTenDN = collection["TaiKhoan"];
            var sMatKhau = collection["MatKhau"];

            if (string.IsNullOrEmpty(sTenDN))
            {
                ViewData["Loi1"] = "Phải nhập tên tài khoản";
            }
            if (string.IsNullOrEmpty(sMatKhau))
            {
                ViewData["Loi2"] = "Phải nhập mật khẩu";
            }
            else
            {
                var user = db.Users.FirstOrDefault(u => u.Username == sTenDN && u.PasswordHash == sMatKhau);
                if (user != null)
                {
                    var kh = db.Customers.FirstOrDefault(c => c.MaUser == user.MaUser);

                    Session["TaiKhoan"] = user;
                    Session["MaUser"] = user.MaUser;
                    Session["TenKhachHang"] = kh != null ? kh.TenKhachHang : user.Username;
                    Session["MaKhachHang"] = kh != null ? (object)kh.MaKhachHang : null;

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.ThongBao = "Tên tài khoản hoặc mật khẩu không đúng!";
                }
            }
            return View();
        }

        // 5. ĐĂNG XUẤT
        public ActionResult DangXuat()
        {
            Session["Taikhoan"] = null;
            return RedirectToAction("Index", "Books");
        }
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
    }
}