namespace PP_uveda
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.partsFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblInventoryStatus = new System.Windows.Forms.Label();
            this.controlPanel = new System.Windows.Forms.Panel();
            this.btnCart = new System.Windows.Forms.Button();
            this.lblFiltersTitle = new System.Windows.Forms.Label();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.btnExportReport = new System.Windows.Forms.Button();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.btnResetFilters = new System.Windows.Forms.Button();
            this.btnApplyFilters = new System.Windows.Forms.Button();
            this.cbStockStatus = new System.Windows.Forms.ComboBox();
            this.lblStockStatus = new System.Windows.Forms.Label();
            this.cbSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cbPartType = new System.Windows.Forms.ComboBox();
            this.lblPartType = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.controlPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // partsFlowPanel
            // 
            this.partsFlowPanel.AutoScroll = true;
            this.partsFlowPanel.BackColor = System.Drawing.Color.White;
            this.partsFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.partsFlowPanel.Location = new System.Drawing.Point(0, 140);
            this.partsFlowPanel.Name = "partsFlowPanel";
            this.partsFlowPanel.Padding = new System.Windows.Forms.Padding(15);
            this.partsFlowPanel.Size = new System.Drawing.Size(1000, 500);
            this.partsFlowPanel.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(188)))));
            this.headerPanel.Controls.Add(this.lblInventoryStatus);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 100);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1000, 40);
            this.headerPanel.TabIndex = 1;
            // 
            // lblInventoryStatus
            // 
            this.lblInventoryStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInventoryStatus.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblInventoryStatus.ForeColor = System.Drawing.Color.White;
            this.lblInventoryStatus.Location = new System.Drawing.Point(0, 0);
            this.lblInventoryStatus.Name = "lblInventoryStatus";
            this.lblInventoryStatus.Size = new System.Drawing.Size(1000, 40);
            this.lblInventoryStatus.TabIndex = 0;
            this.lblInventoryStatus.Text = "Складские запасы";
            this.lblInventoryStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // controlPanel
            // 
            this.controlPanel.BackColor = System.Drawing.Color.White;
            this.controlPanel.Controls.Add(this.btnCart);
            this.controlPanel.Controls.Add(this.lblFiltersTitle);
            this.controlPanel.Controls.Add(this.logoPictureBox);
            this.controlPanel.Controls.Add(this.btnExportReport);
            this.controlPanel.Controls.Add(this.btnAddPart);
            this.controlPanel.Controls.Add(this.btnResetFilters);
            this.controlPanel.Controls.Add(this.btnApplyFilters);
            this.controlPanel.Controls.Add(this.cbStockStatus);
            this.controlPanel.Controls.Add(this.lblStockStatus);
            this.controlPanel.Controls.Add(this.cbSupplier);
            this.controlPanel.Controls.Add(this.lblSupplier);
            this.controlPanel.Controls.Add(this.cbPartType);
            this.controlPanel.Controls.Add(this.lblPartType);
            this.controlPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.controlPanel.Location = new System.Drawing.Point(0, 0);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.Size = new System.Drawing.Size(1000, 100);
            this.controlPanel.TabIndex = 2;
            // 
            // btnCart
            // 
            this.btnCart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(188)))));
            this.btnCart.FlatAppearance.BorderSize = 0;
            this.btnCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCart.ForeColor = System.Drawing.Color.White;
            this.btnCart.Location = new System.Drawing.Point(650, 15);
            this.btnCart.Name = "btnCart";
            this.btnCart.Size = new System.Drawing.Size(150, 35);
            this.btnCart.TabIndex = 26;
            this.btnCart.Text = "Корзина";
            this.btnCart.UseVisualStyleBackColor = false;
            this.btnCart.Click += new System.EventHandler(this.btnCart_Click_1);
            // 
            // lblFiltersTitle
            // 
            this.lblFiltersTitle.AutoSize = true;
            this.lblFiltersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFiltersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblFiltersTitle.Location = new System.Drawing.Point(120, 20);
            this.lblFiltersTitle.Name = "lblFiltersTitle";
            this.lblFiltersTitle.Size = new System.Drawing.Size(87, 23);
            this.lblFiltersTitle.TabIndex = 25;
            this.lblFiltersTitle.Text = "Фильтры";
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.BackColor = System.Drawing.Color.White;
            this.logoPictureBox.Image = global::PP_uveda.Properties.Resources.yveda;
            this.logoPictureBox.Location = new System.Drawing.Point(10, 10);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(100, 80);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 24;
            this.logoPictureBox.TabStop = false;
            // 
            // btnExportReport
            // 
            this.btnExportReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(188)))));
            this.btnExportReport.FlatAppearance.BorderSize = 0;
            this.btnExportReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportReport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportReport.ForeColor = System.Drawing.Color.White;
            this.btnExportReport.Location = new System.Drawing.Point(820, 55);
            this.btnExportReport.Name = "btnExportReport";
            this.btnExportReport.Size = new System.Drawing.Size(160, 35);
            this.btnExportReport.TabIndex = 9;
            this.btnExportReport.Text = "Экспорт в Excel";
            this.btnExportReport.UseVisualStyleBackColor = false;
            this.btnExportReport.Click += new System.EventHandler(this.btnExportReport_Click);
            // 
            // btnAddPart
            // 
            this.btnAddPart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddPart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(188)))));
            this.btnAddPart.FlatAppearance.BorderSize = 0;
            this.btnAddPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddPart.ForeColor = System.Drawing.Color.White;
            this.btnAddPart.Location = new System.Drawing.Point(820, 15);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(160, 35);
            this.btnAddPart.TabIndex = 8;
            this.btnAddPart.Text = "Добавить запчасть";
            this.btnAddPart.UseVisualStyleBackColor = false;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);
            // 
            // btnResetFilters
            // 
            this.btnResetFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(218)))), ((int)(((byte)(221)))));
            this.btnResetFilters.FlatAppearance.BorderSize = 0;
            this.btnResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnResetFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnResetFilters.Location = new System.Drawing.Point(700, 55);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new System.Drawing.Size(100, 35);
            this.btnResetFilters.TabIndex = 7;
            this.btnResetFilters.Text = "Сбросить";
            this.btnResetFilters.UseVisualStyleBackColor = false;
            this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);
            // 
            // btnApplyFilters
            // 
            this.btnApplyFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(119)))), ((int)(((byte)(188)))));
            this.btnApplyFilters.FlatAppearance.BorderSize = 0;
            this.btnApplyFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilters.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilters.Location = new System.Drawing.Point(580, 55);
            this.btnApplyFilters.Name = "btnApplyFilters";
            this.btnApplyFilters.Size = new System.Drawing.Size(100, 35);
            this.btnApplyFilters.TabIndex = 6;
            this.btnApplyFilters.Text = "Применить";
            this.btnApplyFilters.UseVisualStyleBackColor = false;
            this.btnApplyFilters.Click += new System.EventHandler(this.btnApplyFilters_Click);
            // 
            // cbStockStatus
            // 
            this.cbStockStatus.BackColor = System.Drawing.Color.White;
            this.cbStockStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStockStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbStockStatus.FormattingEnabled = true;
            this.cbStockStatus.Items.AddRange(new object[] {
            "Все",
            "В наличии",
            "Мало на складе",
            "Нет в наличии"});
            this.cbStockStatus.Location = new System.Drawing.Point(450, 60);
            this.cbStockStatus.Name = "cbStockStatus";
            this.cbStockStatus.Size = new System.Drawing.Size(120, 28);
            this.cbStockStatus.TabIndex = 5;
            // 
            // lblStockStatus
            // 
            this.lblStockStatus.AutoSize = true;
            this.lblStockStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblStockStatus.Location = new System.Drawing.Point(450, 40);
            this.lblStockStatus.Name = "lblStockStatus";
            this.lblStockStatus.Size = new System.Drawing.Size(141, 20);
            this.lblStockStatus.TabIndex = 4;
            this.lblStockStatus.Text = "Наличие на складе";
            // 
            // cbSupplier
            // 
            this.cbSupplier.BackColor = System.Drawing.Color.White;
            this.cbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSupplier.FormattingEnabled = true;
            this.cbSupplier.Location = new System.Drawing.Point(280, 60);
            this.cbSupplier.Name = "cbSupplier";
            this.cbSupplier.Size = new System.Drawing.Size(160, 28);
            this.cbSupplier.TabIndex = 3;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSupplier.Location = new System.Drawing.Point(280, 40);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(86, 20);
            this.lblSupplier.TabIndex = 2;
            this.lblSupplier.Text = "Поставщик";
            // 
            // cbPartType
            // 
            this.cbPartType.BackColor = System.Drawing.Color.White;
            this.cbPartType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPartType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPartType.FormattingEnabled = true;
            this.cbPartType.Location = new System.Drawing.Point(120, 60);
            this.cbPartType.Name = "cbPartType";
            this.cbPartType.Size = new System.Drawing.Size(150, 28);
            this.cbPartType.TabIndex = 1;
            // 
            // lblPartType
            // 
            this.lblPartType.AutoSize = true;
            this.lblPartType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPartType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPartType.Location = new System.Drawing.Point(120, 40);
            this.lblPartType.Name = "lblPartType";
            this.lblPartType.Size = new System.Drawing.Size(35, 20);
            this.lblPartType.TabIndex = 0;
            this.lblPartType.Text = "Тип";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.partsFlowPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.controlPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление складом автозапчастей";
            this.headerPanel.ResumeLayout(false);
            this.controlPanel.ResumeLayout(false);
            this.controlPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel partsFlowPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblInventoryStatus;
        private System.Windows.Forms.Panel controlPanel;
        private System.Windows.Forms.ComboBox cbPartType;
        private System.Windows.Forms.Label lblPartType;
        private System.Windows.Forms.ComboBox cbSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cbStockStatus;
        private System.Windows.Forms.Label lblStockStatus;
        private System.Windows.Forms.Button btnApplyFilters;
        private System.Windows.Forms.Button btnResetFilters;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.Button btnExportReport;
        private System.Windows.Forms.Label lblFiltersTitle;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Button btnCart;
    }
}