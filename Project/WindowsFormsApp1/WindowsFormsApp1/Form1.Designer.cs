namespace WindowsFormsApp1
{
    partial class Form1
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
            this.pnlTopBanner = new System.Windows.Forms.Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblBannerSubtitle = new System.Windows.Forms.Label();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.grpRoomSearch = new System.Windows.Forms.GroupBox();
            this.btnShowAllRooms = new System.Windows.Forms.Button();
            this.btnSearchRooms = new System.Windows.Forms.Button();
            this.cboFilterRoomStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.grpRoomForm = new System.Windows.Forms.GroupBox();
            this.btnRoomClear = new System.Windows.Forms.Button();
            this.btnRoomDelete = new System.Windows.Forms.Button();
            this.btnRoomUpdate = new System.Windows.Forms.Button();
            this.btnRoomAdd = new System.Windows.Forms.Button();
            this.cboRoomIsVacant = new System.Windows.Forms.ComboBox();
            this.lblRoomIsVacant = new System.Windows.Forms.Label();
            this.numRoomFloor = new System.Windows.Forms.NumericUpDown();
            this.lblRoomFloor = new System.Windows.Forms.Label();
            this.txtRoomNo = new System.Windows.Forms.TextBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.tabFacilityTypes = new System.Windows.Forms.TabPage();
            this.dgvFacilityTypes = new System.Windows.Forms.DataGridView();
            this.grpTypeForm = new System.Windows.Forms.GroupBox();
            this.btnTypeClear = new System.Windows.Forms.Button();
            this.btnTypeDelete = new System.Windows.Forms.Button();
            this.btnTypeUpdate = new System.Windows.Forms.Button();
            this.btnTypeAdd = new System.Windows.Forms.Button();
            this.txtTypeDetails = new System.Windows.Forms.TextBox();
            this.lblTypeDetails = new System.Windows.Forms.Label();
            this.txtTypeName = new System.Windows.Forms.TextBox();
            this.lblTypeName = new System.Windows.Forms.Label();
            this.txtTypeId = new System.Windows.Forms.TextBox();
            this.lblTypeId = new System.Windows.Forms.Label();
            this.tabFacilities = new System.Windows.Forms.TabPage();
            this.dgvFacilities = new System.Windows.Forms.DataGridView();
            this.grpFacilitySearch = new System.Windows.Forms.GroupBox();
            this.btnShowAllFacilities = new System.Windows.Forms.Button();
            this.btnSearchFacilities = new System.Windows.Forms.Button();
            this.cboSearchFacilityRoom = new System.Windows.Forms.ComboBox();
            this.lblSearchFacilityRoom = new System.Windows.Forms.Label();
            this.grpFacilityForm = new System.Windows.Forms.GroupBox();
            this.btnFacilityClear = new System.Windows.Forms.Button();
            this.btnFacilityDelete = new System.Windows.Forms.Button();
            this.btnFacilityUpdate = new System.Windows.Forms.Button();
            this.btnFacilityAdd = new System.Windows.Forms.Button();
            this.picFacilityImage = new System.Windows.Forms.PictureBox();
            this.btnBrowseFacilityImage = new System.Windows.Forms.Button();
            this.txtFacilityImage = new System.Windows.Forms.TextBox();
            this.lblFacilityImage = new System.Windows.Forms.Label();
            this.txtFacilityDetails = new System.Windows.Forms.TextBox();
            this.lblFacilityDetails = new System.Windows.Forms.Label();
            this.dtpFacilityPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.lblFacilityPurchaseDate = new System.Windows.Forms.Label();
            this.cboFacilityRoom = new System.Windows.Forms.ComboBox();
            this.lblFacilityRoom = new System.Windows.Forms.Label();
            this.cboFacilityType = new System.Windows.Forms.ComboBox();
            this.lblFacilityType = new System.Windows.Forms.Label();
            this.numFacilityPrice = new System.Windows.Forms.NumericUpDown();
            this.lblFacilityPrice = new System.Windows.Forms.Label();
            this.txtFacilityName = new System.Windows.Forms.TextBox();
            this.lblFacilityName = new System.Windows.Forms.Label();
            this.txtFacilityId = new System.Windows.Forms.TextBox();
            this.lblFacilityId = new System.Windows.Forms.Label();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.grpUserSearch = new System.Windows.Forms.GroupBox();
            this.btnShowAllUsers = new System.Windows.Forms.Button();
            this.btnSearchUsers = new System.Windows.Forms.Button();
            this.txtSearchUserName = new System.Windows.Forms.TextBox();
            this.lblSearchUserName = new System.Windows.Forms.Label();
            this.grpUserForm = new System.Windows.Forms.GroupBox();
            this.btnUserClear = new System.Windows.Forms.Button();
            this.btnUserDelete = new System.Windows.Forms.Button();
            this.btnUserUpdate = new System.Windows.Forms.Button();
            this.btnUserAdd = new System.Windows.Forms.Button();
            this.picProfileImage = new System.Windows.Forms.PictureBox();
            this.btnBrowseProfileImage = new System.Windows.Forms.Button();
            this.txtProfileImage = new System.Windows.Forms.TextBox();
            this.lblProfileImage = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.dtpRegisterDate = new System.Windows.Forms.DateTimePicker();
            this.lblRegisterDate = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCitizenId = new System.Windows.Forms.TextBox();
            this.lblCitizenId = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.lblUserId = new System.Windows.Forms.Label();
            this.tabRentals = new System.Windows.Forms.TabPage();
            this.dgvRentals = new System.Windows.Forms.DataGridView();
            this.grpRentalForm = new System.Windows.Forms.GroupBox();
            this.btnRentalClear = new System.Windows.Forms.Button();
            this.btnRentalDelete = new System.Windows.Forms.Button();
            this.btnRentalUpdate = new System.Windows.Forms.Button();
            this.btnRentalAdd = new System.Windows.Forms.Button();
            this.dtpRentalEndDate = new System.Windows.Forms.DateTimePicker();
            this.chkRentalHasEndDate = new System.Windows.Forms.CheckBox();
            this.dtpRentalStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblRentalStartDate = new System.Windows.Forms.Label();
            this.cboRentalUser = new System.Windows.Forms.ComboBox();
            this.lblRentalUser = new System.Windows.Forms.Label();
            this.cboRentalRoom = new System.Windows.Forms.ComboBox();
            this.lblRentalRoom = new System.Windows.Forms.Label();
            this.txtRentalId = new System.Windows.Forms.TextBox();
            this.lblRentalId = new System.Windows.Forms.Label();
            this.tabPayments = new System.Windows.Forms.TabPage();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.grpPaymentForm = new System.Windows.Forms.GroupBox();
            this.btnPaymentClear = new System.Windows.Forms.Button();
            this.btnPaymentDelete = new System.Windows.Forms.Button();
            this.btnPaymentUpdate = new System.Windows.Forms.Button();
            this.btnPaymentAdd = new System.Windows.Forms.Button();
            this.numAmountPaid = new System.Windows.Forms.NumericUpDown();
            this.lblAmountPaid = new System.Windows.Forms.Label();
            this.dtpPaymentYear = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentYear = new System.Windows.Forms.Label();
            this.cboInstallmentMonth = new System.Windows.Forms.ComboBox();
            this.lblInstallmentMonth = new System.Windows.Forms.Label();
            this.numInstallmentNo = new System.Windows.Forms.NumericUpDown();
            this.lblInstallmentNo = new System.Windows.Forms.Label();
            this.cboPaymentRental = new System.Windows.Forms.ComboBox();
            this.lblPaymentRental = new System.Windows.Forms.Label();
            this.tabSearchHistory = new System.Windows.Forms.TabPage();
            this.splitHistory = new System.Windows.Forms.SplitContainer();
            this.grpHistoryRentals = new System.Windows.Forms.GroupBox();
            this.dgvHistoryRentals = new System.Windows.Forms.DataGridView();
            this.grpHistoryPayments = new System.Windows.Forms.GroupBox();
            this.dgvHistoryPayments = new System.Windows.Forms.DataGridView();
            this.lblHistoryTotalPaid = new System.Windows.Forms.Label();
            this.grpSearchHistory = new System.Windows.Forms.GroupBox();
            this.btnResetHistory = new System.Windows.Forms.Button();
            this.btnSearchHistory = new System.Windows.Forms.Button();
            this.txtSearchHistoryTenant = new System.Windows.Forms.TextBox();
            this.lblSearchHistoryTenant = new System.Windows.Forms.Label();
            this.pnlTopBanner.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.grpRoomSearch.SuspendLayout();
            this.grpRoomForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRoomFloor)).BeginInit();
            this.tabFacilityTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacilityTypes)).BeginInit();
            this.grpTypeForm.SuspendLayout();
            this.tabFacilities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacilities)).BeginInit();
            this.grpFacilitySearch.SuspendLayout();
            this.grpFacilityForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFacilityImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFacilityPrice)).BeginInit();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.grpUserSearch.SuspendLayout();
            this.grpUserForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfileImage)).BeginInit();
            this.tabRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.grpRentalForm.SuspendLayout();
            this.tabPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            this.grpPaymentForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountPaid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInstallmentNo)).BeginInit();
            this.tabSearchHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitHistory)).BeginInit();
            this.splitHistory.Panel1.SuspendLayout();
            this.splitHistory.Panel2.SuspendLayout();
            this.splitHistory.SuspendLayout();
            this.grpHistoryRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryRentals)).BeginInit();
            this.grpHistoryPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryPayments)).BeginInit();
            this.grpSearchHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBanner
            // 
            this.pnlTopBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.pnlTopBanner.Controls.Add(this.lblDbStatus);
            this.pnlTopBanner.Controls.Add(this.lblBannerSubtitle);
            this.pnlTopBanner.Controls.Add(this.lblBannerTitle);
            this.pnlTopBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBanner.Name = "pnlTopBanner";
            this.pnlTopBanner.Size = new System.Drawing.Size(1184, 70);
            this.pnlTopBanner.TabIndex = 0;
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblDbStatus.Location = new System.Drawing.Point(850, 24);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(320, 23);
            this.lblDbStatus.TabIndex = 2;
            this.lblDbStatus.Text = "● Database: Connected";
            this.lblDbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBannerSubtitle
            // 
            this.lblBannerSubtitle.AutoSize = true;
            this.lblBannerSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBannerSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.lblBannerSubtitle.Location = new System.Drawing.Point(21, 42);
            this.lblBannerSubtitle.Name = "lblBannerSubtitle";
            this.lblBannerSubtitle.Size = new System.Drawing.Size(492, 17);
            this.lblBannerSubtitle.TabIndex = 1;
            this.lblBannerSubtitle.Text = "จัดการข้อมูลห้องพัก | ประเภทสิ่งอำนวยความสะดวก | อุปกรณ์ในห้อง | ผู้เช่า | การเช่" +
    "า | การชำระเงิน";
            // 
            // lblBannerTitle
            // 
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBannerTitle.ForeColor = System.Drawing.Color.White;
            this.lblBannerTitle.Location = new System.Drawing.Point(16, 10);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(375, 30);
            this.lblBannerTitle.TabIndex = 0;
            this.lblBannerTitle.Text = "🏢 ระบบบริหารจัดการ RP Apartment";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabRooms);
            this.tabControlMain.Controls.Add(this.tabFacilityTypes);
            this.tabControlMain.Controls.Add(this.tabFacilities);
            this.tabControlMain.Controls.Add(this.tabUsers);
            this.tabControlMain.Controls.Add(this.tabRentals);
            this.tabControlMain.Controls.Add(this.tabPayments);
            this.tabControlMain.Controls.Add(this.tabSearchHistory);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlMain.ItemSize = new System.Drawing.Size(155, 30);
            this.tabControlMain.Location = new System.Drawing.Point(0, 70);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1184, 691);
            this.tabControlMain.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControlMain.TabIndex = 1;
            this.tabControlMain.SelectedIndexChanged += new System.EventHandler(this.TabControlMain_SelectedIndexChanged);
            // 
            // tabRooms
            // 
            this.tabRooms.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabRooms.Controls.Add(this.dgvRooms);
            this.tabRooms.Controls.Add(this.grpRoomSearch);
            this.tabRooms.Controls.Add(this.grpRoomForm);
            this.tabRooms.Location = new System.Drawing.Point(4, 34);
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Padding = new System.Windows.Forms.Padding(12);
            this.tabRooms.Size = new System.Drawing.Size(1176, 653);
            this.tabRooms.TabIndex = 0;
            this.tabRooms.Text = "1. ข้อมูลห้องพัก";
            // 
            // dgvRooms
            // 
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRooms.Location = new System.Drawing.Point(12, 196);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(1152, 445);
            this.dgvRooms.TabIndex = 2;
            this.dgvRooms.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRooms_CellClick);
            // 
            // grpRoomSearch
            // 
            this.grpRoomSearch.Controls.Add(this.btnShowAllRooms);
            this.grpRoomSearch.Controls.Add(this.btnSearchRooms);
            this.grpRoomSearch.Controls.Add(this.cboFilterRoomStatus);
            this.grpRoomSearch.Controls.Add(this.lblFilterStatus);
            this.grpRoomSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpRoomSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRoomSearch.Location = new System.Drawing.Point(12, 132);
            this.grpRoomSearch.Name = "grpRoomSearch";
            this.grpRoomSearch.Size = new System.Drawing.Size(1152, 64);
            this.grpRoomSearch.TabIndex = 1;
            this.grpRoomSearch.TabStop = false;
            this.grpRoomSearch.Text = "🔍 ค้นหาห้องพัก (ข้อ 8: ค้นหาตามสถานะห้อง ว่าง/ไม่ว่าง)";
            // 
            // btnShowAllRooms
            // 
            this.btnShowAllRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnShowAllRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAllRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAllRooms.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllRooms.ForeColor = System.Drawing.Color.White;
            this.btnShowAllRooms.Location = new System.Drawing.Point(395, 21);
            this.btnShowAllRooms.Name = "btnShowAllRooms";
            this.btnShowAllRooms.Size = new System.Drawing.Size(110, 30);
            this.btnShowAllRooms.TabIndex = 3;
            this.btnShowAllRooms.Text = "แสดงทั้งหมด";
            this.btnShowAllRooms.UseVisualStyleBackColor = false;
            this.btnShowAllRooms.Click += new System.EventHandler(this.BtnShowAllRooms_Click);
            // 
            // btnSearchRooms
            // 
            this.btnSearchRooms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnSearchRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchRooms.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchRooms.ForeColor = System.Drawing.Color.White;
            this.btnSearchRooms.Location = new System.Drawing.Point(292, 21);
            this.btnSearchRooms.Name = "btnSearchRooms";
            this.btnSearchRooms.Size = new System.Drawing.Size(95, 30);
            this.btnSearchRooms.TabIndex = 2;
            this.btnSearchRooms.Text = "🔍 ค้นหา";
            this.btnSearchRooms.UseVisualStyleBackColor = false;
            this.btnSearchRooms.Click += new System.EventHandler(this.BtnSearchRooms_Click);
            // 
            // cboFilterRoomStatus
            // 
            this.cboFilterRoomStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterRoomStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilterRoomStatus.FormattingEnabled = true;
            this.cboFilterRoomStatus.Items.AddRange(new object[] {
            "ทั้งหมด",
            "ห้องว่าง (Vacant)",
            "ห้องไม่ว่าง (Occupied)"});
            this.cboFilterRoomStatus.Location = new System.Drawing.Point(100, 24);
            this.cboFilterRoomStatus.Name = "cboFilterRoomStatus";
            this.cboFilterRoomStatus.Size = new System.Drawing.Size(180, 25);
            this.cboFilterRoomStatus.TabIndex = 1;
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.AutoSize = true;
            this.lblFilterStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterStatus.Location = new System.Drawing.Point(20, 28);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(63, 17);
            this.lblFilterStatus.TabIndex = 0;
            this.lblFilterStatus.Text = "สถานะห้อง:";
            // 
            // grpRoomForm
            // 
            this.grpRoomForm.Controls.Add(this.btnRoomClear);
            this.grpRoomForm.Controls.Add(this.btnRoomDelete);
            this.grpRoomForm.Controls.Add(this.btnRoomUpdate);
            this.grpRoomForm.Controls.Add(this.btnRoomAdd);
            this.grpRoomForm.Controls.Add(this.cboRoomIsVacant);
            this.grpRoomForm.Controls.Add(this.lblRoomIsVacant);
            this.grpRoomForm.Controls.Add(this.numRoomFloor);
            this.grpRoomForm.Controls.Add(this.lblRoomFloor);
            this.grpRoomForm.Controls.Add(this.txtRoomNo);
            this.grpRoomForm.Controls.Add(this.lblRoomNo);
            this.grpRoomForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpRoomForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRoomForm.Location = new System.Drawing.Point(12, 12);
            this.grpRoomForm.Name = "grpRoomForm";
            this.grpRoomForm.Size = new System.Drawing.Size(1152, 120);
            this.grpRoomForm.TabIndex = 0;
            this.grpRoomForm.TabStop = false;
            this.grpRoomForm.Text = "จัดการข้อมูลห้องพัก (ข้อ 1: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnRoomClear
            // 
            this.btnRoomClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnRoomClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoomClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoomClear.ForeColor = System.Drawing.Color.White;
            this.btnRoomClear.Location = new System.Drawing.Point(415, 72);
            this.btnRoomClear.Name = "btnRoomClear";
            this.btnRoomClear.Size = new System.Drawing.Size(95, 32);
            this.btnRoomClear.TabIndex = 9;
            this.btnRoomClear.Text = "🔄 ล้างฟอร์ม";
            this.btnRoomClear.UseVisualStyleBackColor = false;
            this.btnRoomClear.Click += new System.EventHandler(this.BtnRoomClear_Click);
            // 
            // btnRoomDelete
            // 
            this.btnRoomDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnRoomDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoomDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoomDelete.ForeColor = System.Drawing.Color.White;
            this.btnRoomDelete.Location = new System.Drawing.Point(310, 72);
            this.btnRoomDelete.Name = "btnRoomDelete";
            this.btnRoomDelete.Size = new System.Drawing.Size(95, 32);
            this.btnRoomDelete.TabIndex = 8;
            this.btnRoomDelete.Text = "🗑️ ลบ";
            this.btnRoomDelete.UseVisualStyleBackColor = false;
            this.btnRoomDelete.Click += new System.EventHandler(this.BtnRoomDelete_Click);
            // 
            // btnRoomUpdate
            // 
            this.btnRoomUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnRoomUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoomUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoomUpdate.ForeColor = System.Drawing.Color.White;
            this.btnRoomUpdate.Location = new System.Drawing.Point(205, 72);
            this.btnRoomUpdate.Name = "btnRoomUpdate";
            this.btnRoomUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnRoomUpdate.TabIndex = 7;
            this.btnRoomUpdate.Text = "✏️ แก้ไข";
            this.btnRoomUpdate.UseVisualStyleBackColor = false;
            this.btnRoomUpdate.Click += new System.EventHandler(this.BtnRoomUpdate_Click);
            // 
            // btnRoomAdd
            // 
            this.btnRoomAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnRoomAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoomAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRoomAdd.ForeColor = System.Drawing.Color.White;
            this.btnRoomAdd.Location = new System.Drawing.Point(100, 72);
            this.btnRoomAdd.Name = "btnRoomAdd";
            this.btnRoomAdd.Size = new System.Drawing.Size(95, 32);
            this.btnRoomAdd.TabIndex = 6;
            this.btnRoomAdd.Text = "➕ เพิ่มห้อง";
            this.btnRoomAdd.UseVisualStyleBackColor = false;
            this.btnRoomAdd.Click += new System.EventHandler(this.BtnRoomAdd_Click);
            // 
            // cboRoomIsVacant
            // 
            this.cboRoomIsVacant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoomIsVacant.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRoomIsVacant.FormattingEnabled = true;
            this.cboRoomIsVacant.Items.AddRange(new object[] {
            "ว่าง (Yes)",
            "ไม่ว่าง (No)"});
            this.cboRoomIsVacant.Location = new System.Drawing.Point(479, 29);
            this.cboRoomIsVacant.Name = "cboRoomIsVacant";
            this.cboRoomIsVacant.Size = new System.Drawing.Size(130, 25);
            this.cboRoomIsVacant.TabIndex = 5;
            // 
            // lblRoomIsVacant
            // 
            this.lblRoomIsVacant.AutoSize = true;
            this.lblRoomIsVacant.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomIsVacant.Location = new System.Drawing.Point(400, 32);
            this.lblRoomIsVacant.Name = "lblRoomIsVacant";
            this.lblRoomIsVacant.Size = new System.Drawing.Size(63, 17);
            this.lblRoomIsVacant.TabIndex = 4;
            this.lblRoomIsVacant.Text = "สถานะห้อง:";
            // 
            // numRoomFloor
            // 
            this.numRoomFloor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numRoomFloor.Location = new System.Drawing.Point(292, 29);
            this.numRoomFloor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRoomFloor.Name = "numRoomFloor";
            this.numRoomFloor.Size = new System.Drawing.Size(80, 24);
            this.numRoomFloor.TabIndex = 3;
            this.numRoomFloor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblRoomFloor
            // 
            this.lblRoomFloor.AutoSize = true;
            this.lblRoomFloor.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomFloor.Location = new System.Drawing.Point(260, 32);
            this.lblRoomFloor.Name = "lblRoomFloor";
            this.lblRoomFloor.Size = new System.Drawing.Size(27, 17);
            this.lblRoomFloor.TabIndex = 2;
            this.lblRoomFloor.Text = "ชั้น:";
            // 
            // txtRoomNo
            // 
            this.txtRoomNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomNo.Location = new System.Drawing.Point(100, 29);
            this.txtRoomNo.MaxLength = 10;
            this.txtRoomNo.Name = "txtRoomNo";
            this.txtRoomNo.Size = new System.Drawing.Size(120, 24);
            this.txtRoomNo.TabIndex = 1;
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.AutoSize = true;
            this.lblRoomNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomNo.Location = new System.Drawing.Point(20, 32);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(77, 17);
            this.lblRoomNo.TabIndex = 0;
            this.lblRoomNo.Text = "หมายเลขห้อง:";
            // 
            // tabFacilityTypes
            // 
            this.tabFacilityTypes.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabFacilityTypes.Controls.Add(this.dgvFacilityTypes);
            this.tabFacilityTypes.Controls.Add(this.grpTypeForm);
            this.tabFacilityTypes.Location = new System.Drawing.Point(4, 34);
            this.tabFacilityTypes.Name = "tabFacilityTypes";
            this.tabFacilityTypes.Padding = new System.Windows.Forms.Padding(12);
            this.tabFacilityTypes.Size = new System.Drawing.Size(1176, 653);
            this.tabFacilityTypes.TabIndex = 1;
            this.tabFacilityTypes.Text = "2. ประเภทสิ่งอำนวยความสะดวก";
            // 
            // dgvFacilityTypes
            // 
            this.dgvFacilityTypes.AllowUserToAddRows = false;
            this.dgvFacilityTypes.AllowUserToDeleteRows = false;
            this.dgvFacilityTypes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFacilityTypes.BackgroundColor = System.Drawing.Color.White;
            this.dgvFacilityTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacilityTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFacilityTypes.Location = new System.Drawing.Point(12, 172);
            this.dgvFacilityTypes.MultiSelect = false;
            this.dgvFacilityTypes.Name = "dgvFacilityTypes";
            this.dgvFacilityTypes.ReadOnly = true;
            this.dgvFacilityTypes.RowHeadersVisible = false;
            this.dgvFacilityTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFacilityTypes.Size = new System.Drawing.Size(1152, 469);
            this.dgvFacilityTypes.TabIndex = 1;
            this.dgvFacilityTypes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvFacilityTypes_CellClick);
            // 
            // grpTypeForm
            // 
            this.grpTypeForm.Controls.Add(this.btnTypeClear);
            this.grpTypeForm.Controls.Add(this.btnTypeDelete);
            this.grpTypeForm.Controls.Add(this.btnTypeUpdate);
            this.grpTypeForm.Controls.Add(this.btnTypeAdd);
            this.grpTypeForm.Controls.Add(this.txtTypeDetails);
            this.grpTypeForm.Controls.Add(this.lblTypeDetails);
            this.grpTypeForm.Controls.Add(this.txtTypeName);
            this.grpTypeForm.Controls.Add(this.lblTypeName);
            this.grpTypeForm.Controls.Add(this.txtTypeId);
            this.grpTypeForm.Controls.Add(this.lblTypeId);
            this.grpTypeForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpTypeForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpTypeForm.Location = new System.Drawing.Point(12, 12);
            this.grpTypeForm.Name = "grpTypeForm";
            this.grpTypeForm.Size = new System.Drawing.Size(1152, 160);
            this.grpTypeForm.TabIndex = 0;
            this.grpTypeForm.TabStop = false;
            this.grpTypeForm.Text = "จัดการประเภทสิ่งอำนวยความสะดวก (ข้อ 2: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnTypeClear
            // 
            this.btnTypeClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnTypeClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTypeClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTypeClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTypeClear.ForeColor = System.Drawing.Color.White;
            this.btnTypeClear.Location = new System.Drawing.Point(420, 116);
            this.btnTypeClear.Name = "btnTypeClear";
            this.btnTypeClear.Size = new System.Drawing.Size(95, 32);
            this.btnTypeClear.TabIndex = 9;
            this.btnTypeClear.Text = "🔄 ล้างฟอร์ม";
            this.btnTypeClear.UseVisualStyleBackColor = false;
            this.btnTypeClear.Click += new System.EventHandler(this.BtnTypeClear_Click);
            // 
            // btnTypeDelete
            // 
            this.btnTypeDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnTypeDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTypeDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTypeDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTypeDelete.ForeColor = System.Drawing.Color.White;
            this.btnTypeDelete.Location = new System.Drawing.Point(315, 116);
            this.btnTypeDelete.Name = "btnTypeDelete";
            this.btnTypeDelete.Size = new System.Drawing.Size(95, 32);
            this.btnTypeDelete.TabIndex = 8;
            this.btnTypeDelete.Text = "🗑️ ลบ";
            this.btnTypeDelete.UseVisualStyleBackColor = false;
            this.btnTypeDelete.Click += new System.EventHandler(this.BtnTypeDelete_Click);
            // 
            // btnTypeUpdate
            // 
            this.btnTypeUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnTypeUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTypeUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTypeUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTypeUpdate.ForeColor = System.Drawing.Color.White;
            this.btnTypeUpdate.Location = new System.Drawing.Point(210, 116);
            this.btnTypeUpdate.Name = "btnTypeUpdate";
            this.btnTypeUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnTypeUpdate.TabIndex = 7;
            this.btnTypeUpdate.Text = "✏️ แก้ไข";
            this.btnTypeUpdate.UseVisualStyleBackColor = false;
            this.btnTypeUpdate.Click += new System.EventHandler(this.BtnTypeUpdate_Click);
            // 
            // btnTypeAdd
            // 
            this.btnTypeAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnTypeAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTypeAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTypeAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTypeAdd.ForeColor = System.Drawing.Color.White;
            this.btnTypeAdd.Location = new System.Drawing.Point(100, 116);
            this.btnTypeAdd.Name = "btnTypeAdd";
            this.btnTypeAdd.Size = new System.Drawing.Size(100, 32);
            this.btnTypeAdd.TabIndex = 6;
            this.btnTypeAdd.Text = "➕ เพิ่มประเภท";
            this.btnTypeAdd.UseVisualStyleBackColor = false;
            this.btnTypeAdd.Click += new System.EventHandler(this.BtnTypeAdd_Click);
            // 
            // txtTypeDetails
            // 
            this.txtTypeDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTypeDetails.Location = new System.Drawing.Point(100, 65);
            this.txtTypeDetails.Multiline = true;
            this.txtTypeDetails.Name = "txtTypeDetails";
            this.txtTypeDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTypeDetails.Size = new System.Drawing.Size(495, 42);
            this.txtTypeDetails.TabIndex = 5;
            // 
            // lblTypeDetails
            // 
            this.lblTypeDetails.AutoSize = true;
            this.lblTypeDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeDetails.Location = new System.Drawing.Point(20, 68);
            this.lblTypeDetails.Name = "lblTypeDetails";
            this.lblTypeDetails.Size = new System.Drawing.Size(61, 17);
            this.lblTypeDetails.TabIndex = 4;
            this.lblTypeDetails.Text = "ข้อมูลอื่นๆ:";
            // 
            // txtTypeName
            // 
            this.txtTypeName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTypeName.Location = new System.Drawing.Point(335, 29);
            this.txtTypeName.MaxLength = 100;
            this.txtTypeName.Name = "txtTypeName";
            this.txtTypeName.Size = new System.Drawing.Size(260, 24);
            this.txtTypeName.TabIndex = 3;
            // 
            // lblTypeName
            // 
            this.lblTypeName.AutoSize = true;
            this.lblTypeName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeName.Location = new System.Drawing.Point(265, 32);
            this.lblTypeName.Name = "lblTypeName";
            this.lblTypeName.Size = new System.Drawing.Size(62, 17);
            this.lblTypeName.TabIndex = 2;
            this.lblTypeName.Text = "ชื่อประเภท:";
            // 
            // txtTypeId
            // 
            this.txtTypeId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTypeId.Location = new System.Drawing.Point(100, 29);
            this.txtTypeId.MaxLength = 10;
            this.txtTypeId.Name = "txtTypeId";
            this.txtTypeId.Size = new System.Drawing.Size(140, 24);
            this.txtTypeId.TabIndex = 1;
            // 
            // lblTypeId
            // 
            this.lblTypeId.AutoSize = true;
            this.lblTypeId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeId.Location = new System.Drawing.Point(20, 32);
            this.lblTypeId.Name = "lblTypeId";
            this.lblTypeId.Size = new System.Drawing.Size(68, 17);
            this.lblTypeId.TabIndex = 0;
            this.lblTypeId.Text = "รหัสประเภท:";
            // 
            // tabFacilities
            // 
            this.tabFacilities.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabFacilities.Controls.Add(this.dgvFacilities);
            this.tabFacilities.Controls.Add(this.grpFacilitySearch);
            this.tabFacilities.Controls.Add(this.grpFacilityForm);
            this.tabFacilities.Location = new System.Drawing.Point(4, 34);
            this.tabFacilities.Name = "tabFacilities";
            this.tabFacilities.Padding = new System.Windows.Forms.Padding(12);
            this.tabFacilities.Size = new System.Drawing.Size(1176, 653);
            this.tabFacilities.TabIndex = 2;
            this.tabFacilities.Text = "3. สิ่งอำนวยความสะดวกในห้องพัก";
            // 
            // dgvFacilities
            // 
            this.dgvFacilities.AllowUserToAddRows = false;
            this.dgvFacilities.AllowUserToDeleteRows = false;
            this.dgvFacilities.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFacilities.BackgroundColor = System.Drawing.Color.White;
            this.dgvFacilities.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacilities.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFacilities.Location = new System.Drawing.Point(12, 306);
            this.dgvFacilities.MultiSelect = false;
            this.dgvFacilities.Name = "dgvFacilities";
            this.dgvFacilities.ReadOnly = true;
            this.dgvFacilities.RowHeadersVisible = false;
            this.dgvFacilities.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFacilities.Size = new System.Drawing.Size(1152, 335);
            this.dgvFacilities.TabIndex = 2;
            this.dgvFacilities.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvFacilities_CellClick);
            // 
            // grpFacilitySearch
            // 
            this.grpFacilitySearch.Controls.Add(this.btnShowAllFacilities);
            this.grpFacilitySearch.Controls.Add(this.btnSearchFacilities);
            this.grpFacilitySearch.Controls.Add(this.cboSearchFacilityRoom);
            this.grpFacilitySearch.Controls.Add(this.lblSearchFacilityRoom);
            this.grpFacilitySearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFacilitySearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFacilitySearch.Location = new System.Drawing.Point(12, 242);
            this.grpFacilitySearch.Name = "grpFacilitySearch";
            this.grpFacilitySearch.Size = new System.Drawing.Size(1152, 64);
            this.grpFacilitySearch.TabIndex = 1;
            this.grpFacilitySearch.TabStop = false;
            this.grpFacilitySearch.Text = "🔍 ค้นหาอุปกรณ์ในห้องพัก (ข้อ 7: ค้นหาจากหมายเลขห้อง)";
            // 
            // btnShowAllFacilities
            // 
            this.btnShowAllFacilities.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnShowAllFacilities.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAllFacilities.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAllFacilities.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllFacilities.ForeColor = System.Drawing.Color.White;
            this.btnShowAllFacilities.Location = new System.Drawing.Point(385, 21);
            this.btnShowAllFacilities.Name = "btnShowAllFacilities";
            this.btnShowAllFacilities.Size = new System.Drawing.Size(110, 30);
            this.btnShowAllFacilities.TabIndex = 3;
            this.btnShowAllFacilities.Text = "แสดงทั้งหมด";
            this.btnShowAllFacilities.UseVisualStyleBackColor = false;
            this.btnShowAllFacilities.Click += new System.EventHandler(this.BtnShowAllFacilities_Click);
            // 
            // btnSearchFacilities
            // 
            this.btnSearchFacilities.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnSearchFacilities.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchFacilities.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchFacilities.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchFacilities.ForeColor = System.Drawing.Color.White;
            this.btnSearchFacilities.Location = new System.Drawing.Point(280, 21);
            this.btnSearchFacilities.Name = "btnSearchFacilities";
            this.btnSearchFacilities.Size = new System.Drawing.Size(95, 30);
            this.btnSearchFacilities.TabIndex = 2;
            this.btnSearchFacilities.Text = "🔍 ค้นหา";
            this.btnSearchFacilities.UseVisualStyleBackColor = false;
            this.btnSearchFacilities.Click += new System.EventHandler(this.BtnSearchFacilities_Click);
            // 
            // cboSearchFacilityRoom
            // 
            this.cboSearchFacilityRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchFacilityRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSearchFacilityRoom.FormattingEnabled = true;
            this.cboSearchFacilityRoom.Location = new System.Drawing.Point(110, 24);
            this.cboSearchFacilityRoom.Name = "cboSearchFacilityRoom";
            this.cboSearchFacilityRoom.Size = new System.Drawing.Size(160, 25);
            this.cboSearchFacilityRoom.TabIndex = 1;
            // 
            // lblSearchFacilityRoom
            // 
            this.lblSearchFacilityRoom.AutoSize = true;
            this.lblSearchFacilityRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchFacilityRoom.Location = new System.Drawing.Point(15, 28);
            this.lblSearchFacilityRoom.Name = "lblSearchFacilityRoom";
            this.lblSearchFacilityRoom.Size = new System.Drawing.Size(77, 17);
            this.lblSearchFacilityRoom.TabIndex = 0;
            this.lblSearchFacilityRoom.Text = "หมายเลขห้อง:";
            // 
            // grpFacilityForm
            // 
            this.grpFacilityForm.Controls.Add(this.btnFacilityClear);
            this.grpFacilityForm.Controls.Add(this.btnFacilityDelete);
            this.grpFacilityForm.Controls.Add(this.btnFacilityUpdate);
            this.grpFacilityForm.Controls.Add(this.btnFacilityAdd);
            this.grpFacilityForm.Controls.Add(this.picFacilityImage);
            this.grpFacilityForm.Controls.Add(this.btnBrowseFacilityImage);
            this.grpFacilityForm.Controls.Add(this.txtFacilityImage);
            this.grpFacilityForm.Controls.Add(this.lblFacilityImage);
            this.grpFacilityForm.Controls.Add(this.txtFacilityDetails);
            this.grpFacilityForm.Controls.Add(this.lblFacilityDetails);
            this.grpFacilityForm.Controls.Add(this.dtpFacilityPurchaseDate);
            this.grpFacilityForm.Controls.Add(this.lblFacilityPurchaseDate);
            this.grpFacilityForm.Controls.Add(this.cboFacilityRoom);
            this.grpFacilityForm.Controls.Add(this.lblFacilityRoom);
            this.grpFacilityForm.Controls.Add(this.cboFacilityType);
            this.grpFacilityForm.Controls.Add(this.lblFacilityType);
            this.grpFacilityForm.Controls.Add(this.numFacilityPrice);
            this.grpFacilityForm.Controls.Add(this.lblFacilityPrice);
            this.grpFacilityForm.Controls.Add(this.txtFacilityName);
            this.grpFacilityForm.Controls.Add(this.lblFacilityName);
            this.grpFacilityForm.Controls.Add(this.txtFacilityId);
            this.grpFacilityForm.Controls.Add(this.lblFacilityId);
            this.grpFacilityForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFacilityForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFacilityForm.Location = new System.Drawing.Point(12, 12);
            this.grpFacilityForm.Name = "grpFacilityForm";
            this.grpFacilityForm.Size = new System.Drawing.Size(1152, 230);
            this.grpFacilityForm.TabIndex = 0;
            this.grpFacilityForm.TabStop = false;
            this.grpFacilityForm.Text = "จัดการสิ่งอำนวยความสะดวกในห้องพัก (ข้อ 3: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnFacilityClear
            // 
            this.btnFacilityClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnFacilityClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacilityClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacilityClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilityClear.ForeColor = System.Drawing.Color.White;
            this.btnFacilityClear.Location = new System.Drawing.Point(435, 180);
            this.btnFacilityClear.Name = "btnFacilityClear";
            this.btnFacilityClear.Size = new System.Drawing.Size(95, 32);
            this.btnFacilityClear.TabIndex = 21;
            this.btnFacilityClear.Text = "🔄 ล้างฟอร์ม";
            this.btnFacilityClear.UseVisualStyleBackColor = false;
            this.btnFacilityClear.Click += new System.EventHandler(this.BtnFacilityClear_Click);
            // 
            // btnFacilityDelete
            // 
            this.btnFacilityDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnFacilityDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacilityDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacilityDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilityDelete.ForeColor = System.Drawing.Color.White;
            this.btnFacilityDelete.Location = new System.Drawing.Point(330, 180);
            this.btnFacilityDelete.Name = "btnFacilityDelete";
            this.btnFacilityDelete.Size = new System.Drawing.Size(95, 32);
            this.btnFacilityDelete.TabIndex = 20;
            this.btnFacilityDelete.Text = "🗑️ ลบ";
            this.btnFacilityDelete.UseVisualStyleBackColor = false;
            this.btnFacilityDelete.Click += new System.EventHandler(this.BtnFacilityDelete_Click);
            // 
            // btnFacilityUpdate
            // 
            this.btnFacilityUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnFacilityUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacilityUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacilityUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilityUpdate.ForeColor = System.Drawing.Color.White;
            this.btnFacilityUpdate.Location = new System.Drawing.Point(225, 180);
            this.btnFacilityUpdate.Name = "btnFacilityUpdate";
            this.btnFacilityUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnFacilityUpdate.TabIndex = 19;
            this.btnFacilityUpdate.Text = "✏️ แก้ไข";
            this.btnFacilityUpdate.UseVisualStyleBackColor = false;
            this.btnFacilityUpdate.Click += new System.EventHandler(this.BtnFacilityUpdate_Click);
            // 
            // btnFacilityAdd
            // 
            this.btnFacilityAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnFacilityAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFacilityAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFacilityAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFacilityAdd.ForeColor = System.Drawing.Color.White;
            this.btnFacilityAdd.Location = new System.Drawing.Point(110, 180);
            this.btnFacilityAdd.Name = "btnFacilityAdd";
            this.btnFacilityAdd.Size = new System.Drawing.Size(105, 32);
            this.btnFacilityAdd.TabIndex = 18;
            this.btnFacilityAdd.Text = "➕ เพิ่มอุปกรณ์";
            this.btnFacilityAdd.UseVisualStyleBackColor = false;
            this.btnFacilityAdd.Click += new System.EventHandler(this.BtnFacilityAdd_Click);
            // 
            // picFacilityImage
            // 
            this.picFacilityImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFacilityImage.Location = new System.Drawing.Point(760, 20);
            this.picFacilityImage.Name = "picFacilityImage";
            this.picFacilityImage.Size = new System.Drawing.Size(150, 150);
            this.picFacilityImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFacilityImage.TabIndex = 17;
            this.picFacilityImage.TabStop = false;
            // 
            // btnBrowseFacilityImage
            // 
            this.btnBrowseFacilityImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBrowseFacilityImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseFacilityImage.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnBrowseFacilityImage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseFacilityImage.Location = new System.Drawing.Point(315, 93);
            this.btnBrowseFacilityImage.Name = "btnBrowseFacilityImage";
            this.btnBrowseFacilityImage.Size = new System.Drawing.Size(75, 24);
            this.btnBrowseFacilityImage.TabIndex = 14;
            this.btnBrowseFacilityImage.Text = "เลือกไฟล์...";
            this.btnBrowseFacilityImage.UseVisualStyleBackColor = false;
            this.btnBrowseFacilityImage.Click += new System.EventHandler(this.BtnBrowseFacilityImage_Click);
            // 
            // txtFacilityImage
            // 
            this.txtFacilityImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacilityImage.Location = new System.Drawing.Point(110, 93);
            this.txtFacilityImage.MaxLength = 255;
            this.txtFacilityImage.Name = "txtFacilityImage";
            this.txtFacilityImage.Size = new System.Drawing.Size(200, 24);
            this.txtFacilityImage.TabIndex = 13;
            // 
            // lblFacilityImage
            // 
            this.lblFacilityImage.AutoSize = true;
            this.lblFacilityImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityImage.Location = new System.Drawing.Point(15, 96);
            this.lblFacilityImage.Name = "lblFacilityImage";
            this.lblFacilityImage.Size = new System.Drawing.Size(44, 17);
            this.lblFacilityImage.TabIndex = 12;
            this.lblFacilityImage.Text = "รูปถ่าย:";
            // 
            // txtFacilityDetails
            // 
            this.txtFacilityDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacilityDetails.Location = new System.Drawing.Point(110, 127);
            this.txtFacilityDetails.Multiline = true;
            this.txtFacilityDetails.Name = "txtFacilityDetails";
            this.txtFacilityDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFacilityDetails.Size = new System.Drawing.Size(440, 42);
            this.txtFacilityDetails.TabIndex = 16;
            // 
            // lblFacilityDetails
            // 
            this.lblFacilityDetails.AutoSize = true;
            this.lblFacilityDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityDetails.Location = new System.Drawing.Point(15, 130);
            this.lblFacilityDetails.Name = "lblFacilityDetails";
            this.lblFacilityDetails.Size = new System.Drawing.Size(61, 17);
            this.lblFacilityDetails.TabIndex = 15;
            this.lblFacilityDetails.Text = "ข้อมูลอื่นๆ:";
            // 
            // dtpFacilityPurchaseDate
            // 
            this.dtpFacilityPurchaseDate.CustomFormat = "yyyy-MM-dd";
            this.dtpFacilityPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFacilityPurchaseDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFacilityPurchaseDate.Location = new System.Drawing.Point(620, 59);
            this.dtpFacilityPurchaseDate.Name = "dtpFacilityPurchaseDate";
            this.dtpFacilityPurchaseDate.Size = new System.Drawing.Size(120, 24);
            this.dtpFacilityPurchaseDate.TabIndex = 11;
            // 
            // lblFacilityPurchaseDate
            // 
            this.lblFacilityPurchaseDate.AutoSize = true;
            this.lblFacilityPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityPurchaseDate.Location = new System.Drawing.Point(570, 62);
            this.lblFacilityPurchaseDate.Name = "lblFacilityPurchaseDate";
            this.lblFacilityPurchaseDate.Size = new System.Drawing.Size(48, 17);
            this.lblFacilityPurchaseDate.TabIndex = 10;
            this.lblFacilityPurchaseDate.Text = "วันที่ซื้อ:";
            // 
            // cboFacilityRoom
            // 
            this.cboFacilityRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFacilityRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFacilityRoom.FormattingEnabled = true;
            this.cboFacilityRoom.Location = new System.Drawing.Point(380, 59);
            this.cboFacilityRoom.Name = "cboFacilityRoom";
            this.cboFacilityRoom.Size = new System.Drawing.Size(170, 25);
            this.cboFacilityRoom.TabIndex = 9;
            // 
            // lblFacilityRoom
            // 
            this.lblFacilityRoom.AutoSize = true;
            this.lblFacilityRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityRoom.Location = new System.Drawing.Point(310, 62);
            this.lblFacilityRoom.Name = "lblFacilityRoom";
            this.lblFacilityRoom.Size = new System.Drawing.Size(67, 17);
            this.lblFacilityRoom.TabIndex = 8;
            this.lblFacilityRoom.Text = "ห้องพักที่ตั้ง:";
            // 
            // cboFacilityType
            // 
            this.cboFacilityType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFacilityType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFacilityType.FormattingEnabled = true;
            this.cboFacilityType.Location = new System.Drawing.Point(110, 59);
            this.cboFacilityType.Name = "cboFacilityType";
            this.cboFacilityType.Size = new System.Drawing.Size(180, 25);
            this.cboFacilityType.TabIndex = 7;
            // 
            // lblFacilityType
            // 
            this.lblFacilityType.AutoSize = true;
            this.lblFacilityType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityType.Location = new System.Drawing.Point(15, 62);
            this.lblFacilityType.Name = "lblFacilityType";
            this.lblFacilityType.Size = new System.Drawing.Size(47, 17);
            this.lblFacilityType.TabIndex = 6;
            this.lblFacilityType.Text = "ประเภท:";
            // 
            // numFacilityPrice
            // 
            this.numFacilityPrice.DecimalPlaces = 2;
            this.numFacilityPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numFacilityPrice.Location = new System.Drawing.Point(620, 25);
            this.numFacilityPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numFacilityPrice.Name = "numFacilityPrice";
            this.numFacilityPrice.Size = new System.Drawing.Size(120, 24);
            this.numFacilityPrice.TabIndex = 5;
            // 
            // lblFacilityPrice
            // 
            this.lblFacilityPrice.AutoSize = true;
            this.lblFacilityPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityPrice.Location = new System.Drawing.Point(570, 28);
            this.lblFacilityPrice.Name = "lblFacilityPrice";
            this.lblFacilityPrice.Size = new System.Drawing.Size(36, 17);
            this.lblFacilityPrice.TabIndex = 4;
            this.lblFacilityPrice.Text = "ราคา:";
            // 
            // txtFacilityName
            // 
            this.txtFacilityName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacilityName.Location = new System.Drawing.Point(320, 25);
            this.txtFacilityName.MaxLength = 100;
            this.txtFacilityName.Name = "txtFacilityName";
            this.txtFacilityName.Size = new System.Drawing.Size(230, 24);
            this.txtFacilityName.TabIndex = 3;
            // 
            // lblFacilityName
            // 
            this.lblFacilityName.AutoSize = true;
            this.lblFacilityName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityName.Location = new System.Drawing.Point(260, 28);
            this.lblFacilityName.Name = "lblFacilityName";
            this.lblFacilityName.Size = new System.Drawing.Size(53, 17);
            this.lblFacilityName.TabIndex = 2;
            this.lblFacilityName.Text = "ชื่อ/ยี่ห้อ:";
            // 
            // txtFacilityId
            // 
            this.txtFacilityId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacilityId.Location = new System.Drawing.Point(110, 25);
            this.txtFacilityId.MaxLength = 10;
            this.txtFacilityId.Name = "txtFacilityId";
            this.txtFacilityId.Size = new System.Drawing.Size(130, 24);
            this.txtFacilityId.TabIndex = 1;
            // 
            // lblFacilityId
            // 
            this.lblFacilityId.AutoSize = true;
            this.lblFacilityId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacilityId.Location = new System.Drawing.Point(15, 28);
            this.lblFacilityId.Name = "lblFacilityId";
            this.lblFacilityId.Size = new System.Drawing.Size(71, 17);
            this.lblFacilityId.TabIndex = 0;
            this.lblFacilityId.Text = "รหัสอุปกรณ์:";
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Controls.Add(this.grpUserSearch);
            this.tabUsers.Controls.Add(this.grpUserForm);
            this.tabUsers.Location = new System.Drawing.Point(4, 34);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(12);
            this.tabUsers.Size = new System.Drawing.Size(1176, 653);
            this.tabUsers.TabIndex = 3;
            this.tabUsers.Text = "4. ข้อมูลผู้เช่า";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Location = new System.Drawing.Point(12, 311);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(1152, 330);
            this.dgvUsers.TabIndex = 2;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsers_CellClick);
            // 
            // grpUserSearch
            // 
            this.grpUserSearch.Controls.Add(this.btnShowAllUsers);
            this.grpUserSearch.Controls.Add(this.btnSearchUsers);
            this.grpUserSearch.Controls.Add(this.txtSearchUserName);
            this.grpUserSearch.Controls.Add(this.lblSearchUserName);
            this.grpUserSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpUserSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUserSearch.Location = new System.Drawing.Point(12, 247);
            this.grpUserSearch.Name = "grpUserSearch";
            this.grpUserSearch.Size = new System.Drawing.Size(1152, 64);
            this.grpUserSearch.TabIndex = 1;
            this.grpUserSearch.TabStop = false;
            this.grpUserSearch.Text = "🔍 ค้นหาผู้เช่า (ข้อ 9: ค้นหาจากชื่อผู้เช่า)";
            // 
            // btnShowAllUsers
            // 
            this.btnShowAllUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnShowAllUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAllUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAllUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllUsers.ForeColor = System.Drawing.Color.White;
            this.btnShowAllUsers.Location = new System.Drawing.Point(410, 22);
            this.btnShowAllUsers.Name = "btnShowAllUsers";
            this.btnShowAllUsers.Size = new System.Drawing.Size(110, 30);
            this.btnShowAllUsers.TabIndex = 3;
            this.btnShowAllUsers.Text = "แสดงทั้งหมด";
            this.btnShowAllUsers.UseVisualStyleBackColor = false;
            this.btnShowAllUsers.Click += new System.EventHandler(this.BtnShowAllUsers_Click);
            // 
            // btnSearchUsers
            // 
            this.btnSearchUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnSearchUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchUsers.ForeColor = System.Drawing.Color.White;
            this.btnSearchUsers.Location = new System.Drawing.Point(305, 22);
            this.btnSearchUsers.Name = "btnSearchUsers";
            this.btnSearchUsers.Size = new System.Drawing.Size(95, 30);
            this.btnSearchUsers.TabIndex = 2;
            this.btnSearchUsers.Text = "🔍 ค้นหา";
            this.btnSearchUsers.UseVisualStyleBackColor = false;
            this.btnSearchUsers.Click += new System.EventHandler(this.BtnSearchUsers_Click);
            // 
            // txtSearchUserName
            // 
            this.txtSearchUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchUserName.Location = new System.Drawing.Point(115, 25);
            this.txtSearchUserName.Name = "txtSearchUserName";
            this.txtSearchUserName.Size = new System.Drawing.Size(180, 24);
            this.txtSearchUserName.TabIndex = 1;
            // 
            // lblSearchUserName
            // 
            this.lblSearchUserName.AutoSize = true;
            this.lblSearchUserName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchUserName.Location = new System.Drawing.Point(15, 28);
            this.lblSearchUserName.Name = "lblSearchUserName";
            this.lblSearchUserName.Size = new System.Drawing.Size(89, 17);
            this.lblSearchUserName.TabIndex = 0;
            this.lblSearchUserName.Text = "ชื่อหรือนามสกุล:";
            // 
            // grpUserForm
            // 
            this.grpUserForm.Controls.Add(this.btnUserClear);
            this.grpUserForm.Controls.Add(this.btnUserDelete);
            this.grpUserForm.Controls.Add(this.btnUserUpdate);
            this.grpUserForm.Controls.Add(this.btnUserAdd);
            this.grpUserForm.Controls.Add(this.picProfileImage);
            this.grpUserForm.Controls.Add(this.btnBrowseProfileImage);
            this.grpUserForm.Controls.Add(this.txtProfileImage);
            this.grpUserForm.Controls.Add(this.lblProfileImage);
            this.grpUserForm.Controls.Add(this.txtAddress);
            this.grpUserForm.Controls.Add(this.lblAddress);
            this.grpUserForm.Controls.Add(this.dtpRegisterDate);
            this.grpUserForm.Controls.Add(this.lblRegisterDate);
            this.grpUserForm.Controls.Add(this.txtPhone);
            this.grpUserForm.Controls.Add(this.lblPhone);
            this.grpUserForm.Controls.Add(this.txtCitizenId);
            this.grpUserForm.Controls.Add(this.lblCitizenId);
            this.grpUserForm.Controls.Add(this.txtLastName);
            this.grpUserForm.Controls.Add(this.lblLastName);
            this.grpUserForm.Controls.Add(this.txtFirstName);
            this.grpUserForm.Controls.Add(this.lblFirstName);
            this.grpUserForm.Controls.Add(this.txtUserId);
            this.grpUserForm.Controls.Add(this.lblUserId);
            this.grpUserForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpUserForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUserForm.Location = new System.Drawing.Point(12, 12);
            this.grpUserForm.Name = "grpUserForm";
            this.grpUserForm.Size = new System.Drawing.Size(1152, 235);
            this.grpUserForm.TabIndex = 0;
            this.grpUserForm.TabStop = false;
            this.grpUserForm.Text = "จัดการข้อมูลผู้เช่า (ข้อ 4: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnUserClear
            // 
            this.btnUserClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnUserClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserClear.ForeColor = System.Drawing.Color.White;
            this.btnUserClear.Location = new System.Drawing.Point(430, 185);
            this.btnUserClear.Name = "btnUserClear";
            this.btnUserClear.Size = new System.Drawing.Size(95, 32);
            this.btnUserClear.TabIndex = 21;
            this.btnUserClear.Text = "🔄 ล้างฟอร์ม";
            this.btnUserClear.UseVisualStyleBackColor = false;
            this.btnUserClear.Click += new System.EventHandler(this.BtnUserClear_Click);
            // 
            // btnUserDelete
            // 
            this.btnUserDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnUserDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserDelete.ForeColor = System.Drawing.Color.White;
            this.btnUserDelete.Location = new System.Drawing.Point(325, 185);
            this.btnUserDelete.Name = "btnUserDelete";
            this.btnUserDelete.Size = new System.Drawing.Size(95, 32);
            this.btnUserDelete.TabIndex = 20;
            this.btnUserDelete.Text = "🗑️ ลบ";
            this.btnUserDelete.UseVisualStyleBackColor = false;
            this.btnUserDelete.Click += new System.EventHandler(this.BtnUserDelete_Click);
            // 
            // btnUserUpdate
            // 
            this.btnUserUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnUserUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUserUpdate.Location = new System.Drawing.Point(220, 185);
            this.btnUserUpdate.Name = "btnUserUpdate";
            this.btnUserUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnUserUpdate.TabIndex = 19;
            this.btnUserUpdate.Text = "✏️ แก้ไข";
            this.btnUserUpdate.UseVisualStyleBackColor = false;
            this.btnUserUpdate.Click += new System.EventHandler(this.BtnUserUpdate_Click);
            // 
            // btnUserAdd
            // 
            this.btnUserAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnUserAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUserAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserAdd.ForeColor = System.Drawing.Color.White;
            this.btnUserAdd.Location = new System.Drawing.Point(110, 185);
            this.btnUserAdd.Name = "btnUserAdd";
            this.btnUserAdd.Size = new System.Drawing.Size(100, 32);
            this.btnUserAdd.TabIndex = 18;
            this.btnUserAdd.Text = "➕ เพิ่มผู้เช่า";
            this.btnUserAdd.UseVisualStyleBackColor = false;
            this.btnUserAdd.Click += new System.EventHandler(this.BtnUserAdd_Click);
            // 
            // picProfileImage
            // 
            this.picProfileImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProfileImage.Location = new System.Drawing.Point(740, 20);
            this.picProfileImage.Name = "picProfileImage";
            this.picProfileImage.Size = new System.Drawing.Size(150, 150);
            this.picProfileImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfileImage.TabIndex = 17;
            this.picProfileImage.TabStop = false;
            // 
            // btnBrowseProfileImage
            // 
            this.btnBrowseProfileImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBrowseProfileImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseProfileImage.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnBrowseProfileImage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseProfileImage.Location = new System.Drawing.Point(355, 142);
            this.btnBrowseProfileImage.Name = "btnBrowseProfileImage";
            this.btnBrowseProfileImage.Size = new System.Drawing.Size(75, 24);
            this.btnBrowseProfileImage.TabIndex = 16;
            this.btnBrowseProfileImage.Text = "เลือกไฟล์...";
            this.btnBrowseProfileImage.UseVisualStyleBackColor = false;
            this.btnBrowseProfileImage.Click += new System.EventHandler(this.BtnBrowseProfileImage_Click);
            // 
            // txtProfileImage
            // 
            this.txtProfileImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProfileImage.Location = new System.Drawing.Point(110, 142);
            this.txtProfileImage.MaxLength = 255;
            this.txtProfileImage.Name = "txtProfileImage";
            this.txtProfileImage.Size = new System.Drawing.Size(240, 24);
            this.txtProfileImage.TabIndex = 15;
            // 
            // lblProfileImage
            // 
            this.lblProfileImage.AutoSize = true;
            this.lblProfileImage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileImage.Location = new System.Drawing.Point(15, 145);
            this.lblProfileImage.Name = "lblProfileImage";
            this.lblProfileImage.Size = new System.Drawing.Size(44, 17);
            this.lblProfileImage.TabIndex = 14;
            this.lblProfileImage.Text = "รูปถ่าย:";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(110, 93);
            this.txtAddress.MaxLength = 255;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(350, 42);
            this.txtAddress.TabIndex = 13;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(15, 96);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(59, 17);
            this.lblAddress.TabIndex = 12;
            this.lblAddress.Text = "ที่อยู่ ปชบ:";
            // 
            // dtpRegisterDate
            // 
            this.dtpRegisterDate.CustomFormat = "yyyy-MM-dd";
            this.dtpRegisterDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRegisterDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRegisterDate.Location = new System.Drawing.Point(575, 59);
            this.dtpRegisterDate.Name = "dtpRegisterDate";
            this.dtpRegisterDate.Size = new System.Drawing.Size(120, 24);
            this.dtpRegisterDate.TabIndex = 11;
            // 
            // lblRegisterDate
            // 
            this.lblRegisterDate.AutoSize = true;
            this.lblRegisterDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegisterDate.Location = new System.Drawing.Point(495, 62);
            this.lblRegisterDate.Name = "lblRegisterDate";
            this.lblRegisterDate.Size = new System.Drawing.Size(60, 17);
            this.lblRegisterDate.TabIndex = 10;
            this.lblRegisterDate.Text = "วันที่สมัคร:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.Location = new System.Drawing.Point(345, 59);
            this.txtPhone.MaxLength = 10;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(130, 24);
            this.txtPhone.TabIndex = 9;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(280, 62);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(54, 17);
            this.lblPhone.TabIndex = 8;
            this.lblPhone.Text = "โทรศัพท์:";
            // 
            // txtCitizenId
            // 
            this.txtCitizenId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCitizenId.Location = new System.Drawing.Point(110, 59);
            this.txtCitizenId.MaxLength = 13;
            this.txtCitizenId.Name = "txtCitizenId";
            this.txtCitizenId.Size = new System.Drawing.Size(150, 24);
            this.txtCitizenId.TabIndex = 7;
            // 
            // lblCitizenId
            // 
            this.lblCitizenId.AutoSize = true;
            this.lblCitizenId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCitizenId.Location = new System.Drawing.Point(15, 62);
            this.lblCitizenId.Name = "lblCitizenId";
            this.lblCitizenId.Size = new System.Drawing.Size(79, 17);
            this.lblCitizenId.TabIndex = 6;
            this.lblCitizenId.Text = "เลขบัตร ปชช.:";
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.Location = new System.Drawing.Point(510, 25);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(160, 24);
            this.txtLastName.TabIndex = 5;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(445, 28);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(53, 17);
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "นามสกุล:";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.Location = new System.Drawing.Point(280, 25);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(150, 24);
            this.txtFirstName.TabIndex = 3;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(245, 28);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(26, 17);
            this.lblFirstName.TabIndex = 2;
            this.lblFirstName.Text = "ชื่อ:";
            // 
            // txtUserId
            // 
            this.txtUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserId.Location = new System.Drawing.Point(110, 25);
            this.txtUserId.MaxLength = 10;
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(120, 24);
            this.txtUserId.TabIndex = 1;
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserId.Location = new System.Drawing.Point(15, 28);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(57, 17);
            this.lblUserId.TabIndex = 0;
            this.lblUserId.Text = "รหัสผู้เช่า:";
            // 
            // tabRentals
            // 
            this.tabRentals.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabRentals.Controls.Add(this.dgvRentals);
            this.tabRentals.Controls.Add(this.grpRentalForm);
            this.tabRentals.Location = new System.Drawing.Point(4, 34);
            this.tabRentals.Name = "tabRentals";
            this.tabRentals.Padding = new System.Windows.Forms.Padding(12);
            this.tabRentals.Size = new System.Drawing.Size(1176, 653);
            this.tabRentals.TabIndex = 4;
            this.tabRentals.Text = "5. ข้อมูลการเช่าห้องพัก";
            // 
            // dgvRentals
            // 
            this.dgvRentals.AllowUserToAddRows = false;
            this.dgvRentals.AllowUserToDeleteRows = false;
            this.dgvRentals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRentals.BackgroundColor = System.Drawing.Color.White;
            this.dgvRentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRentals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRentals.Location = new System.Drawing.Point(12, 172);
            this.dgvRentals.MultiSelect = false;
            this.dgvRentals.Name = "dgvRentals";
            this.dgvRentals.ReadOnly = true;
            this.dgvRentals.RowHeadersVisible = false;
            this.dgvRentals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRentals.Size = new System.Drawing.Size(1152, 469);
            this.dgvRentals.TabIndex = 1;
            this.dgvRentals.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvRentals_CellClick);
            // 
            // grpRentalForm
            // 
            this.grpRentalForm.Controls.Add(this.btnRentalClear);
            this.grpRentalForm.Controls.Add(this.btnRentalDelete);
            this.grpRentalForm.Controls.Add(this.btnRentalUpdate);
            this.grpRentalForm.Controls.Add(this.btnRentalAdd);
            this.grpRentalForm.Controls.Add(this.dtpRentalEndDate);
            this.grpRentalForm.Controls.Add(this.chkRentalHasEndDate);
            this.grpRentalForm.Controls.Add(this.dtpRentalStartDate);
            this.grpRentalForm.Controls.Add(this.lblRentalStartDate);
            this.grpRentalForm.Controls.Add(this.cboRentalUser);
            this.grpRentalForm.Controls.Add(this.lblRentalUser);
            this.grpRentalForm.Controls.Add(this.cboRentalRoom);
            this.grpRentalForm.Controls.Add(this.lblRentalRoom);
            this.grpRentalForm.Controls.Add(this.txtRentalId);
            this.grpRentalForm.Controls.Add(this.lblRentalId);
            this.grpRentalForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpRentalForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRentalForm.Location = new System.Drawing.Point(12, 12);
            this.grpRentalForm.Name = "grpRentalForm";
            this.grpRentalForm.Size = new System.Drawing.Size(1152, 160);
            this.grpRentalForm.TabIndex = 0;
            this.grpRentalForm.TabStop = false;
            this.grpRentalForm.Text = "จัดการข้อมูลการเช่าห้องพัก (ข้อ 5: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnRentalClear
            // 
            this.btnRentalClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnRentalClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentalClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentalClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentalClear.ForeColor = System.Drawing.Color.White;
            this.btnRentalClear.Location = new System.Drawing.Point(410, 110);
            this.btnRentalClear.Name = "btnRentalClear";
            this.btnRentalClear.Size = new System.Drawing.Size(95, 32);
            this.btnRentalClear.TabIndex = 13;
            this.btnRentalClear.Text = "🔄 ล้างฟอร์ม";
            this.btnRentalClear.UseVisualStyleBackColor = false;
            this.btnRentalClear.Click += new System.EventHandler(this.BtnRentalClear_Click);
            // 
            // btnRentalDelete
            // 
            this.btnRentalDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnRentalDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentalDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentalDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentalDelete.ForeColor = System.Drawing.Color.White;
            this.btnRentalDelete.Location = new System.Drawing.Point(305, 110);
            this.btnRentalDelete.Name = "btnRentalDelete";
            this.btnRentalDelete.Size = new System.Drawing.Size(95, 32);
            this.btnRentalDelete.TabIndex = 12;
            this.btnRentalDelete.Text = "🗑️ ลบ";
            this.btnRentalDelete.UseVisualStyleBackColor = false;
            this.btnRentalDelete.Click += new System.EventHandler(this.BtnRentalDelete_Click);
            // 
            // btnRentalUpdate
            // 
            this.btnRentalUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnRentalUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentalUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentalUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentalUpdate.ForeColor = System.Drawing.Color.White;
            this.btnRentalUpdate.Location = new System.Drawing.Point(200, 110);
            this.btnRentalUpdate.Name = "btnRentalUpdate";
            this.btnRentalUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnRentalUpdate.TabIndex = 11;
            this.btnRentalUpdate.Text = "✏️ แก้ไข";
            this.btnRentalUpdate.UseVisualStyleBackColor = false;
            this.btnRentalUpdate.Click += new System.EventHandler(this.BtnRentalUpdate_Click);
            // 
            // btnRentalAdd
            // 
            this.btnRentalAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnRentalAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentalAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentalAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentalAdd.ForeColor = System.Drawing.Color.White;
            this.btnRentalAdd.Location = new System.Drawing.Point(90, 110);
            this.btnRentalAdd.Name = "btnRentalAdd";
            this.btnRentalAdd.Size = new System.Drawing.Size(100, 32);
            this.btnRentalAdd.TabIndex = 10;
            this.btnRentalAdd.Text = "➕ บันทึกสัญญา";
            this.btnRentalAdd.UseVisualStyleBackColor = false;
            this.btnRentalAdd.Click += new System.EventHandler(this.BtnRentalAdd_Click);
            // 
            // dtpRentalEndDate
            // 
            this.dtpRentalEndDate.CustomFormat = "yyyy-MM-dd";
            this.dtpRentalEndDate.Enabled = false;
            this.dtpRentalEndDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRentalEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRentalEndDate.Location = new System.Drawing.Point(365, 65);
            this.dtpRentalEndDate.Name = "dtpRentalEndDate";
            this.dtpRentalEndDate.Size = new System.Drawing.Size(120, 24);
            this.dtpRentalEndDate.TabIndex = 9;
            // 
            // chkRentalHasEndDate
            // 
            this.chkRentalHasEndDate.AutoSize = true;
            this.chkRentalHasEndDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRentalHasEndDate.Location = new System.Drawing.Point(230, 67);
            this.chkRentalHasEndDate.Name = "chkRentalHasEndDate";
            this.chkRentalHasEndDate.Size = new System.Drawing.Size(129, 21);
            this.chkRentalHasEndDate.TabIndex = 8;
            this.chkRentalHasEndDate.Text = "มีวันที่เลิกเช่าห้องพัก:";
            this.chkRentalHasEndDate.UseVisualStyleBackColor = true;
            this.chkRentalHasEndDate.CheckedChanged += new System.EventHandler(this.ChkRentalHasEndDate_CheckedChanged);
            // 
            // dtpRentalStartDate
            // 
            this.dtpRentalStartDate.CustomFormat = "yyyy-MM-dd";
            this.dtpRentalStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpRentalStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRentalStartDate.Location = new System.Drawing.Point(90, 65);
            this.dtpRentalStartDate.Name = "dtpRentalStartDate";
            this.dtpRentalStartDate.Size = new System.Drawing.Size(120, 24);
            this.dtpRentalStartDate.TabIndex = 7;
            // 
            // lblRentalStartDate
            // 
            this.lblRentalStartDate.AutoSize = true;
            this.lblRentalStartDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalStartDate.Location = new System.Drawing.Point(15, 68);
            this.lblRentalStartDate.Name = "lblRentalStartDate";
            this.lblRentalStartDate.Size = new System.Drawing.Size(66, 17);
            this.lblRentalStartDate.TabIndex = 6;
            this.lblRentalStartDate.Text = "วันที่เริ่มเช่า:";
            // 
            // cboRentalUser
            // 
            this.cboRentalUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRentalUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRentalUser.FormattingEnabled = true;
            this.cboRentalUser.Location = new System.Drawing.Point(470, 27);
            this.cboRentalUser.Name = "cboRentalUser";
            this.cboRentalUser.Size = new System.Drawing.Size(240, 25);
            this.cboRentalUser.TabIndex = 5;
            // 
            // lblRentalUser
            // 
            this.lblRentalUser.AutoSize = true;
            this.lblRentalUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalUser.Location = new System.Drawing.Point(420, 30);
            this.lblRentalUser.Name = "lblRentalUser";
            this.lblRentalUser.Size = new System.Drawing.Size(36, 17);
            this.lblRentalUser.TabIndex = 4;
            this.lblRentalUser.Text = "ผู้เช่า:";
            // 
            // cboRentalRoom
            // 
            this.cboRentalRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRentalRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRentalRoom.FormattingEnabled = true;
            this.cboRentalRoom.Location = new System.Drawing.Point(280, 27);
            this.cboRentalRoom.Name = "cboRentalRoom";
            this.cboRentalRoom.Size = new System.Drawing.Size(120, 25);
            this.cboRentalRoom.TabIndex = 3;
            // 
            // lblRentalRoom
            // 
            this.lblRentalRoom.AutoSize = true;
            this.lblRentalRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalRoom.Location = new System.Drawing.Point(220, 30);
            this.lblRentalRoom.Name = "lblRentalRoom";
            this.lblRentalRoom.Size = new System.Drawing.Size(47, 17);
            this.lblRentalRoom.TabIndex = 2;
            this.lblRentalRoom.Text = "ห้องพัก:";
            // 
            // txtRentalId
            // 
            this.txtRentalId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRentalId.Location = new System.Drawing.Point(90, 27);
            this.txtRentalId.MaxLength = 10;
            this.txtRentalId.Name = "txtRentalId";
            this.txtRentalId.Size = new System.Drawing.Size(110, 24);
            this.txtRentalId.TabIndex = 1;
            // 
            // lblRentalId
            // 
            this.lblRentalId.AutoSize = true;
            this.lblRentalId.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalId.Location = new System.Drawing.Point(15, 30);
            this.lblRentalId.Name = "lblRentalId";
            this.lblRentalId.Size = new System.Drawing.Size(68, 17);
            this.lblRentalId.TabIndex = 0;
            this.lblRentalId.Text = "รหัสการเช่า:";
            // 
            // tabPayments
            // 
            this.tabPayments.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPayments.Controls.Add(this.dgvPayments);
            this.tabPayments.Controls.Add(this.grpPaymentForm);
            this.tabPayments.Location = new System.Drawing.Point(4, 34);
            this.tabPayments.Name = "tabPayments";
            this.tabPayments.Padding = new System.Windows.Forms.Padding(12);
            this.tabPayments.Size = new System.Drawing.Size(1176, 653);
            this.tabPayments.TabIndex = 5;
            this.tabPayments.Text = "6. ข้อมูลการชำระค่าเช่าห้อง";
            // 
            // dgvPayments
            // 
            this.dgvPayments.AllowUserToAddRows = false;
            this.dgvPayments.AllowUserToDeleteRows = false;
            this.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPayments.Location = new System.Drawing.Point(12, 172);
            this.dgvPayments.MultiSelect = false;
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.ReadOnly = true;
            this.dgvPayments.RowHeadersVisible = false;
            this.dgvPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPayments.Size = new System.Drawing.Size(1152, 469);
            this.dgvPayments.TabIndex = 1;
            this.dgvPayments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvPayments_CellClick);
            // 
            // grpPaymentForm
            // 
            this.grpPaymentForm.Controls.Add(this.btnPaymentClear);
            this.grpPaymentForm.Controls.Add(this.btnPaymentDelete);
            this.grpPaymentForm.Controls.Add(this.btnPaymentUpdate);
            this.grpPaymentForm.Controls.Add(this.btnPaymentAdd);
            this.grpPaymentForm.Controls.Add(this.numAmountPaid);
            this.grpPaymentForm.Controls.Add(this.lblAmountPaid);
            this.grpPaymentForm.Controls.Add(this.dtpPaymentYear);
            this.grpPaymentForm.Controls.Add(this.lblPaymentYear);
            this.grpPaymentForm.Controls.Add(this.cboInstallmentMonth);
            this.grpPaymentForm.Controls.Add(this.lblInstallmentMonth);
            this.grpPaymentForm.Controls.Add(this.numInstallmentNo);
            this.grpPaymentForm.Controls.Add(this.lblInstallmentNo);
            this.grpPaymentForm.Controls.Add(this.cboPaymentRental);
            this.grpPaymentForm.Controls.Add(this.lblPaymentRental);
            this.grpPaymentForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpPaymentForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPaymentForm.Location = new System.Drawing.Point(12, 12);
            this.grpPaymentForm.Name = "grpPaymentForm";
            this.grpPaymentForm.Size = new System.Drawing.Size(1152, 160);
            this.grpPaymentForm.TabIndex = 0;
            this.grpPaymentForm.TabStop = false;
            this.grpPaymentForm.Text = "จัดการข้อมูลการชำระค่าเช่าห้อง (ข้อ 6: เพิ่ม / ลบ / แก้ไข)";
            // 
            // btnPaymentClear
            // 
            this.btnPaymentClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnPaymentClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaymentClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentClear.ForeColor = System.Drawing.Color.White;
            this.btnPaymentClear.Location = new System.Drawing.Point(445, 110);
            this.btnPaymentClear.Name = "btnPaymentClear";
            this.btnPaymentClear.Size = new System.Drawing.Size(95, 32);
            this.btnPaymentClear.TabIndex = 13;
            this.btnPaymentClear.Text = "🔄 ล้างฟอร์ม";
            this.btnPaymentClear.UseVisualStyleBackColor = false;
            this.btnPaymentClear.Click += new System.EventHandler(this.BtnPaymentClear_Click);
            // 
            // btnPaymentDelete
            // 
            this.btnPaymentDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnPaymentDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaymentDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentDelete.ForeColor = System.Drawing.Color.White;
            this.btnPaymentDelete.Location = new System.Drawing.Point(340, 110);
            this.btnPaymentDelete.Name = "btnPaymentDelete";
            this.btnPaymentDelete.Size = new System.Drawing.Size(95, 32);
            this.btnPaymentDelete.TabIndex = 12;
            this.btnPaymentDelete.Text = "🗑️ ลบ";
            this.btnPaymentDelete.UseVisualStyleBackColor = false;
            this.btnPaymentDelete.Click += new System.EventHandler(this.BtnPaymentDelete_Click);
            // 
            // btnPaymentUpdate
            // 
            this.btnPaymentUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnPaymentUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaymentUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentUpdate.ForeColor = System.Drawing.Color.White;
            this.btnPaymentUpdate.Location = new System.Drawing.Point(235, 110);
            this.btnPaymentUpdate.Name = "btnPaymentUpdate";
            this.btnPaymentUpdate.Size = new System.Drawing.Size(95, 32);
            this.btnPaymentUpdate.TabIndex = 11;
            this.btnPaymentUpdate.Text = "✏️ แก้ไข";
            this.btnPaymentUpdate.UseVisualStyleBackColor = false;
            this.btnPaymentUpdate.Click += new System.EventHandler(this.BtnPaymentUpdate_Click);
            // 
            // btnPaymentAdd
            // 
            this.btnPaymentAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnPaymentAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaymentAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentAdd.ForeColor = System.Drawing.Color.White;
            this.btnPaymentAdd.Location = new System.Drawing.Point(115, 110);
            this.btnPaymentAdd.Name = "btnPaymentAdd";
            this.btnPaymentAdd.Size = new System.Drawing.Size(110, 32);
            this.btnPaymentAdd.TabIndex = 10;
            this.btnPaymentAdd.Text = "➕ บันทึกชำระ";
            this.btnPaymentAdd.UseVisualStyleBackColor = false;
            this.btnPaymentAdd.Click += new System.EventHandler(this.BtnPaymentAdd_Click);
            // 
            // numAmountPaid
            // 
            this.numAmountPaid.DecimalPlaces = 2;
            this.numAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numAmountPaid.Location = new System.Drawing.Point(360, 65);
            this.numAmountPaid.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAmountPaid.Name = "numAmountPaid";
            this.numAmountPaid.Size = new System.Drawing.Size(130, 24);
            this.numAmountPaid.TabIndex = 9;
            // 
            // lblAmountPaid
            // 
            this.lblAmountPaid.AutoSize = true;
            this.lblAmountPaid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountPaid.Location = new System.Drawing.Point(260, 68);
            this.lblAmountPaid.Name = "lblAmountPaid";
            this.lblAmountPaid.Size = new System.Drawing.Size(94, 17);
            this.lblAmountPaid.TabIndex = 8;
            this.lblAmountPaid.Text = "จำนวนเงินที่ชำระ:";
            // 
            // dtpPaymentYear
            // 
            this.dtpPaymentYear.CustomFormat = "yyyy-MM-dd";
            this.dtpPaymentYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPaymentYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpPaymentYear.Location = new System.Drawing.Point(115, 65);
            this.dtpPaymentYear.Name = "dtpPaymentYear";
            this.dtpPaymentYear.Size = new System.Drawing.Size(120, 24);
            this.dtpPaymentYear.TabIndex = 7;
            // 
            // lblPaymentYear
            // 
            this.lblPaymentYear.AutoSize = true;
            this.lblPaymentYear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentYear.Location = new System.Drawing.Point(15, 68);
            this.lblPaymentYear.Name = "lblPaymentYear";
            this.lblPaymentYear.Size = new System.Drawing.Size(77, 17);
            this.lblPaymentYear.TabIndex = 6;
            this.lblPaymentYear.Text = "วันที่/ปีที่ชำระ:";
            // 
            // cboInstallmentMonth
            // 
            this.cboInstallmentMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInstallmentMonth.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboInstallmentMonth.FormattingEnabled = true;
            this.cboInstallmentMonth.Items.AddRange(new object[] {
            "1 - มกราคม",
            "2 - กุมภาพันธ์",
            "3 - มีนาคม",
            "4 - เมษายน",
            "5 - พฤษภาคม",
            "6 - มิถุนายน",
            "7 - กรกฎาคม",
            "8 - สิงหาคม",
            "9 - กันยายน",
            "10 - ตุลาคม",
            "11 - พฤศจิกายน",
            "12 - ธันวาคม"});
            this.cboInstallmentMonth.Location = new System.Drawing.Point(625, 27);
            this.cboInstallmentMonth.Name = "cboInstallmentMonth";
            this.cboInstallmentMonth.Size = new System.Drawing.Size(130, 25);
            this.cboInstallmentMonth.TabIndex = 5;
            // 
            // lblInstallmentMonth
            // 
            this.lblInstallmentMonth.AutoSize = true;
            this.lblInstallmentMonth.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstallmentMonth.Location = new System.Drawing.Point(560, 30);
            this.lblInstallmentMonth.Name = "lblInstallmentMonth";
            this.lblInstallmentMonth.Size = new System.Drawing.Size(54, 17);
            this.lblInstallmentMonth.TabIndex = 4;
            this.lblInstallmentMonth.Text = "งวดเดือน:";
            // 
            // numInstallmentNo
            // 
            this.numInstallmentNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numInstallmentNo.Location = new System.Drawing.Point(470, 27);
            this.numInstallmentNo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numInstallmentNo.Name = "numInstallmentNo";
            this.numInstallmentNo.Size = new System.Drawing.Size(70, 24);
            this.numInstallmentNo.TabIndex = 3;
            this.numInstallmentNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblInstallmentNo
            // 
            this.lblInstallmentNo.AutoSize = true;
            this.lblInstallmentNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstallmentNo.Location = new System.Drawing.Point(420, 30);
            this.lblInstallmentNo.Name = "lblInstallmentNo";
            this.lblInstallmentNo.Size = new System.Drawing.Size(37, 17);
            this.lblInstallmentNo.TabIndex = 2;
            this.lblInstallmentNo.Text = "งวดที่:";
            // 
            // cboPaymentRental
            // 
            this.cboPaymentRental.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentRental.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPaymentRental.FormattingEnabled = true;
            this.cboPaymentRental.Location = new System.Drawing.Point(115, 27);
            this.cboPaymentRental.Name = "cboPaymentRental";
            this.cboPaymentRental.Size = new System.Drawing.Size(280, 25);
            this.cboPaymentRental.TabIndex = 1;
            // 
            // lblPaymentRental
            // 
            this.lblPaymentRental.AutoSize = true;
            this.lblPaymentRental.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentRental.Location = new System.Drawing.Point(15, 30);
            this.lblPaymentRental.Name = "lblPaymentRental";
            this.lblPaymentRental.Size = new System.Drawing.Size(95, 17);
            this.lblPaymentRental.TabIndex = 0;
            this.lblPaymentRental.Text = "สัญญาเช่า (ห้อง):";
            // 
            // tabSearchHistory
            // 
            this.tabSearchHistory.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabSearchHistory.Controls.Add(this.splitHistory);
            this.tabSearchHistory.Controls.Add(this.grpSearchHistory);
            this.tabSearchHistory.Location = new System.Drawing.Point(4, 34);
            this.tabSearchHistory.Name = "tabSearchHistory";
            this.tabSearchHistory.Padding = new System.Windows.Forms.Padding(12);
            this.tabSearchHistory.Size = new System.Drawing.Size(1176, 653);
            this.tabSearchHistory.TabIndex = 6;
            this.tabSearchHistory.Text = "7. ค้นหาการเช่าและชำระเงิน";
            // 
            // splitHistory
            // 
            this.splitHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitHistory.Location = new System.Drawing.Point(12, 76);
            this.splitHistory.Name = "splitHistory";
            this.splitHistory.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitHistory.Panel1
            // 
            this.splitHistory.Panel1.Controls.Add(this.grpHistoryRentals);
            // 
            // splitHistory.Panel2
            // 
            this.splitHistory.Panel2.Controls.Add(this.grpHistoryPayments);
            this.splitHistory.Size = new System.Drawing.Size(1152, 565);
            this.splitHistory.SplitterDistance = 270;
            this.splitHistory.TabIndex = 1;
            // 
            // grpHistoryRentals
            // 
            this.grpHistoryRentals.Controls.Add(this.dgvHistoryRentals);
            this.grpHistoryRentals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHistoryRentals.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpHistoryRentals.Location = new System.Drawing.Point(0, 0);
            this.grpHistoryRentals.Name = "grpHistoryRentals";
            this.grpHistoryRentals.Size = new System.Drawing.Size(1152, 270);
            this.grpHistoryRentals.TabIndex = 0;
            this.grpHistoryRentals.TabStop = false;
            this.grpHistoryRentals.Text = "รายการสัญญาการเช่าห้องพัก (คลิกเลือกสัญญาเพื่อดูประวัติการชำระเงินด้านล่าง)";
            // 
            // dgvHistoryRentals
            // 
            this.dgvHistoryRentals.AllowUserToAddRows = false;
            this.dgvHistoryRentals.AllowUserToDeleteRows = false;
            this.dgvHistoryRentals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistoryRentals.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistoryRentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistoryRentals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistoryRentals.Location = new System.Drawing.Point(3, 20);
            this.dgvHistoryRentals.MultiSelect = false;
            this.dgvHistoryRentals.Name = "dgvHistoryRentals";
            this.dgvHistoryRentals.ReadOnly = true;
            this.dgvHistoryRentals.RowHeadersVisible = false;
            this.dgvHistoryRentals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistoryRentals.Size = new System.Drawing.Size(1146, 247);
            this.dgvHistoryRentals.TabIndex = 0;
            this.dgvHistoryRentals.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistoryRentals_CellContentClick);
            this.dgvHistoryRentals.SelectionChanged += new System.EventHandler(this.DgvHistoryRentals_SelectionChanged);
            // 
            // grpHistoryPayments
            // 
            this.grpHistoryPayments.Controls.Add(this.dgvHistoryPayments);
            this.grpHistoryPayments.Controls.Add(this.lblHistoryTotalPaid);
            this.grpHistoryPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHistoryPayments.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpHistoryPayments.Location = new System.Drawing.Point(0, 0);
            this.grpHistoryPayments.Name = "grpHistoryPayments";
            this.grpHistoryPayments.Size = new System.Drawing.Size(1152, 291);
            this.grpHistoryPayments.TabIndex = 0;
            this.grpHistoryPayments.TabStop = false;
            this.grpHistoryPayments.Text = "ประวัติการชำระเงินของสัญญาที่เลือก";
            // 
            // dgvHistoryPayments
            // 
            this.dgvHistoryPayments.AllowUserToAddRows = false;
            this.dgvHistoryPayments.AllowUserToDeleteRows = false;
            this.dgvHistoryPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistoryPayments.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistoryPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistoryPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistoryPayments.Location = new System.Drawing.Point(3, 20);
            this.dgvHistoryPayments.MultiSelect = false;
            this.dgvHistoryPayments.Name = "dgvHistoryPayments";
            this.dgvHistoryPayments.ReadOnly = true;
            this.dgvHistoryPayments.RowHeadersVisible = false;
            this.dgvHistoryPayments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistoryPayments.Size = new System.Drawing.Size(1146, 239);
            this.dgvHistoryPayments.TabIndex = 0;
            // 
            // lblHistoryTotalPaid
            // 
            this.lblHistoryTotalPaid.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblHistoryTotalPaid.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryTotalPaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblHistoryTotalPaid.Location = new System.Drawing.Point(3, 259);
            this.lblHistoryTotalPaid.Name = "lblHistoryTotalPaid";
            this.lblHistoryTotalPaid.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblHistoryTotalPaid.Size = new System.Drawing.Size(1146, 29);
            this.lblHistoryTotalPaid.TabIndex = 1;
            this.lblHistoryTotalPaid.Text = "ยอดรวมเงินที่ชำระทั้งหมดในสัญญานี้: 0.00 บาท";
            this.lblHistoryTotalPaid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpSearchHistory
            // 
            this.grpSearchHistory.Controls.Add(this.btnResetHistory);
            this.grpSearchHistory.Controls.Add(this.btnSearchHistory);
            this.grpSearchHistory.Controls.Add(this.txtSearchHistoryTenant);
            this.grpSearchHistory.Controls.Add(this.lblSearchHistoryTenant);
            this.grpSearchHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSearchHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSearchHistory.Location = new System.Drawing.Point(12, 12);
            this.grpSearchHistory.Name = "grpSearchHistory";
            this.grpSearchHistory.Size = new System.Drawing.Size(1152, 64);
            this.grpSearchHistory.TabIndex = 0;
            this.grpSearchHistory.TabStop = false;
            this.grpSearchHistory.Text = "🔍 ค้นหาการเช่าและการชำระค่าเช่า (ข้อ 10: ค้นหาจากชื่อผู้เช่า)";
            // 
            // btnResetHistory
            // 
            this.btnResetHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnResetHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetHistory.ForeColor = System.Drawing.Color.White;
            this.btnResetHistory.Location = new System.Drawing.Point(450, 22);
            this.btnResetHistory.Name = "btnResetHistory";
            this.btnResetHistory.Size = new System.Drawing.Size(110, 30);
            this.btnResetHistory.TabIndex = 3;
            this.btnResetHistory.Text = "แสดงทั้งหมด";
            this.btnResetHistory.UseVisualStyleBackColor = false;
            this.btnResetHistory.Click += new System.EventHandler(this.BtnResetHistory_Click);
            // 
            // btnSearchHistory
            // 
            this.btnSearchHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(71)))), ((int)(((byte)(79)))));
            this.btnSearchHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearchHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchHistory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchHistory.ForeColor = System.Drawing.Color.White;
            this.btnSearchHistory.Location = new System.Drawing.Point(345, 22);
            this.btnSearchHistory.Name = "btnSearchHistory";
            this.btnSearchHistory.Size = new System.Drawing.Size(95, 30);
            this.btnSearchHistory.TabIndex = 2;
            this.btnSearchHistory.Text = "🔍 ค้นหา";
            this.btnSearchHistory.UseVisualStyleBackColor = false;
            this.btnSearchHistory.Click += new System.EventHandler(this.BtnSearchHistory_Click);
            // 
            // txtSearchHistoryTenant
            // 
            this.txtSearchHistoryTenant.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchHistoryTenant.Location = new System.Drawing.Point(115, 25);
            this.txtSearchHistoryTenant.Name = "txtSearchHistoryTenant";
            this.txtSearchHistoryTenant.Size = new System.Drawing.Size(220, 24);
            this.txtSearchHistoryTenant.TabIndex = 1;
            // 
            // lblSearchHistoryTenant
            // 
            this.lblSearchHistoryTenant.AutoSize = true;
            this.lblSearchHistoryTenant.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchHistoryTenant.Location = new System.Drawing.Point(15, 28);
            this.lblSearchHistoryTenant.Name = "lblSearchHistoryTenant";
            this.lblSearchHistoryTenant.Size = new System.Drawing.Size(89, 17);
            this.lblSearchHistoryTenant.TabIndex = 0;
            this.lblSearchHistoryTenant.Text = "ชื่อหรือนามสกุล:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1184, 761);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.pnlTopBanner);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RP Apartment Management System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlTopBanner.ResumeLayout(false);
            this.pnlTopBanner.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.grpRoomSearch.ResumeLayout(false);
            this.grpRoomSearch.PerformLayout();
            this.grpRoomForm.ResumeLayout(false);
            this.grpRoomForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRoomFloor)).EndInit();
            this.tabFacilityTypes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacilityTypes)).EndInit();
            this.grpTypeForm.ResumeLayout(false);
            this.grpTypeForm.PerformLayout();
            this.tabFacilities.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacilities)).EndInit();
            this.grpFacilitySearch.ResumeLayout(false);
            this.grpFacilitySearch.PerformLayout();
            this.grpFacilityForm.ResumeLayout(false);
            this.grpFacilityForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFacilityImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFacilityPrice)).EndInit();
            this.tabUsers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.grpUserSearch.ResumeLayout(false);
            this.grpUserSearch.PerformLayout();
            this.grpUserForm.ResumeLayout(false);
            this.grpUserForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfileImage)).EndInit();
            this.tabRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).EndInit();
            this.grpRentalForm.ResumeLayout(false);
            this.grpRentalForm.PerformLayout();
            this.tabPayments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            this.grpPaymentForm.ResumeLayout(false);
            this.grpPaymentForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountPaid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInstallmentNo)).EndInit();
            this.tabSearchHistory.ResumeLayout(false);
            this.splitHistory.Panel1.ResumeLayout(false);
            this.splitHistory.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitHistory)).EndInit();
            this.splitHistory.ResumeLayout(false);
            this.grpHistoryRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryRentals)).EndInit();
            this.grpHistoryPayments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryPayments)).EndInit();
            this.grpSearchHistory.ResumeLayout(false);
            this.grpSearchHistory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBanner;
        private System.Windows.Forms.Label lblBannerTitle;
        private System.Windows.Forms.Label lblBannerSubtitle;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.TabControl tabControlMain;

        // Tab 1: Rooms
        private System.Windows.Forms.TabPage tabRooms;
        private System.Windows.Forms.GroupBox grpRoomForm;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.TextBox txtRoomNo;
        private System.Windows.Forms.Label lblRoomFloor;
        private System.Windows.Forms.NumericUpDown numRoomFloor;
        private System.Windows.Forms.Label lblRoomIsVacant;
        private System.Windows.Forms.ComboBox cboRoomIsVacant;
        private System.Windows.Forms.Button btnRoomAdd;
        private System.Windows.Forms.Button btnRoomUpdate;
        private System.Windows.Forms.Button btnRoomDelete;
        private System.Windows.Forms.Button btnRoomClear;
        private System.Windows.Forms.GroupBox grpRoomSearch;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cboFilterRoomStatus;
        private System.Windows.Forms.Button btnSearchRooms;
        private System.Windows.Forms.Button btnShowAllRooms;
        private System.Windows.Forms.DataGridView dgvRooms;

        // Tab 2: Facility Types
        private System.Windows.Forms.TabPage tabFacilityTypes;
        private System.Windows.Forms.GroupBox grpTypeForm;
        private System.Windows.Forms.Label lblTypeId;
        private System.Windows.Forms.TextBox txtTypeId;
        private System.Windows.Forms.Label lblTypeName;
        private System.Windows.Forms.TextBox txtTypeName;
        private System.Windows.Forms.Label lblTypeDetails;
        private System.Windows.Forms.TextBox txtTypeDetails;
        private System.Windows.Forms.Button btnTypeAdd;
        private System.Windows.Forms.Button btnTypeUpdate;
        private System.Windows.Forms.Button btnTypeDelete;
        private System.Windows.Forms.Button btnTypeClear;
        private System.Windows.Forms.DataGridView dgvFacilityTypes;

        // Tab 3: Facilities
        private System.Windows.Forms.TabPage tabFacilities;
        private System.Windows.Forms.GroupBox grpFacilityForm;
        private System.Windows.Forms.Label lblFacilityId;
        private System.Windows.Forms.TextBox txtFacilityId;
        private System.Windows.Forms.Label lblFacilityName;
        private System.Windows.Forms.TextBox txtFacilityName;
        private System.Windows.Forms.Label lblFacilityPrice;
        private System.Windows.Forms.NumericUpDown numFacilityPrice;
        private System.Windows.Forms.Label lblFacilityType;
        private System.Windows.Forms.ComboBox cboFacilityType;
        private System.Windows.Forms.Label lblFacilityRoom;
        private System.Windows.Forms.ComboBox cboFacilityRoom;
        private System.Windows.Forms.Label lblFacilityPurchaseDate;
        private System.Windows.Forms.DateTimePicker dtpFacilityPurchaseDate;
        private System.Windows.Forms.Label lblFacilityImage;
        private System.Windows.Forms.TextBox txtFacilityImage;
        private System.Windows.Forms.Button btnBrowseFacilityImage;
        private System.Windows.Forms.PictureBox picFacilityImage;
        private System.Windows.Forms.Label lblFacilityDetails;
        private System.Windows.Forms.TextBox txtFacilityDetails;
        private System.Windows.Forms.Button btnFacilityAdd;
        private System.Windows.Forms.Button btnFacilityUpdate;
        private System.Windows.Forms.Button btnFacilityDelete;
        private System.Windows.Forms.Button btnFacilityClear;
        private System.Windows.Forms.GroupBox grpFacilitySearch;
        private System.Windows.Forms.Label lblSearchFacilityRoom;
        private System.Windows.Forms.ComboBox cboSearchFacilityRoom;
        private System.Windows.Forms.Button btnSearchFacilities;
        private System.Windows.Forms.Button btnShowAllFacilities;
        private System.Windows.Forms.DataGridView dgvFacilities;

        // Tab 4: Users
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.GroupBox grpUserForm;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblCitizenId;
        private System.Windows.Forms.TextBox txtCitizenId;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblRegisterDate;
        private System.Windows.Forms.DateTimePicker dtpRegisterDate;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblProfileImage;
        private System.Windows.Forms.TextBox txtProfileImage;
        private System.Windows.Forms.Button btnBrowseProfileImage;
        private System.Windows.Forms.PictureBox picProfileImage;
        private System.Windows.Forms.Button btnUserAdd;
        private System.Windows.Forms.Button btnUserUpdate;
        private System.Windows.Forms.Button btnUserDelete;
        private System.Windows.Forms.Button btnUserClear;
        private System.Windows.Forms.GroupBox grpUserSearch;
        private System.Windows.Forms.Label lblSearchUserName;
        private System.Windows.Forms.TextBox txtSearchUserName;
        private System.Windows.Forms.Button btnSearchUsers;
        private System.Windows.Forms.Button btnShowAllUsers;
        private System.Windows.Forms.DataGridView dgvUsers;

        // Tab 5: Rentals
        private System.Windows.Forms.TabPage tabRentals;
        private System.Windows.Forms.GroupBox grpRentalForm;
        private System.Windows.Forms.Label lblRentalId;
        private System.Windows.Forms.TextBox txtRentalId;
        private System.Windows.Forms.Label lblRentalRoom;
        private System.Windows.Forms.ComboBox cboRentalRoom;
        private System.Windows.Forms.Label lblRentalUser;
        private System.Windows.Forms.ComboBox cboRentalUser;
        private System.Windows.Forms.Label lblRentalStartDate;
        private System.Windows.Forms.DateTimePicker dtpRentalStartDate;
        private System.Windows.Forms.CheckBox chkRentalHasEndDate;
        private System.Windows.Forms.DateTimePicker dtpRentalEndDate;
        private System.Windows.Forms.Button btnRentalAdd;
        private System.Windows.Forms.Button btnRentalUpdate;
        private System.Windows.Forms.Button btnRentalDelete;
        private System.Windows.Forms.Button btnRentalClear;
        private System.Windows.Forms.DataGridView dgvRentals;

        // Tab 6: Rental Payments
        private System.Windows.Forms.TabPage tabPayments;
        private System.Windows.Forms.GroupBox grpPaymentForm;
        private System.Windows.Forms.Label lblPaymentRental;
        private System.Windows.Forms.ComboBox cboPaymentRental;
        private System.Windows.Forms.Label lblInstallmentNo;
        private System.Windows.Forms.NumericUpDown numInstallmentNo;
        private System.Windows.Forms.Label lblInstallmentMonth;
        private System.Windows.Forms.ComboBox cboInstallmentMonth;
        private System.Windows.Forms.Label lblPaymentYear;
        private System.Windows.Forms.DateTimePicker dtpPaymentYear;
        private System.Windows.Forms.Label lblAmountPaid;
        private System.Windows.Forms.NumericUpDown numAmountPaid;
        private System.Windows.Forms.Button btnPaymentAdd;
        private System.Windows.Forms.Button btnPaymentUpdate;
        private System.Windows.Forms.Button btnPaymentDelete;
        private System.Windows.Forms.Button btnPaymentClear;
        private System.Windows.Forms.DataGridView dgvPayments;

        // Tab 7: Search History
        private System.Windows.Forms.TabPage tabSearchHistory;
        private System.Windows.Forms.GroupBox grpSearchHistory;
        private System.Windows.Forms.Label lblSearchHistoryTenant;
        private System.Windows.Forms.TextBox txtSearchHistoryTenant;
        private System.Windows.Forms.Button btnSearchHistory;
        private System.Windows.Forms.Button btnResetHistory;
        private System.Windows.Forms.SplitContainer splitHistory;
        private System.Windows.Forms.GroupBox grpHistoryRentals;
        private System.Windows.Forms.DataGridView dgvHistoryRentals;
        private System.Windows.Forms.GroupBox grpHistoryPayments;
        private System.Windows.Forms.DataGridView dgvHistoryPayments;
        private System.Windows.Forms.Label lblHistoryTotalPaid;
    }
}
