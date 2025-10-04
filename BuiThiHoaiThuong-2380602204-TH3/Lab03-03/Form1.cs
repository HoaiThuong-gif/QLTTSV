using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public List<Student> students = new List<Student>();
        private int stt = 1;
        
        public void KiemTraSinhVien(Student sv)
        {
            var TonTai = students.FirstOrDefault (s => s.MSSV == sv.MSSV);
            if(TonTai != null)
            {
                TonTai.TenSV = sv.TenSV;
                TonTai.Khoa = sv.Khoa;
                TonTai.DiemTB = sv.DiemTB;
            }
            else
            {
                students.Add(sv);
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            CapNhatDanhSach();
        }
        public void CapNhatDanhSach()
        {
            stt = 1;
            dataGridViewQLSV.Rows.Clear();
            foreach (var sv in students)
            {
                dataGridViewQLSV.Rows.Add(stt++, sv.MSSV, sv.TenSV, sv.Khoa, sv.DiemTB);
            }
        }
        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.truyen = KiemTraSinhVien;
            f2.ShowDialog();
        }

        private void toolStripButtonThemMoi_Click(object sender, EventArgs e)
        {
            thêmMớiToolStripMenuItem_Click(sender, e);
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void toolStripTextBoxTKTT_TextChanged(object sender, EventArgs e)
        {
            string searchText = toolStripTextBoxTKTT.Text.ToLower();
            var filteredStudents = students.Where(s => s.TenSV.ToLower().Contains(searchText)).ToList();
            stt = 1;
            dataGridViewQLSV.Rows.Clear();
            foreach (var sv in filteredStudents)
            {
                dataGridViewQLSV.Rows.Add(stt++, sv.MSSV, sv.TenSV, sv.Khoa, sv.DiemTB);
            }
        }
    }
}
