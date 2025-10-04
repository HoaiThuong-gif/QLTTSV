using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public delegate void TruyenDuLieu(Student sv);
        public TruyenDuLieu truyen;

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbKhoa.SelectedItem = "Công nghệ thông tin";
        }
        public bool kiemtra()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Mã sinh viên không được để trống");
                txtMSSV.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTenSV.Text))
            {
                MessageBox.Show("Tên sinh viên không được để trống");
                txtTenSV.Focus();
                return false;
            }
            if (cmbKhoa.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn khoa");
                cmbKhoa.Focus();
                return false;
            }
            double diem;
            if (!double.TryParse(txtDiemTB.Text, out diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10");
                txtDiemTB.Focus();
                return false;
            }
            return true;
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            if (!kiemtra()) return;
            Student sv = new Student()
            {
                MSSV = txtMSSV.Text,
                TenSV = txtTenSV.Text,
                Khoa = cmbKhoa.SelectedItem.ToString(),
                DiemTB = double.Parse(txtDiemTB.Text)
            };
            truyen?.Invoke(sv);
            this.Close();
        }
        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }   
        }
    }
}
