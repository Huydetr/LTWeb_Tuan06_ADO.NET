using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;


public class AccountController : Controller
{
    private ProductDAO dao = new ProductDAO();

    // GET: /Account/Login
    public ActionResult Login()
    {
        return View();
    }
    // GET: /Account/Register (Hiển thị form đăng ký)
    public ActionResult Register()
    {
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Login(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
            return View();
        }

        DataTable dtUser = dao.AuthenticateUser(username, password);

        if (dtUser != null && dtUser.Rows.Count > 0)
        {
            DataRow user = dtUser.Rows[0];

            // Đăng nhập thành công: Lưu vào Session/Cookie
            Session["LoggedInUser"] = user["TenKH"].ToString();
            Session["MaKH"] = user["MaKH"].ToString();

            // Yêu cầu: Khi đăng nhập thành công hiển thị sản phẩm (bài 3 - Index)
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ViewBag.Error = "Đăng nhập thất bại. Kiểm tra SĐT và mật khẩu.";
            return View();
        }
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Logout()
    {
        Session.Clear();
        Session.Abandon();
        return RedirectToAction("Index", "Home");
    }

    // POST: /Account/Register (Xử lý lưu dữ liệu vào CSDL)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Register(string tenKH, string sdt, string matKhau, string email, string xacNhanMatKhau)
    {
        if (matKhau != xacNhanMatKhau)
        {
            ViewBag.Error = "Mật khẩu xác nhận không khớp.";
            return View();
        }

        if (string.IsNullOrEmpty(tenKH) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(matKhau))
        {
            ViewBag.Error = "Vui lòng nhập đầy đủ thông tin bắt buộc.";
            return View();
        }

        // Thực hiện đăng ký
        bool success = dao.RegisterNewCustomer(tenKH, sdt, matKhau, email);

        if (success)
        {
            // Đăng ký thành công, chuyển hướng về trang Login
            TempData["SuccessMessage"] = "Đăng ký thành công! Bạn có thể đăng nhập ngay bây giờ.";
            return RedirectToAction("Login", "Account");
        }
        else
        {
            // Đăng ký thất bại (có thể do SĐT đã tồn tại)
            ViewBag.Error = "Đăng ký thất bại. Số điện thoại có thể đã được sử dụng.";
            return View();
        }
    }
}