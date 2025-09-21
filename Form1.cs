using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            
            string tenKH = txtKhachHang.Text;
            string dienThoai = txtDienThoai.Text;

            StringBuilder spDaChon = new StringBuilder();
            foreach (var item in listBoxSanPham.SelectedItems)
            {
                spDaChon.AppendLine("- " + item.ToString());
            }

            string thanhToan = cboThanhToan.SelectedItem?.ToString();

           
            rtbThongTin.Text =
                "Thông tin đặt hàng\n" +
                "Khách hàng: " + tenKH + "\n" +
                "Điện thoại: " + dienThoai + "\n" +
                "Sản phẩm đặt mua:\n" + spDaChon.ToString() +
                "Cách thanh toán: " + thanhToan;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBoxSanPham.Items.Add("Doraemon"); 
            listBoxSanPham.Items.Add("Kính Vạn Hoa"); 
            listBoxSanPham.Items.Add("Harry Potter");

            cboThanhToan.Items.Add("ATM"); 
            cboThanhToan.Items.Add("Tiền mặt"); 
            cboThanhToan.Items.Add("Ví điện tử");
        }
    }
}
