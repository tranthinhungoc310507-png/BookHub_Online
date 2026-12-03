using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using back_end_.Models;

namespace back_end_.Controllers
{
    public class BooksController : Controller
    {
        // Trang danh sách sách dành cho khách hàng mua sắm
        public ActionResult DanhSachSach(int? maDanhMuc, string searchString)
        {
            var sachQuery = db.Books.AsQueryable();

            if (maDanhMuc.HasValue)
            {
                sachQuery = sachQuery.Where(s => s.Categories.Any(c => c.MaDanhMuc == maDanhMuc.Value));
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                sachQuery = sachQuery.Where(s => s.TenSach.Contains(searchString));
            }

            ViewBag.DanhMuc = db.Categories.ToList();
            return View(sachQuery.OrderByDescending(s => s.MaSach).ToList());
        }
        private BookHubEntities db = new BookHubEntities();


        // GET: Books1
        // GET: Books
        public ActionResult Index(string searchString)
        {
            // Lấy danh sách sách kèm theo thông tin nhà xuất bản
            var books = db.Books.Include(b => b.Publishers).AsQueryable();

            // Nếu người dùng nhập từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchString))
            {
                // Lọc theo tên sách chứa từ khóa
                books = books.Where(b => b.TenSach.Contains(searchString));
            }

            return View(books.ToList());
        }

        // GET: Books1/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)// KIỂM TRA ID CÓ NULL HAY KHÔNG
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Books books = db.Books.Find(id);
            if (books == null)
            {
                return HttpNotFound();
            }
            return View("ChiTietSach", books);
        }

        // GET: Books1/Create
        public ActionResult Create()
        {
            ViewBag.MaDanhMuc = new SelectList(db.Categories, "MaDanhMuc", "TenDanhMuc");
            ViewBag.Categories = db.Categories.ToList();
            ViewBag.MaNhaXuatBan = new SelectList(db.Publishers, "MaNhaXuatBan", "TenNhaXuatBan");
            return View();
        }

        // POST: Books1/Create
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaSach,ISBN,TenSach,MaNhaXuatBan,MoTa,GiaBan,SoLuongTon,SoLuongIn,SachNoiBat,AnhBia,NamXuatBan,SoTrang,TrangThai,NgayTao")] Books books)
        {
            if (ModelState.IsValid)
            {
                books.NgayTao = DateTime.Now; // Tự động gán ngày hiện tại
                db.Books.Add(books);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MaNhaXuatBan = new SelectList(db.Publishers, "MaNhaXuatBan", "TenNhaXuatBan", books.MaNhaXuatBan);
            ViewBag.Categories = db.Categories.ToList();
            return View(books);
        }

        // GET: Books1/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Books books = db.Books.Find(id);
            if (books == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaNhaXuatBan = new SelectList(db.Publishers, "MaNhaXuatBan", "TenNhaXuatBan", books.MaNhaXuatBan);
            return View(books);
        }

        // POST: Books1/Edit/5
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaSach,ISBN,TenSach,MaNhaXuatBan,MoTa,GiaBan,SoLuongTon,SoLuongIn,SachNoiBat,AnhBia,NamXuatBan,SoTrang,TrangThai,NgayTao")] Books books)
        {
            if (ModelState.IsValid)
            {
                db.Entry(books).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MaNhaXuatBan = new SelectList(db.Publishers, "MaNhaXuatBan", "TenNhaXuatBan", books.MaNhaXuatBan);
            return View(books);
        }

        // GET: Books1/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Books books = db.Books.Find(id);
            if (books == null)
            {
                return HttpNotFound();
            }
            return View(books);
        }

        // POST: Books1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Books books = db.Books.Find(id);
            db.Books.Remove(books);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        // GET: Books/ChiTietSach/5
        public ActionResult ChiTietSach(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Tìm sách theo mã sách
            var sach = db.Books.FirstOrDefault(b => b.MaSach == id);
            if (sach == null)
            {
                return HttpNotFound();
            }

            return View(sach);
        }
    }
}
