using System.Windows.Forms;
using System.Drawing;

namespace DeliverySystem
{
    partial class MainForm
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
            this.SuspendLayout();

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Driver Delivery Management System";
            this.Load += new System.EventHandler(this.MainForm_Load);

            // Initialize all elements and panels
            this.InitializePanels();

            this.ResumeLayout(false);
        }

        #endregion

        // Main containers
        private Panel panelSidebar;
        private Panel panelMainContent;

        // Sidebar components
        private Label lblSidebarTitle;
        private Button btnMenuTripEntry;
        private Button btnMenuHistory;
        private Button btnMenuDrivers;
        private Button btnMenuCustomers;
        private Button btnMenuSettings;
        private Label lblLanguage;
        private ComboBox cbLanguage;

        // Content panels
        private Panel panelTripEntry;
        private Panel panelHistory;
        private Panel panelDrivers;
        private Panel panelCustomers;
        private Panel panelSettings;

        // 1. Trip Entry Panel Controls
        private Label lblTripEntryTitle;
        private Label lblSelectDriver;
        private ComboBox cbDriver;
        private Label lblSelectDate;
        private DateTimePicker dtpDate;
        private Label lblAddPointHeader;
        private Label lblCustomerSel;
        private ComboBox cbCustomer;
        private Label lblStopTimeSel;
        private NumericUpDown numStopTime;
        private Button btnAddPoint;
        private DataGridView dgvPoints;
        private Button btnMoveUp;
        private Button btnMoveDown;
        private Button btnDeletePoint;
        private Label lblRoutesHeader;
        private DataGridView dgvRoutes;
        
        private GroupBox gbStats;
        private Label lblStatDistanceTitle;
        private Label lblStatDistanceValue;
        private Label lblStatDrivingTitle;
        private Label lblStatDrivingValue;
        private Label lblStatStopTitle;
        private Label lblStatStopValue;
        private Label lblStatWorkTitle;
        private Label lblStatWorkValue;
        private Label lblStatSpeedTitle;
        private Label lblStatSpeedValue;
        
        private Button btnCalculateRoute;
        private Button btnSaveTrip;
        private Label lblCalculating;

        // 2. History Panel Controls
        private Label lblHistoryTitle;
        private Label lblHistorySelectDate;
        private DateTimePicker dtpHistoryQuery;
        private CheckBox chkAllDates;
        private Button btnQuery;
        private Button btnExport;
        private DataGridView dgvHistory;
        private Button btnEditHistory;
        private Button btnDeleteHistory;

        // 3. Driver Panel Controls
        private Label lblDriversTitle;
        private Label lblDriverNameLabel;
        private TextBox txtDriverName;
        private Button btnAddDriver;
        private Button btnUpdateDriver;
        private DataGridView dgvDrivers;
        private Button btnDeleteDriver;

        // 4. Customer Panel Controls
        private Label lblCustomersTitle;
        private Label lblCustomerNameLabel;
        private TextBox txtCustomerName;
        private Label lblCustomerAddressLabel;
        private TextBox txtCustomerAddress;
        private Button btnAddCustomer;
        private Button btnUpdateCustomer;
        private DataGridView dgvCustomers;
        private Button btnDeleteCustomer;

        // 5. Settings Panel Controls
        private Label lblSettingsTitle;
        private Label lblCompanyAddressLabel;
        private TextBox txtCompanyAddress;
        private Label lblGoogleApiKeyLabel;
        private TextBox txtGoogleMapsApiKey;
        private Label lblSettingsWarning;
        private Button btnSaveSettings;

        private void InitializePanels()
        {
            // --- 1. Sidebar Panel ---
            this.panelSidebar = new Panel();
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Width = 200;
            this.panelSidebar.BackColor = Color.FromArgb(15, 23, 42); // #0F172A (Deep Slate Blue)
            this.Controls.Add(this.panelSidebar);

            this.lblSidebarTitle = new Label();
            this.lblSidebarTitle.Text = "Delivery Manager";
            this.lblSidebarTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblSidebarTitle.ForeColor = Color.White;
            this.lblSidebarTitle.Dock = DockStyle.Top;
            this.lblSidebarTitle.Height = 65;
            this.lblSidebarTitle.TextAlign = ContentAlignment.MiddleCenter;
            this.panelSidebar.Controls.Add(this.lblSidebarTitle);

            // Menu Buttons (Bottom to top adding makes Top docking order correct)
            this.btnMenuSettings = CreateSidebarButton("System Settings", this.btnMenuSettings_Click);
            this.btnMenuCustomers = CreateSidebarButton("Customers", this.btnMenuCustomers_Click);
            this.btnMenuDrivers = CreateSidebarButton("Drivers", this.btnMenuDrivers_Click);
            this.btnMenuHistory = CreateSidebarButton("Trip History", this.btnMenuHistory_Click);
            this.btnMenuTripEntry = CreateSidebarButton("Trip Entry", this.btnMenuTripEntry_Click);

            this.panelSidebar.Controls.Add(this.btnMenuTripEntry);
            this.panelSidebar.Controls.Add(this.btnMenuHistory);
            this.panelSidebar.Controls.Add(this.btnMenuDrivers);
            this.panelSidebar.Controls.Add(this.btnMenuCustomers);
            this.panelSidebar.Controls.Add(this.btnMenuSettings);

            // Language Switcher Controls on Sidebar Bottom
            this.lblLanguage = new Label();
            this.lblLanguage.Text = "Language / 语言:";
            this.lblLanguage.ForeColor = Color.FromArgb(148, 163, 184); // Slate 400
            this.lblLanguage.Location = new Point(20, 630);
            this.lblLanguage.Width = 160;
            this.lblLanguage.Height = 20;
            this.lblLanguage.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.panelSidebar.Controls.Add(this.lblLanguage);

            this.cbLanguage = new ComboBox();
            this.cbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cbLanguage.Items.AddRange(new object[] { "简体中文", "English" });
            this.cbLanguage.Location = new Point(20, 652);
            this.cbLanguage.Width = 160;
            this.cbLanguage.SelectedIndexChanged += new System.EventHandler(this.cbLanguage_SelectedIndexChanged);
            this.panelSidebar.Controls.Add(this.cbLanguage);

            // --- 2. Main Content Panel ---
            this.panelMainContent = new Panel();
            this.panelMainContent.Dock = DockStyle.Fill;
            this.panelMainContent.BackColor = Color.FromArgb(248, 250, 252); // #F8FAFC
            this.Controls.Add(this.panelMainContent);

            // Initialize 5 sub-panels
            this.BuildTripEntryPanel();
            this.BuildHistoryPanel();
            this.BuildDriversPanel();
            this.BuildCustomersPanel();
            this.BuildSettingsPanel();

            // Add to container
            this.panelMainContent.Controls.Add(this.panelTripEntry);
            this.panelMainContent.Controls.Add(this.panelHistory);
            this.panelMainContent.Controls.Add(this.panelDrivers);
            this.panelMainContent.Controls.Add(this.panelCustomers);
            this.panelMainContent.Controls.Add(this.panelSettings);
        }

        private Button CreateSidebarButton(string text, System.EventHandler onClick)
        {
            var btn = new Button();
            btn.Text = "   " + text;
            btn.Dock = DockStyle.Top;
            btn.Height = 50;
            btn.ForeColor = Color.FromArgb(148, 163, 184); // Slate 400
            btn.BackColor = Color.Transparent;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59); // Slate 800
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 65, 85); // Slate 700
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Click += onClick;
            return btn;
        }

        private void BuildTripEntryPanel()
        {
            this.panelTripEntry = new Panel { Dock = DockStyle.Fill, Visible = true };

            // Title
            this.lblTripEntryTitle = new Label { Text = "Trip Entry & Routing", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            this.panelTripEntry.Controls.Add(this.lblTripEntryTitle);

            // Driver/Date selectors
            this.lblSelectDriver = new Label { Text = "Select Driver:", Location = new Point(20, 52), AutoSize = true };
            this.cbDriver = new ComboBox { Location = new Point(20, 75), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cbDriver.SelectedIndexChanged += cbDriver_SelectedIndexChanged;

            this.lblSelectDate = new Label { Text = "Delivery Date:", Location = new Point(200, 52), AutoSize = true };
            this.dtpDate = new DateTimePicker { Location = new Point(200, 75), Width = 160, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };
            this.dtpDate.ValueChanged += dtpDate_ValueChanged;

            this.panelTripEntry.Controls.AddRange(new Control[] { this.lblSelectDriver, this.cbDriver, this.lblSelectDate, this.dtpDate });

            // Add Delivery Stop Area
            this.lblAddPointHeader = new Label { Text = "Add Delivery Stop:", Location = new Point(20, 115), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            this.lblCustomerSel = new Label { Text = "Select Customer:", Location = new Point(20, 137), AutoSize = true };
            this.cbCustomer = new ComboBox { Location = new Point(20, 158), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            
            this.lblStopTimeSel = new Label { Text = "Stop Duration (mins):", Location = new Point(215, 137), AutoSize = true };
            this.numStopTime = new NumericUpDown { Location = new Point(215, 158), Width = 70, Minimum = 0, Maximum = 1440, Value = 30 };
            
            this.btnAddPoint = new Button { Text = "+ Add Stop", Location = new Point(295, 156), Width = 85, Height = 27 };
            StyleButton(this.btnAddPoint, Color.FromArgb(37, 99, 235), Color.White);
            this.btnAddPoint.Click += btnAddPoint_Click;

            this.panelTripEntry.Controls.AddRange(new Control[] { this.lblAddPointHeader, this.lblCustomerSel, this.cbCustomer, this.lblStopTimeSel, this.numStopTime, this.btnAddPoint });

            // Grid: Delivery Points
            this.dgvPoints = new DataGridView { Location = new Point(20, 200), Width = 360, Height = 345 };
            StyleGrid(this.dgvPoints);
            
            // Build delivery points grid columns
            this.dgvPoints.Columns.Add("Seq", "Seq");
            this.dgvPoints.Columns.Add("Customer", "Customer");
            this.dgvPoints.Columns.Add("Address", "Delivery Address");
            this.dgvPoints.Columns.Add("StopTime", "Stop (m)");
            this.dgvPoints.Columns[0].Width = 45;
            this.dgvPoints.Columns[1].Width = 90;
            this.dgvPoints.Columns[2].Width = 160;
            this.dgvPoints.Columns[3].Width = 60;
            
            this.panelTripEntry.Controls.Add(this.dgvPoints);

            // Reorder and delete buttons
            this.btnMoveUp = new Button { Text = "↑ Move Up", Location = new Point(20, 555), Width = 70, Height = 30 };
            StyleButton(this.btnMoveUp, Color.FromArgb(100, 116, 139), Color.White);
            this.btnMoveUp.Click += btnMoveUp_Click;

            this.btnMoveDown = new Button { Text = "↓ Move Down", Location = new Point(95, 555), Width = 70, Height = 30 };
            StyleButton(this.btnMoveDown, Color.FromArgb(100, 116, 139), Color.White);
            this.btnMoveDown.Click += btnMoveDown_Click;

            this.btnDeletePoint = new Button { Text = "Delete Stop", Location = new Point(295, 555), Width = 85, Height = 30 };
            StyleButton(this.btnDeletePoint, Color.FromArgb(239, 68, 68), Color.White);
            this.btnDeletePoint.Click += btnDeletePoint_Click;

            this.panelTripEntry.Controls.AddRange(new Control[] { this.btnMoveUp, this.btnMoveDown, this.btnDeletePoint });

            // --- Right Side ---
            this.lblRoutesHeader = new Label { Text = "Calculated Route Segments (Ordered Leg-by-Leg)", Location = new Point(410, 15), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            this.panelTripEntry.Controls.Add(this.lblRoutesHeader);

            // Grid: Route segments
            this.dgvRoutes = new DataGridView { Location = new Point(410, 45), Width = 390, Height = 175 };
            StyleGrid(this.dgvRoutes);
            this.dgvRoutes.Columns.Add("Origin", "Origin");
            this.dgvRoutes.Columns.Add("Destination", "Destination");
            this.dgvRoutes.Columns.Add("Distance", "Distance (km)");
            this.dgvRoutes.Columns.Add("Duration", "Driving Time");
            this.dgvRoutes.Columns[0].Width = 110;
            this.dgvRoutes.Columns[1].Width = 110;
            this.dgvRoutes.Columns[2].Width = 85;
            this.dgvRoutes.Columns[3].Width = 80;
            
            this.panelTripEntry.Controls.Add(this.dgvRoutes);

            // Group Box: Stats Summary
            this.gbStats = new GroupBox { Text = " Daily Trip Summary ", Location = new Point(410, 235), Width = 390, Height = 295, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105) };
            this.panelTripEntry.Controls.Add(this.gbStats);

            int yOffset = 30;
            int yGap = 48;

            CreateStatRow(this.gbStats, "Total Distance:", out this.lblStatDistanceTitle, out this.lblStatDistanceValue, yOffset + 0 * yGap, Color.FromArgb(37, 99, 235));
            CreateStatRow(this.gbStats, "Total Driving Time:", out this.lblStatDrivingTitle, out this.lblStatDrivingValue, yOffset + 1 * yGap, Color.FromArgb(15, 23, 42));
            CreateStatRow(this.gbStats, "Total Stop Time:", out this.lblStatStopTitle, out this.lblStatStopValue, yOffset + 2 * yGap, Color.FromArgb(15, 23, 42));
            CreateStatRow(this.gbStats, "Total Work Time:", out this.lblStatWorkTitle, out this.lblStatWorkValue, yOffset + 3 * yGap, Color.FromArgb(124, 58, 237)); // Purple
            CreateStatRow(this.gbStats, "Average Speed:", out this.lblStatSpeedTitle, out this.lblStatSpeedValue, yOffset + 4 * yGap, Color.FromArgb(16, 185, 129)); // Emerald Green

            // Bottom Buttons
            this.btnCalculateRoute = new Button { Text = " Re-calculate ", Location = new Point(410, 545), Width = 120, Height = 40 };
            StyleButton(this.btnCalculateRoute, Color.FromArgb(71, 85, 105), Color.White);
            this.btnCalculateRoute.Click += btnCalculateRoute_Click;

            this.btnSaveTrip = new Button { Text = " Save Trip ", Location = new Point(540, 545), Width = 260, Height = 40 };
            StyleButton(this.btnSaveTrip, Color.FromArgb(16, 185, 129), Color.White);
            this.btnSaveTrip.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSaveTrip.Click += btnSaveTrip_Click;

            this.lblCalculating = new Label { Text = "Calculating route segments, please wait...", Location = new Point(410, 595), Width = 390, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.FromArgb(245, 158, 11), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Visible = false };

            this.panelTripEntry.Controls.AddRange(new Control[] { this.btnCalculateRoute, this.btnSaveTrip, this.lblCalculating });
        }

        private void CreateStatRow(GroupBox container, string title, out Label titleLabel, out Label valLabel, int y, Color valueColor)
        {
            titleLabel = new Label { Text = title, Location = new Point(15, y + 3), Width = 110, Font = new Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular), ForeColor = Color.FromArgb(100, 116, 139) };
            
            valLabel = new Label { Text = "--", Location = new Point(130, y), Width = 240, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = valueColor };

            container.Controls.Add(titleLabel);
            container.Controls.Add(valLabel);
        }

        private void BuildHistoryPanel()
        {
            this.panelHistory = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Title
            this.lblHistoryTitle = new Label { Text = "Historical Trip Records", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            this.panelHistory.Controls.Add(this.lblHistoryTitle);

            // Filters
            this.lblHistorySelectDate = new Label { Text = "Select Date:", Location = new Point(20, 55), AutoSize = true };
            this.dtpHistoryQuery = new DateTimePicker { Location = new Point(20, 76), Width = 150, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" };
            
            this.chkAllDates = new CheckBox { Text = "Show All Dates", Location = new Point(185, 78), Width = 120, Checked = true };
            this.chkAllDates.CheckedChanged += (s, e) => this.dtpHistoryQuery.Enabled = !this.chkAllDates.Checked;
            this.dtpHistoryQuery.Enabled = false;

            this.btnQuery = new Button { Text = "Search", Location = new Point(310, 74), Width = 80, Height = 28 };
            StyleButton(this.btnQuery, Color.FromArgb(37, 99, 235), Color.White);
            this.btnQuery.Click += btnQuery_Click;

            this.btnExport = new Button { Text = " Export Excel ", Location = new Point(640, 74), Width = 160, Height = 28 };
            StyleButton(this.btnExport, Color.FromArgb(16, 185, 129), Color.White);
            this.btnExport.Click += btnExport_Click;

            this.panelHistory.Controls.AddRange(new Control[] { this.lblHistorySelectDate, this.dtpHistoryQuery, this.chkAllDates, this.btnQuery, this.btnExport });

            // Grid: History
            this.dgvHistory = new DataGridView { Location = new Point(20, 120), Width = 780, Height = 420 };
            StyleGrid(this.dgvHistory);
            this.dgvHistory.Columns.Add("Date", "Date");
            this.dgvHistory.Columns.Add("Driver", "Driver");
            this.dgvHistory.Columns.Add("Points", "Stops Count");
            this.dgvHistory.Columns.Add("Distance", "Distance (km)");
            this.dgvHistory.Columns.Add("WorkTime", "Total Work Time");
            this.dgvHistory.Columns.Add("AvgSpeed", "Avg Speed (km/h)");
            
            this.dgvHistory.Columns[0].Width = 110;
            this.dgvHistory.Columns[1].Width = 110;
            this.dgvHistory.Columns[2].Width = 100;
            this.dgvHistory.Columns[3].Width = 110;
            this.dgvHistory.Columns[4].Width = 180;
            this.dgvHistory.Columns[5].Width = 140;

            this.panelHistory.Controls.Add(this.dgvHistory);

            // Bottom Actions
            this.btnEditHistory = new Button { Text = " Edit Trip ", Location = new Point(20, 560), Width = 120, Height = 35 };
            StyleButton(this.btnEditHistory, Color.FromArgb(37, 99, 235), Color.White);
            this.btnEditHistory.Click += btnEditHistory_Click;

            this.btnDeleteHistory = new Button { Text = " Delete Trip ", Location = new Point(155, 560), Width = 120, Height = 35 };
            StyleButton(this.btnDeleteHistory, Color.FromArgb(239, 68, 68), Color.White);
            this.btnDeleteHistory.Click += btnDeleteHistory_Click;

            this.panelHistory.Controls.AddRange(new Control[] { this.btnEditHistory, this.btnDeleteHistory });
        }

        private void BuildDriversPanel()
        {
            this.panelDrivers = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Title
            this.lblDriversTitle = new Label { Text = "Driver Management", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            this.panelDrivers.Controls.Add(this.lblDriversTitle);

            // Inputs
            this.lblDriverNameLabel = new Label { Text = "Driver Name:", Location = new Point(20, 55), AutoSize = true };
            this.txtDriverName = new TextBox { Location = new Point(20, 76), Width = 200, Height = 25 };
            
            this.btnAddDriver = new Button { Text = "Add Driver", Location = new Point(235, 74), Width = 80, Height = 28 };
            StyleButton(this.btnAddDriver, Color.FromArgb(37, 99, 235), Color.White);
            this.btnAddDriver.Click += btnAddDriver_Click;

            this.btnUpdateDriver = new Button { Text = "Update Name", Location = new Point(325, 74), Width = 80, Height = 28 };
            StyleButton(this.btnUpdateDriver, Color.FromArgb(100, 116, 139), Color.White);
            this.btnUpdateDriver.Click += btnUpdateDriver_Click;

            this.panelDrivers.Controls.AddRange(new Control[] { this.lblDriverNameLabel, this.txtDriverName, this.btnAddDriver, this.btnUpdateDriver });

            // Grid
            this.dgvDrivers = new DataGridView { Location = new Point(20, 120), Width = 400, Height = 420 };
            StyleGrid(this.dgvDrivers);
            this.dgvDrivers.Columns.Add("Id", "Driver ID");
            this.dgvDrivers.Columns.Add("Name", "Driver Name");
            this.dgvDrivers.Columns[0].Visible = false; // Hide Guid
            this.dgvDrivers.Columns[1].Width = 370;
            this.dgvDrivers.SelectionChanged += dgvDrivers_SelectionChanged;

            this.panelDrivers.Controls.Add(this.dgvDrivers);

            // Delete Action
            this.btnDeleteDriver = new Button { Text = " Delete Driver ", Location = new Point(20, 560), Width = 120, Height = 35 };
            StyleButton(this.btnDeleteDriver, Color.FromArgb(239, 68, 68), Color.White);
            this.btnDeleteDriver.Click += btnDeleteDriver_Click;

            this.panelDrivers.Controls.Add(this.btnDeleteDriver);
        }

        private void BuildCustomersPanel()
        {
            this.panelCustomers = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Title
            this.lblCustomersTitle = new Label { Text = "Customer & Address Management", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            this.panelCustomers.Controls.Add(this.lblCustomersTitle);

            // Inputs
            this.lblCustomerNameLabel = new Label { Text = "Customer Name:", Location = new Point(20, 55), AutoSize = true };
            this.txtCustomerName = new TextBox { Location = new Point(20, 76), Width = 180, Height = 25 };

            this.lblCustomerAddressLabel = new Label { Text = "Delivery Address:", Location = new Point(210, 55), AutoSize = true };
            this.txtCustomerAddress = new TextBox { Location = new Point(210, 76), Width = 300, Height = 25 };

            this.btnAddCustomer = new Button { Text = "Add Customer", Location = new Point(520, 74), Width = 80, Height = 28 };
            StyleButton(this.btnAddCustomer, Color.FromArgb(37, 99, 235), Color.White);
            this.btnAddCustomer.Click += btnAddCustomer_Click;

            this.btnUpdateCustomer = new Button { Text = "Update Info", Location = new Point(610, 74), Width = 80, Height = 28 };
            StyleButton(this.btnUpdateCustomer, Color.FromArgb(100, 116, 139), Color.White);
            this.btnUpdateCustomer.Click += btnUpdateCustomer_Click;

            this.panelCustomers.Controls.AddRange(new Control[] { this.lblCustomerNameLabel, this.txtCustomerName, this.lblCustomerAddressLabel, this.txtCustomerAddress, this.btnAddCustomer, this.btnUpdateCustomer });

            // Grid
            this.dgvCustomers = new DataGridView { Location = new Point(20, 120), Width = 780, Height = 420 };
            StyleGrid(this.dgvCustomers);
            this.dgvCustomers.Columns.Add("Id", "Customer ID");
            this.dgvCustomers.Columns.Add("Name", "Customer Name");
            this.dgvCustomers.Columns.Add("Address", "Delivery Address");
            this.dgvCustomers.Columns[0].Visible = false; // Hide Guid
            this.dgvCustomers.Columns[1].Width = 200;
            this.dgvCustomers.Columns[2].Width = 550;
            this.dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;

            this.panelCustomers.Controls.Add(this.dgvCustomers);

            // Delete Action
            this.btnDeleteCustomer = new Button { Text = " Delete Customer ", Location = new Point(20, 560), Width = 120, Height = 35 };
            StyleButton(this.btnDeleteCustomer, Color.FromArgb(239, 68, 68), Color.White);
            this.btnDeleteCustomer.Click += btnDeleteCustomer_Click;

            this.panelCustomers.Controls.Add(this.btnDeleteCustomer);
        }

        private void BuildSettingsPanel()
        {
            this.panelSettings = new Panel { Dock = DockStyle.Fill, Visible = false };

            // Title
            this.lblSettingsTitle = new Label { Text = "System Settings", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            this.panelSettings.Controls.Add(this.lblSettingsTitle);

            // Inputs
            this.lblCompanyAddressLabel = new Label { Text = "Company Address (Starting & Ending Location for all trips):", Location = new Point(20, 70), Width = 500, AutoSize = false, Height = 20 };
            this.txtCompanyAddress = new TextBox { Location = new Point(20, 95), Width = 550, Height = 25 };

            this.lblGoogleApiKeyLabel = new Label { Text = "Google Maps API Key (Required for distance calculations):", Location = new Point(20, 145), Width = 500, AutoSize = false, Height = 20 };
            this.txtGoogleMapsApiKey = new TextBox { Location = new Point(20, 170), Width = 550, Height = 25, UseSystemPasswordChar = true };

            this.lblSettingsWarning = new Label { Text = "", Location = new Point(20, 220), Width = 550, Height = 55, ForeColor = Color.FromArgb(220, 38, 38), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };

            this.btnSaveSettings = new Button { Text = " Save Configuration ", Location = new Point(20, 290), Width = 150, Height = 40 };
            StyleButton(this.btnSaveSettings, Color.FromArgb(79, 70, 229), Color.White); // Indigo
            this.btnSaveSettings.Click += btnSaveSettings_Click;

            this.panelSettings.Controls.AddRange(new Control[] { this.lblCompanyAddressLabel, this.txtCompanyAddress, this.lblGoogleApiKeyLabel, this.txtGoogleMapsApiKey, this.lblSettingsWarning, this.btnSaveSettings });
        }

        // --- Helper Stylers ---
        private void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(226, 232, 240); // Slate 200
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 28;

            // Column Header style
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59); // Slate 800
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Default Cell style
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85); // Slate 700
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254); // Blue 100
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59); // Slate 800
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Alternating Row style
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252); // Slate 50
        }
    }
}
