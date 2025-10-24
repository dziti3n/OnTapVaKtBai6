using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OnTapVaKtBai6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                QuanLyThongTinSach context = new QuanLyThongTinSach();
                List<Sach> dsSach = context.Saches.ToList();
                List<LoaiSach> dsLoaiSach = context.LoaiSaches.ToList();
                FillLoaiSachComboBox(dsLoaiSach);
                BindGrid(dsSach);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void FillLoaiSachComboBox(List<LoaiSach> dsLoaiSach)
        {
            this.cmbTheLoai.DataSource = dsLoaiSach;
            this.cmbTheLoai.DisplayMember = "TenLoai";
            this.cmbTheLoai.ValueMember = "MaLoai";
        }

        private void BindGrid(List<Sach> dsSach)
        {
            dgvSach.Rows.Clear();
            foreach(var item in dsSach)
            {
                int index = dgvSach.Rows.Add();
                dgvSach.Rows[index].Cells[0].Value = item.MaSach;
                dgvSach.Rows[index].Cells[1].Value = item.TenSach;
                dgvSach.Rows[index].Cells[2].Value = item.NamXB;
                dgvSach.Rows[index].Cells[3].Value = item.MaLoai;
            }
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtNamXB.Text = row.Cells["NamXB"].Value.ToString();
                cmbTheLoai.SelectedValue = row.Cells["MaLoai"].Value;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!");
                return;
            }

            if (txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có đúng 6 ký tự!");
                return;
            }

            using (QuanLyThongTinSach context = new QuanLyThongTinSach())
            {
                var sachTonTai = context.Saches.FirstOrDefault(sach => sach.MaSach == txtMaSach.Text);
                if (sachTonTai != null)
                {
                    MessageBox.Show("Mã sách đã tồn tại!");
                    return;
                }

                Sach s = new Sach();
                s.MaSach = txtMaSach.Text;
                s.TenSach = txtTenSach.Text;
                s.NamXB = int.Parse(txtNamXB.Text); 
                s.MaLoai = (int)cmbTheLoai.SelectedValue;

                context.Saches.Add(s);
                context.SaveChanges();
            }

            MessageBox.Show("Thêm sách mới thành công!");

            QuanLyThongTinSach context2 = new QuanLyThongTinSach();
            BindGrid(context2.Saches.ToList());
            ResetForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) ||
                string.IsNullOrWhiteSpace(txtTenSach.Text) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin để sửa!");
                return;
            }

            if (txtMaSach.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có đúng 6 ký tự!");
                return;
            }

            using (QuanLyThongTinSach context = new QuanLyThongTinSach())
            {
                var sachCanSua = context.Saches.FirstOrDefault(s => s.MaSach == txtMaSach.Text);

                if (sachCanSua == null)
                {
                    MessageBox.Show("Không tìm thấy sách cần sửa trong cơ sở dữ liệu!");
                    return;
                }

                sachCanSua.TenSach = txtTenSach.Text;
                sachCanSua.NamXB = int.Parse(txtNamXB.Text); 
                sachCanSua.MaLoai = (int)cmbTheLoai.SelectedValue;

                context.SaveChanges();
            }

          
            MessageBox.Show("Cập nhật sách thành công!");

            QuanLyThongTinSach context2 = new QuanLyThongTinSach();
            BindGrid(context2.Saches.ToList());
            ResetForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();

            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa trong danh sách!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (QuanLyThongTinSach context = new QuanLyThongTinSach())
            {
                Sach sach = context.Saches.FirstOrDefault(s => s.MaSach == maSach);

                if (sach == null)
                {
                    MessageBox.Show("Sách cần xóa không tồn tại!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có muốn xóa không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        context.Saches.Remove(sach);
                        context.SaveChanges();
                        List<Sach> dsSach = context.Saches.ToList();
                        BindGrid(dsSach);

                        MessageBox.Show("Xóa sách thành công!",
                                        "Thông báo", MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        txtMaSach.Clear();
                        txtTenSach.Clear();
                        txtNamXB.Clear();
                        cmbTheLoai.SelectedIndex = -1;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa sách: " + ex.Message,
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }
        private void ResetForm()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            cmbTheLoai.SelectedIndex = -1;
            txtMaSach.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower(); 

            using (QuanLyThongTinSach context = new QuanLyThongTinSach())
            {
                
                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    BindGrid(context.Saches.ToList());
                    return;
                }

                var ketQua = context.Saches
                    .Where(s =>
                        s.MaSach.ToLower().Contains(tuKhoa) ||
                        s.TenSach.ToLower().Contains(tuKhoa) ||
                        s.NamXB.ToString().Contains(tuKhoa)
                    ).ToList();
                BindGrid(ketQua);
            }
        }

        private void thốngKêSáchTheoNămToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thongketheonam t = new Thongketheonam();
            t.Show();
        }
    }
}
