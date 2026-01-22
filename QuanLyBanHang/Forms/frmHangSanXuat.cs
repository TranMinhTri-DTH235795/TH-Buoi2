using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmHangSanXuat : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL 
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không? 
        int id;
        public frmHangSanXuat()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnSave.Enabled = giaTri;
            btnCancel.Enabled = giaTri;
            txtTenHangSanXuat.Enabled = giaTri;

            btnAdd.Enabled = !giaTri;
            btnEdit.Enabled = !giaTri;
            btnDel.Enabled = !giaTri;
        }

      
        private void btnAdd_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenHangSanXuat.Clear();
            txtTenHangSanXuat.Focus();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dtgList.CurrentRow.Cells["ID"].Value.ToString());
            txtTenHangSanXuat.Focus();

        }
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa Hãng sản xuất?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dtgList.CurrentRow.Cells["ID"].Value.ToString());
                HangSanXuat lsp = context.HangSanXuat.Find(id);
                if (lsp != null)
                {
                    context.HangSanXuat.Remove(lsp);
                }
                context.SaveChanges();

                frmHangSanXuat_Load(sender, e);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHangSanXuat.Text))
                MessageBox.Show("Vui lòng nhập tên hãng sản xuất?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    HangSanXuat lsp = new HangSanXuat();
                    lsp.TenHangSanXuat = txtTenHangSanXuat.Text;
                    context.HangSanXuat.Add(lsp);

                    context.SaveChanges();
                }
                else
                {
                    HangSanXuat lsp = context.HangSanXuat.Find(id);
                    if (lsp != null)
                    {
                        lsp.TenHangSanXuat = txtTenHangSanXuat.Text;
                        context.HangSanXuat.Update(lsp);

                        context.SaveChanges();
                    }
                }

                frmHangSanXuat_Load(sender, e);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            frmHangSanXuat_Load(sender, e);
        }


        private void btnOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<HangSanXuat> lsp = new List<HangSanXuat>();
            lsp = context.HangSanXuat.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lsp;

            txtTenHangSanXuat.DataBindings.Clear();
            txtTenHangSanXuat.DataBindings.Add("Text", bindingSource, "TenHangSanXuat", false, DataSourceUpdateMode.Never);

            dtgList.DataSource = bindingSource;
        }
    }
}
