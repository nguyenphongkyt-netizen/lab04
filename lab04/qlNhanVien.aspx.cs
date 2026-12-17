using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace lab04
{
    public partial class qlNhanVien : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            DataView dv = (DataView)dsNVPB.Select(DataSourceSelectArguments.Empty);

            if (dv.Count > 0) // Tồn tại nhân viên
            {
                Response.Write("<script>alert('Trùng mã nhân viên');</script>");
                return;
            }

            // Thêm thông tin nhân viên
            dsNhanVien.InsertParameters["MaNV"].DefaultValue = txtMaNV.Text;
            dsNhanVien.InsertParameters["HoTen"].DefaultValue = txtHoTen.Text;
            dsNhanVien.InsertParameters["NgaySinh"].DefaultValue = txtNgaySinh.Text;
            dsNhanVien.InsertParameters["GioiTinh"].DefaultValue = rdGT.SelectedValue;
            dsNhanVien.InsertParameters["DiaChi"].DefaultValue = txtDiaChi.Text;
            dsNhanVien.InsertParameters["DienThoai"].DefaultValue = txtSDT.Text;
            dsNhanVien.InsertParameters["Email"].DefaultValue = txtEmail.Text;
            dsNhanVien.InsertParameters["MaPhong"].DefaultValue = ddlPhongBan.SelectedValue;

            if (dsNhanVien.Insert() > 0) // Thêm thành công
            {
                // Thông báo thành công
                Response.Write("<script>alert('Thêm nhân viên thành công');</script>");
            }
            else
            {
                // Thông báo thất bại
                Response.Write("<script>alert('Thêm nhân viên thất bại');</script>");
            }
        }
    }
}