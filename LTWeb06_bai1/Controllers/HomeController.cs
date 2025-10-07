using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public class HomeController : Controller
{
    private ProductDAO dao = new ProductDAO();

    // GET: /Home/Index (Trang chủ - Hiển thị tất cả sản phẩm)
    public ActionResult Index(int? maLoai)
    {
        DataTable dt;
        if (maLoai.HasValue && maLoai.Value > 0)
        {
            // Mục tiêu 2: Sản phẩm theo loại (từ menu trái)
            dt = dao.GetSanPhamTheoLoai(maLoai.Value);
            ViewBag.TieuDe = "Sản phẩm theo loại";
        }
        else
        {
            // Mục tiêu 1: Khung chính (hiển thị tất cả sản phẩm)
            dt = dao.GetTatCaSanPham();
            ViewBag.TieuDe = "Tất cả Sản phẩm";
        }
        return View(dt);
    }

    // GET: /Home/Details?id=MaSP (Mục tiêu 3: Xem chi tiết sản phẩm)
    public ActionResult Details(int id)
    {
        DataTable dt = dao.GetChiTietSanPham(id);
        if (dt.Rows.Count == 0)
        {
            return HttpNotFound();
        }
        return View(dt.Rows[0]); // Truyền DataRow vào View
    }
}