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
    public class PublishersController : Controller
    {
        // Khởi tạo đối tượng kết nối cơ sở dữ liệu
        private BookHubEntities db = new BookHubEntities();

        // GET: Publishers
        // . TRANG DANH SÁCH NHÀ XUẤT BẢN (GET: Publishers)
        public ActionResult Index()
        {
            return View(db.Publishers.ToList()); // Lấy danh sách nhà xuất bản từ database và truyền sang View
        }

        //  XEM CHI TIẾT NHÀ XUẤT BẢN (GET: Publishers/Details/5)
        public ActionResult Details(int? id)
        {
            // Kiểm tra nếu không truyền mã nhà xuất bản
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            // Tìm nhà xuất bản theo mã id trong bảng Publishers
            Publishers publishers = db.Publishers.Find(id);// Nếu không tìm thấy nhà xuất bản, trả về lỗi 404
            if (publishers == null)
            {
                return HttpNotFound();
            }
            return View(publishers);
        }

        //  MỞ TRANG THÊM MỚI NHÀ XUẤT BẢN (GET: Publishers/Create)
        public ActionResult Create()
        {
            return View();
        }

        // XỬ LÝ LƯU NHÀ XUẤT BẢN MỚI VÀO DATABASE (POST: Publishers/Create)

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MaNhaXuatBan,TenNhaXuatBan,DiaChi,DienThoai")] Publishers publishers)
        {
            if (ModelState.IsValid)
            {
                db.Publishers.Add(publishers);
                db.SaveChanges();
                return RedirectToAction("Index"); // Lưu thành công thì chuyển hướng về trang danh sách
            }

            return View(publishers);
        }

       //  MỞ TRANG CHỈNH SỬA NHÀ XUẤT BẢN (GET: Publishers/Edit/5)
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
       // Tìm thông tin nhà xuất bản cần sửa theo id
            Publishers publishers = db.Publishers.Find(id); 
            if (publishers == null)
            {
                return HttpNotFound();
            }
            return View(publishers);
        }

        // XỬ LÝ CẬP NHẬT THÔNG TIN NHÀ XUẤT BẢN (POST: Publishers/Edit/5)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaNhaXuatBan,TenNhaXuatBan,DiaChi,DienThoai")] Publishers publishers)
        {
            if (ModelState.IsValid)
            {
                db.Entry(publishers).State = EntityState.Modified;
                db.SaveChanges();
             // Cập nhật xong thì quay về trang danh sách
                return RedirectToAction("Index");
            }
            return View(publishers);
        }

        //  MỞ TRANG XÓA NHÀ XUẤT BẢN (GET: Publishers/Delete/5)
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Publishers publishers = db.Publishers.Find(id);
            if (publishers == null)
            {
                return HttpNotFound();
            }
            return View(publishers);
        }

        // XỬ LÝ XÓA NHÀ XUẤT BẢN (POST: Publishers/Delete/5)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Publishers publishers = db.Publishers.Find(id);
            db.Publishers.Remove(publishers);//XÓA
            db.SaveChanges();// Lưu thay đổi vào database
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
    }
}
