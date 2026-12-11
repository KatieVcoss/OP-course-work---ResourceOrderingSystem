using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    partial class OrdersManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        // Основные элементы
        private TabControl tabControlMain;
        private TabPage tabPageOrders;
        private TabPage tabPageReservations;
        private Panel panelHeader;
        private Label lblManagerInfo;
        private Button btnBack;
        private Button btnRefresh;

        // Вкладка заказов
        private Panel panelFilter;
        private GroupBox groupBoxFilters;
        private Label lblStatusFilter;
        private ComboBox cmbStatusFilter;
        private Label lblDepartmentFilter;
        private ComboBox cmbDepartmentFilter;
        private Label lblDateFrom;
        private DateTimePicker dtpDateFrom;
        private Label lblDateTo;
        private DateTimePicker dtpDateTo;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private Label lblSearch;
        private DataGridView ordersDataGridView;

        // Панель управления заказами
        private Panel panelOrderActions;
        private Button btnApproveOrder;
        private Button btnCancelOrder;
        private Button btnCompleteOrder;
        private GroupBox groupBoxStats;
        private Label lblTotalOrders;
        private Label lblPendingOrders;
        private Label lblApprovedOrders;
        private Label lblCompletedOrders;
        private Label lblTotalAmount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;

        // Вкладка бронирований
        private DataGridView reservationsDataGridView;
        private Panel panelReservationActions;
        private Button btnManageReservation;
        private Label lblReservationStatusFilter;
        private ComboBox cmbReservationStatusFilter;
        private Label lblActiveReservations;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageOrders = new System.Windows.Forms.TabPage();
            this.panelOrderActions = new System.Windows.Forms.Panel();
            this.groupBoxStats = new System.Windows.Forms.GroupBox();
            this.lblActiveReservations = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblCompletedOrders = new System.Windows.Forms.Label();
            this.lblApprovedOrders = new System.Windows.Forms.Label();
            this.lblPendingOrders = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.btnCompleteOrder = new System.Windows.Forms.Button();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnApproveOrder = new System.Windows.Forms.Button();
            this.ordersDataGridView = new System.Windows.Forms.DataGridView();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblDateTo = new System.Windows.Forms.Label();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.lblDateFrom = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDepartmentFilter = new System.Windows.Forms.Label();
            this.cmbDepartmentFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.tabPageReservations = new System.Windows.Forms.TabPage();
            this.lblReservationStatusFilter = new System.Windows.Forms.Label();
            this.cmbReservationStatusFilter = new System.Windows.Forms.ComboBox();
            this.panelReservationActions = new System.Windows.Forms.Panel();
            this.btnManageReservation = new System.Windows.Forms.Button();
            this.reservationsDataGridView = new System.Windows.Forms.DataGridView();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblManagerInfo = new System.Windows.Forms.Label();
            this.tabControlMain.SuspendLayout();
            this.tabPageOrders.SuspendLayout();
            this.panelOrderActions.SuspendLayout();
            this.groupBoxStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.groupBoxFilters.SuspendLayout();
            this.tabPageReservations.SuspendLayout();
            this.panelReservationActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.reservationsDataGridView)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabPageOrders);
            this.tabControlMain.Controls.Add(this.tabPageReservations);
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControlMain.ItemSize = new System.Drawing.Size(120, 30);
            this.tabControlMain.Location = new System.Drawing.Point(12, 60);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1176, 630);
            this.tabControlMain.TabIndex = 0;
            this.tabControlMain.SelectedIndexChanged += new System.EventHandler(this.tabControlMain_SelectedIndexChanged);
            // 
            // tabPageOrders
            // 
            this.tabPageOrders.BackColor = System.Drawing.Color.White;
            this.tabPageOrders.Controls.Add(this.panelOrderActions);
            this.tabPageOrders.Controls.Add(this.ordersDataGridView);
            this.tabPageOrders.Controls.Add(this.panelFilter);
            this.tabPageOrders.Location = new System.Drawing.Point(4, 34);
            this.tabPageOrders.Name = "tabPageOrders";
            this.tabPageOrders.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOrders.Size = new System.Drawing.Size(1168, 592);
            this.tabPageOrders.TabIndex = 0;
            this.tabPageOrders.Text = "Управление заказами";
            // 
            // panelOrderActions
            // 
            this.panelOrderActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelOrderActions.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelOrderActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelOrderActions.Controls.Add(this.groupBoxStats);
            this.panelOrderActions.Controls.Add(this.btnCompleteOrder);
            this.panelOrderActions.Controls.Add(this.btnCancelOrder);
            this.panelOrderActions.Controls.Add(this.btnApproveOrder);
            this.panelOrderActions.Location = new System.Drawing.Point(6, 490);
            this.panelOrderActions.Name = "panelOrderActions";
            this.panelOrderActions.Size = new System.Drawing.Size(1156, 96);
            this.panelOrderActions.TabIndex = 2;
            // 
            // groupBoxStats
            // 
            this.groupBoxStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxStats.Controls.Add(this.lblActiveReservations);
            this.groupBoxStats.Controls.Add(this.label5);
            this.groupBoxStats.Controls.Add(this.label4);
            this.groupBoxStats.Controls.Add(this.label3);
            this.groupBoxStats.Controls.Add(this.label2);
            this.groupBoxStats.Controls.Add(this.label1);
            this.groupBoxStats.Controls.Add(this.lblTotalAmount);
            this.groupBoxStats.Controls.Add(this.lblCompletedOrders);
            this.groupBoxStats.Controls.Add(this.lblApprovedOrders);
            this.groupBoxStats.Controls.Add(this.lblPendingOrders);
            this.groupBoxStats.Controls.Add(this.lblTotalOrders);
            this.groupBoxStats.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.groupBoxStats.Location = new System.Drawing.Point(15, 10);
            this.groupBoxStats.Name = "groupBoxStats";
            this.groupBoxStats.Size = new System.Drawing.Size(587, 70);
            this.groupBoxStats.TabIndex = 3;
            this.groupBoxStats.TabStop = false;
            this.groupBoxStats.Text = "Статистика";
            // 
            // lblActiveReservations
            // 
            this.lblActiveReservations.AutoSize = true;
            this.lblActiveReservations.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblActiveReservations.Location = new System.Drawing.Point(381, 45);
            this.lblActiveReservations.Name = "lblActiveReservations";
            this.lblActiveReservations.Size = new System.Drawing.Size(94, 19);
            this.lblActiveReservations.TabIndex = 10;
            this.lblActiveReservations.Text = "Активных: 0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.label5.Location = new System.Drawing.Point(372, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Сумма:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.label4.Location = new System.Drawing.Point(134, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Завершены:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.label3.Location = new System.Drawing.Point(131, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Утверждены:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.label2.Location = new System.Drawing.Point(16, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "Ожидают:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7F);
            this.label1.Location = new System.Drawing.Point(16, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Всего:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.Location = new System.Drawing.Point(426, 25);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(49, 19);
            this.lblTotalAmount.TabIndex = 4;
            this.lblTotalAmount.Text = "0.00 ₽";
            // 
            // lblCompletedOrders
            // 
            this.lblCompletedOrders.AutoSize = true;
            this.lblCompletedOrders.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCompletedOrders.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblCompletedOrders.Location = new System.Drawing.Point(215, 45);
            this.lblCompletedOrders.Name = "lblCompletedOrders";
            this.lblCompletedOrders.Size = new System.Drawing.Size(17, 19);
            this.lblCompletedOrders.TabIndex = 3;
            this.lblCompletedOrders.Text = "0";
            // 
            // lblApprovedOrders
            // 
            this.lblApprovedOrders.AutoSize = true;
            this.lblApprovedOrders.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblApprovedOrders.ForeColor = System.Drawing.Color.Green;
            this.lblApprovedOrders.Location = new System.Drawing.Point(215, 25);
            this.lblApprovedOrders.Name = "lblApprovedOrders";
            this.lblApprovedOrders.Size = new System.Drawing.Size(17, 19);
            this.lblApprovedOrders.TabIndex = 2;
            this.lblApprovedOrders.Text = "0";
            // 
            // lblPendingOrders
            // 
            this.lblPendingOrders.AutoSize = true;
            this.lblPendingOrders.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPendingOrders.ForeColor = System.Drawing.Color.Orange;
            this.lblPendingOrders.Location = new System.Drawing.Point(108, 45);
            this.lblPendingOrders.Name = "lblPendingOrders";
            this.lblPendingOrders.Size = new System.Drawing.Size(17, 19);
            this.lblPendingOrders.TabIndex = 1;
            this.lblPendingOrders.Text = "0";
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.AutoSize = true;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.Location = new System.Drawing.Point(108, 25);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(17, 19);
            this.lblTotalOrders.TabIndex = 0;
            this.lblTotalOrders.Text = "0";
            // 
            // btnCompleteOrder
            // 
            this.btnCompleteOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompleteOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCompleteOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCompleteOrder.ForeColor = System.Drawing.Color.White;
            this.btnCompleteOrder.Location = new System.Drawing.Point(900, 15);
            this.btnCompleteOrder.Name = "btnCompleteOrder";
            this.btnCompleteOrder.Size = new System.Drawing.Size(120, 70);
            this.btnCompleteOrder.TabIndex = 2;
            this.btnCompleteOrder.Text = "Завершить заказ";
            this.btnCompleteOrder.UseVisualStyleBackColor = false;
            this.btnCompleteOrder.Click += new System.EventHandler(this.btnCompleteOrder_Click);
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(770, 15);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(120, 70);
            this.btnCancelOrder.TabIndex = 1;
            this.btnCancelOrder.Text = "Отменить заказ";
            this.btnCancelOrder.UseVisualStyleBackColor = false;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnApproveOrder
            // 
            this.btnApproveOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApproveOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnApproveOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApproveOrder.ForeColor = System.Drawing.Color.White;
            this.btnApproveOrder.Location = new System.Drawing.Point(640, 15);
            this.btnApproveOrder.Name = "btnApproveOrder";
            this.btnApproveOrder.Size = new System.Drawing.Size(120, 70);
            this.btnApproveOrder.TabIndex = 0;
            this.btnApproveOrder.Text = "Утвердить заказ";
            this.btnApproveOrder.UseVisualStyleBackColor = false;
            this.btnApproveOrder.Click += new System.EventHandler(this.btnApproveOrder_Click);
            // 
            // ordersDataGridView
            // 
            this.ordersDataGridView.AllowUserToAddRows = false;
            this.ordersDataGridView.AllowUserToDeleteRows = false;
            this.ordersDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ordersDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.ordersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ordersDataGridView.Location = new System.Drawing.Point(6, 92);
            this.ordersDataGridView.Name = "ordersDataGridView";
            this.ordersDataGridView.ReadOnly = true;
            this.ordersDataGridView.RowHeadersWidth = 25;
            this.ordersDataGridView.RowTemplate.Height = 25;
            this.ordersDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ordersDataGridView.Size = new System.Drawing.Size(1156, 392);
            this.ordersDataGridView.TabIndex = 0;
            this.ordersDataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ordersDataGridView_CellDoubleClick);
            // 
            // panelFilter
            // 
            this.panelFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelFilter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFilter.Controls.Add(this.groupBoxFilters);
            this.panelFilter.Location = new System.Drawing.Point(6, 6);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1156, 80);
            this.panelFilter.TabIndex = 1;
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilters.Controls.Add(this.btnResetFilter);
            this.groupBoxFilters.Controls.Add(this.btnApplyFilter);
            this.groupBoxFilters.Controls.Add(this.lblSearch);
            this.groupBoxFilters.Controls.Add(this.txtSearch);
            this.groupBoxFilters.Controls.Add(this.lblDateTo);
            this.groupBoxFilters.Controls.Add(this.dtpDateTo);
            this.groupBoxFilters.Controls.Add(this.lblDateFrom);
            this.groupBoxFilters.Controls.Add(this.dtpDateFrom);
            this.groupBoxFilters.Controls.Add(this.lblDepartmentFilter);
            this.groupBoxFilters.Controls.Add(this.cmbDepartmentFilter);
            this.groupBoxFilters.Controls.Add(this.lblStatusFilter);
            this.groupBoxFilters.Controls.Add(this.cmbStatusFilter);
            this.groupBoxFilters.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.groupBoxFilters.Location = new System.Drawing.Point(10, 10);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(1134, 65);
            this.groupBoxFilters.TabIndex = 8;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Фильтры";
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnResetFilter.Location = new System.Drawing.Point(850, 10);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(90, 25);
            this.btnResetFilter.TabIndex = 7;
            this.btnResetFilter.Text = "Сбросить";
            this.btnResetFilter.UseVisualStyleBackColor = true;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(950, 10);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(90, 25);
            this.btnApplyFilter.TabIndex = 6;
            this.btnApplyFilter.Text = "Применить";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSearch.Location = new System.Drawing.Point(650, 15);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(51, 19);
            this.lblSearch.TabIndex = 5;
            this.lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.txtSearch.Location = new System.Drawing.Point(700, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(140, 25);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblDateTo
            // 
            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDateTo.Location = new System.Drawing.Point(350, 40);
            this.lblDateTo.Name = "lblDateTo";
            this.lblDateTo.Size = new System.Drawing.Size(30, 19);
            this.lblDateTo.TabIndex = 3;
            this.lblDateTo.Text = "До:";
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(380, 38);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(110, 25);
            this.dtpDateTo.TabIndex = 2;
            // 
            // lblDateFrom
            // 
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDateFrom.Location = new System.Drawing.Point(350, 15);
            this.lblDateFrom.Name = "lblDateFrom";
            this.lblDateFrom.Size = new System.Drawing.Size(29, 19);
            this.lblDateFrom.TabIndex = 3;
            this.lblDateFrom.Text = "От:";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(380, 12);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(110, 25);
            this.dtpDateFrom.TabIndex = 2;
            // 
            // lblDepartmentFilter
            // 
            this.lblDepartmentFilter.AutoSize = true;
            this.lblDepartmentFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblDepartmentFilter.Location = new System.Drawing.Point(200, 40);
            this.lblDepartmentFilter.Name = "lblDepartmentFilter";
            this.lblDepartmentFilter.Size = new System.Drawing.Size(51, 19);
            this.lblDepartmentFilter.TabIndex = 1;
            this.lblDepartmentFilter.Text = "Отдел:";
            // 
            // cmbDepartmentFilter
            // 
            this.cmbDepartmentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartmentFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cmbDepartmentFilter.FormattingEnabled = true;
            this.cmbDepartmentFilter.Location = new System.Drawing.Point(250, 38);
            this.cmbDepartmentFilter.Name = "cmbDepartmentFilter";
            this.cmbDepartmentFilter.Size = new System.Drawing.Size(90, 25);
            this.cmbDepartmentFilter.TabIndex = 0;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblStatusFilter.Location = new System.Drawing.Point(200, 15);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(53, 19);
            this.lblStatusFilter.TabIndex = 1;
            this.lblStatusFilter.Text = "Статус:";
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(250, 12);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(90, 25);
            this.cmbStatusFilter.TabIndex = 0;
            // 
            // tabPageReservations
            // 
            this.tabPageReservations.BackColor = System.Drawing.Color.White;
            this.tabPageReservations.Controls.Add(this.lblReservationStatusFilter);
            this.tabPageReservations.Controls.Add(this.cmbReservationStatusFilter);
            this.tabPageReservations.Controls.Add(this.panelReservationActions);
            this.tabPageReservations.Controls.Add(this.reservationsDataGridView);
            this.tabPageReservations.Location = new System.Drawing.Point(4, 34);
            this.tabPageReservations.Name = "tabPageReservations";
            this.tabPageReservations.Size = new System.Drawing.Size(1168, 592);
            this.tabPageReservations.TabIndex = 1;
            this.tabPageReservations.Text = "Управление бронированиями";
            // 
            // lblReservationStatusFilter
            // 
            this.lblReservationStatusFilter.AutoSize = true;
            this.lblReservationStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReservationStatusFilter.Location = new System.Drawing.Point(20, 20);
            this.lblReservationStatusFilter.Name = "lblReservationStatusFilter";
            this.lblReservationStatusFilter.Size = new System.Drawing.Size(164, 20);
            this.lblReservationStatusFilter.TabIndex = 3;
            this.lblReservationStatusFilter.Text = "Статус бронирования:";
            // 
            // cmbReservationStatusFilter
            // 
            this.cmbReservationStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReservationStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbReservationStatusFilter.FormattingEnabled = true;
            this.cmbReservationStatusFilter.Location = new System.Drawing.Point(190, 17);
            this.cmbReservationStatusFilter.Name = "cmbReservationStatusFilter";
            this.cmbReservationStatusFilter.Size = new System.Drawing.Size(150, 28);
            this.cmbReservationStatusFilter.TabIndex = 2;
            this.cmbReservationStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cmbReservationStatusFilter_SelectedIndexChanged);
            // 
            // panelReservationActions
            // 
            this.panelReservationActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelReservationActions.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelReservationActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelReservationActions.Controls.Add(this.btnManageReservation);
            this.panelReservationActions.Location = new System.Drawing.Point(6, 500);
            this.panelReservationActions.Name = "panelReservationActions";
            this.panelReservationActions.Size = new System.Drawing.Size(1156, 86);
            this.panelReservationActions.TabIndex = 1;
            // 
            // btnManageReservation
            // 
            this.btnManageReservation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnManageReservation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnManageReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageReservation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnManageReservation.ForeColor = System.Drawing.Color.White;
            this.btnManageReservation.Location = new System.Drawing.Point(900, 15);
            this.btnManageReservation.Name = "btnManageReservation";
            this.btnManageReservation.Size = new System.Drawing.Size(240, 50);
            this.btnManageReservation.TabIndex = 0;
            this.btnManageReservation.Text = "Управление бронированием";
            this.btnManageReservation.UseVisualStyleBackColor = false;
            this.btnManageReservation.Click += new System.EventHandler(this.btnManageReservation_Click);
            // 
            // reservationsDataGridView
            // 
            this.reservationsDataGridView.AllowUserToAddRows = false;
            this.reservationsDataGridView.AllowUserToDeleteRows = false;
            this.reservationsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reservationsDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.reservationsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.reservationsDataGridView.Location = new System.Drawing.Point(6, 50);
            this.reservationsDataGridView.Name = "reservationsDataGridView";
            this.reservationsDataGridView.ReadOnly = true;
            this.reservationsDataGridView.RowHeadersWidth = 25;
            this.reservationsDataGridView.RowTemplate.Height = 25;
            this.reservationsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.reservationsDataGridView.Size = new System.Drawing.Size(1156, 444);
            this.reservationsDataGridView.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Controls.Add(this.btnBack);
            this.panelHeader.Controls.Add(this.lblManagerInfo);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 50);
            this.panelHeader.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.Black;
            this.btnRefresh.Location = new System.Drawing.Point(920, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить данные";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.Black;
            this.btnBack.Location = new System.Drawing.Point(1060, 10);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 30);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblManagerInfo
            // 
            this.lblManagerInfo.AutoSize = true;
            this.lblManagerInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblManagerInfo.ForeColor = System.Drawing.Color.White;
            this.lblManagerInfo.Location = new System.Drawing.Point(15, 15);
            this.lblManagerInfo.Name = "lblManagerInfo";
            this.lblManagerInfo.Size = new System.Drawing.Size(214, 25);
            this.lblManagerInfo.TabIndex = 0;
            this.lblManagerInfo.Text = "Управление заказами";
            // 
            // OrdersManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.tabControlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(1216, 739);
            this.Name = "OrdersManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление заказами - Система заказа ресурсов";
            this.Load += new System.EventHandler(this.OrdersManagementForm_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabPageOrders.ResumeLayout(false);
            this.panelOrderActions.ResumeLayout(false);
            this.groupBoxStats.ResumeLayout(false);
            this.groupBoxStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.tabPageReservations.ResumeLayout(false);
            this.tabPageReservations.PerformLayout();
            this.panelReservationActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.reservationsDataGridView)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}