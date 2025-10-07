using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;



public class ProductDAO
{
    private string connStr = ConfigurationManager.ConnectionStrings["QLSachDBContext"].ConnectionString;

    // Lấy tất cả sản phẩm (cho trang chủ Default)
    public DataTable GetTatCaSanPham()
    {
        DataTable dt = new DataTable();
        string sql = "SELECT MaSP, TenSP, Gia, Hinh, MoTa, MaLoai FROM tblSanPham";
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }
        return dt;
    }

    // [Mục tiêu 2] - Lấy sản phẩm theo Mã loại (MaLoai)
    public DataTable GetSanPhamTheoLoai(int maLoai)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT MaSP, TenSP, Gia, Hinh, MoTa, MaLoai FROM tblSanPham WHERE MaLoai = @MaLoai";
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }
        return dt;
    }

    // [Mục tiêu 3] - Lấy chi tiết một sản phẩm theo Mã sản phẩm
    public DataTable GetChiTietSanPham(int maSP)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT MaSP, TenSP, Gia, Hinh, MoTa, MaLoai, MoTa FROM tblSanPham WHERE MaSP = @MaSP";
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }
        return dt;
    }

    // [Mục tiêu 4] - Kiểm tra đăng nhập
    public DataTable AuthenticateUser(string username, string password)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT MaKH, TenKH, SoDienThoai FROM tblKhachHang WHERE SoDienThoai = @Username AND MatKhau = @Password";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
        }
        return dt;
    }
    // [Mục tiêu 5] - Đăng ký khách hàng mới
    public bool RegisterNewCustomer(string tenKH, string sdt, string matKhau, string email)
    {
        // Chú ý: Dữ liệu mẫu CSDL cũ dùng SoDienThoai làm tên đăng nhập
        string sql = "INSERT INTO tblKhachHang (TenKH, SoDienThoai, MatKhau, Email) VALUES (@TenKH, @SDT, @MatKhau, @Email)";

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenKH", tenKH);
                cmd.Parameters.AddWithValue("@SDT", sdt);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                cmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0; // Trả về true nếu chèn thành công 1 dòng
                }
                catch (SqlException ex)
                {
                    // Xử lý lỗi trùng lặp SĐT/Email nếu cần
                    // Trong thực tế, cần log lỗi chi tiết hơn
                    System.Diagnostics.Debug.WriteLine("Lỗi Đăng ký: " + ex.Message);
                    return false;
                }
            }
        }
    }
}