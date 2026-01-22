namespace QuanLyBanHang
{
    partial class frmLoaiSanPham
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label2 = new Label();
            txtTenLoai = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDel = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            btnOut = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            dtgList = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenLoai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgList).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 44);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(188, 22);
            label2.TabIndex = 1;
            label2.Text = "Tên loại sản phẩm (*):";
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(200, 41);
            txtTenLoai.Margin = new Padding(4);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(817, 30);
            txtTenLoai.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(200, 77);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(129, 32);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm  ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(337, 77);
            btnEdit.Margin = new Padding(4);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(129, 32);
            btnEdit.TabIndex = 3;
            btnEdit.Text = " Sửa";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDel
            // 
            btnDel.ForeColor = Color.FromArgb(255, 128, 0);
            btnDel.Location = new Point(475, 77);
            btnDel.Margin = new Padding(4);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(129, 32);
            btnDel.TabIndex = 3;
            btnDel.Text = "Xóa ";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnSave
            // 
            btnSave.ForeColor = Color.Cyan;
            btnSave.Location = new Point(614, 77);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(129, 32);
            btnSave.TabIndex = 3;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(751, 77);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(129, 32);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Hủy bỏ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOut
            // 
            btnOut.Location = new Point(889, 77);
            btnOut.Margin = new Padding(4);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(129, 32);
            btnOut.TabIndex = 3;
            btnOut.Text = "Thoát";
            btnOut.UseVisualStyleBackColor = true;
            btnOut.Click += btnOut_Click_1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(btnOut);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnDel);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnCancel);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Location = new Point(37, 23);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1024, 130);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin loại sản phẩm";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dtgList);
            groupBox2.Location = new Point(37, 168);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1024, 330);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách loại sản phẩm";
            // 
            // dtgList
            // 
            dtgList.AllowUserToAddRows = false;
            dtgList.AllowUserToDeleteRows = false;
            dtgList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgList.Columns.AddRange(new DataGridViewColumn[] { ID, TenLoai });
            dtgList.Dock = DockStyle.Fill;
            dtgList.Location = new Point(3, 26);
            dtgList.MultiSelect = false;
            dtgList.Name = "dtgList";
            dtgList.RowHeadersVisible = false;
            dtgList.RowHeadersWidth = 51;
            dtgList.Size = new Size(1018, 301);
            dtgList.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.FillWeight = 32.08556F;
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // TenLoai
            // 
            TenLoai.DataPropertyName = "TenLoai";
            TenLoai.FillWeight = 167.914459F;
            TenLoai.HeaderText = "Tên loại sản phẩm";
            TenLoai.MinimumWidth = 6;
            TenLoai.Name = "TenLoai";
            // 
            // frmLoaiSanPham
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 510);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmLoaiSanPham";
            Text = "Loại sản phẩm";
            Load += frmLoaiSanPham_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgList).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private TextBox txtTenLoai;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDel;
        private Button btnSave;
        private Button btnCancel;
        private Button btnOut;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dtgList;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenLoai;
    }
}
