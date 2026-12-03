using back_end_.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace back_end_.Controllers
{

    public class HomeController : Controller
    {
        private BookHubEntities db = new BookHubEntities();
        // GET: Home
        // 1. TRANG CHỦ (GET: Home/Index) - Lọc sách theo danh mục, từ khóa tìm kiếm và nạp dữ liệu trang chủ
        public ActionResult Index(int? maDanhMuc, string searchString)
        {
            var sachQuery = db.Books.AsQueryable();
            // Lọc theo danh mục nếu có
            if (maDanhMuc.HasValue)
            {
                sachQuery = sachQuery.Where(s => s.Categories.Any(c => c.MaDanhMuc == maDanhMuc.Value));
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                sachQuery = sachQuery.Where(s => s.TenSach.Contains(searchString));
            }
           //anh sách sách nổi bật vào HomeViewModel để truyền sang View
            var model = new HomeViewModel
            {
                DanhMuc = db.Categories.Take(10).ToList(),
                SachNoiBat = sachQuery.OrderByDescending(s => s.MaSach).Take(10).ToList()
            };

            return View(model);
        }

        // TRANG GIỚI THIỆU (GET: Home/About)
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}