namespace Lab03_03
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStripQLSV = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thêmMớiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonThemMoi = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabelThemMoi = new System.Windows.Forms.ToolStripLabel();
            this.dataGridViewQLSV = new System.Windows.Forms.DataGridView();
            this.clSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clMSSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clTenSV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clDTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolStripLabelTKTT = new System.Windows.Forms.ToolStripLabel();
            this.toolStripTextBoxTKTT = new System.Windows.Forms.ToolStripTextBox();
            this.menuStripQLSV.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQLSV)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStripQLSV
            // 
            this.menuStripQLSV.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripQLSV.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStripQLSV.Location = new System.Drawing.Point(0, 0);
            this.menuStripQLSV.Name = "menuStripQLSV";
            this.menuStripQLSV.Size = new System.Drawing.Size(800, 28);
            this.menuStripQLSV.TabIndex = 0;
            this.menuStripQLSV.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.thêmMớiToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(93, 24);
            this.chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // thêmMớiToolStripMenuItem
            // 
            this.thêmMớiToolStripMenuItem.Name = "thêmMớiToolStripMenuItem";
            this.thêmMớiToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.thêmMớiToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.thêmMớiToolStripMenuItem.Text = "Thêm mới";
            this.thêmMớiToolStripMenuItem.Click += new System.EventHandler(this.thêmMớiToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.toolStrip1.AutoSize = false;
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButtonThemMoi,
            this.toolStripLabelThemMoi,
            this.toolStripLabelTKTT,
            this.toolStripTextBoxTKTT});
            this.toolStrip1.Location = new System.Drawing.Point(0, 30);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 54);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButtonThemMoi
            // 
            this.toolStripButtonThemMoi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButtonThemMoi.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonThemMoi.Image")));
            this.toolStripButtonThemMoi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButtonThemMoi.Name = "toolStripButtonThemMoi";
            this.toolStripButtonThemMoi.Size = new System.Drawing.Size(29, 51);
            this.toolStripButtonThemMoi.Text = "toolStripButton1";
            this.toolStripButtonThemMoi.Click += new System.EventHandler(this.toolStripButtonThemMoi_Click);
            // 
            // toolStripLabelThemMoi
            // 
            this.toolStripLabelThemMoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripLabelThemMoi.Margin = new System.Windows.Forms.Padding(0, 0, 150, 0);
            this.toolStripLabelThemMoi.Name = "toolStripLabelThemMoi";
            this.toolStripLabelThemMoi.Size = new System.Drawing.Size(99, 54);
            this.toolStripLabelThemMoi.Text = "Thêm mới";
            // 
            // dataGridViewQLSV
            // 
            this.dataGridViewQLSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewQLSV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clSTT,
            this.clMSSV,
            this.clTenSV,
            this.clKhoa,
            this.clDTB});
            this.dataGridViewQLSV.Location = new System.Drawing.Point(0, 87);
            this.dataGridViewQLSV.Name = "dataGridViewQLSV";
            this.dataGridViewQLSV.RowHeadersWidth = 51;
            this.dataGridViewQLSV.RowTemplate.Height = 24;
            this.dataGridViewQLSV.Size = new System.Drawing.Size(800, 369);
            this.dataGridViewQLSV.TabIndex = 2;
            // 
            // clSTT
            // 
            this.clSTT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clSTT.HeaderText = "Số TT";
            this.clSTT.MinimumWidth = 6;
            this.clSTT.Name = "clSTT";
            // 
            // clMSSV
            // 
            this.clMSSV.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clMSSV.HeaderText = "Mã Số SV";
            this.clMSSV.MinimumWidth = 6;
            this.clMSSV.Name = "clMSSV";
            // 
            // clTenSV
            // 
            this.clTenSV.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clTenSV.HeaderText = "Tên Sinh Viên";
            this.clTenSV.MinimumWidth = 6;
            this.clTenSV.Name = "clTenSV";
            // 
            // clKhoa
            // 
            this.clKhoa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clKhoa.HeaderText = "Khoa";
            this.clKhoa.MinimumWidth = 6;
            this.clKhoa.Name = "clKhoa";
            // 
            // clDTB
            // 
            this.clDTB.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.clDTB.HeaderText = "Điểm TB";
            this.clDTB.MinimumWidth = 6;
            this.clDTB.Name = "clDTB";
            // 
            // toolStripLabelTKTT
            // 
            this.toolStripLabelTKTT.Name = "toolStripLabelTKTT";
            this.toolStripLabelTKTT.Size = new System.Drawing.Size(129, 51);
            this.toolStripLabelTKTT.Text = "Tìm kiếm theo tên";
            // 
            // toolStripTextBoxTKTT
            // 
            this.toolStripTextBoxTKTT.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBoxTKTT.Name = "toolStripTextBoxTKTT";
            this.toolStripTextBoxTKTT.Size = new System.Drawing.Size(100, 54);
            this.toolStripTextBoxTKTT.TextChanged += new System.EventHandler(this.toolStripTextBoxTKTT_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewQLSV);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStripQLSV);
            this.MainMenuStrip = this.menuStripQLSV;
            this.Name = "Form1";
            this.Text = "Quản lý sinh viên";
            this.menuStripQLSV.ResumeLayout(false);
            this.menuStripQLSV.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewQLSV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripQLSV;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thêmMớiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonThemMoi;
        private System.Windows.Forms.ToolStripLabel toolStripLabelThemMoi;
        private System.Windows.Forms.DataGridView dataGridViewQLSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn clSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn clMSSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn clTenSV;
        private System.Windows.Forms.DataGridViewTextBoxColumn clKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn clDTB;
        private System.Windows.Forms.ToolStripLabel toolStripLabelTKTT;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBoxTKTT;
    }
}

