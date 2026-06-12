using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeliverySystem.Models;
using DeliverySystem.Services;

namespace DeliverySystem
{
    public partial class MainForm : Form
    {
        // Data states
        private AppSettings _settings = new();
        private List<Driver> _drivers = new();
        private List<Customer> _customers = new();
        private List<Trip> _trips = new();

        // Selected entity for update/delete
        private Driver? _selectedDriver = null;
        private Customer? _selectedCustomer = null;

        // Current trip being entered/edited
        private List<DeliveryPoint> _currentTripDeliveryPoints = new();
        private List<RouteSegment>? _calculatedSegments = null;
        private Guid? _editingTripId = null; // If not null, we are editing an existing trip

        // Bilingual Translation Dictionary
        private static readonly Dictionary<string, (string Zh, string En)> Translations = new()
        {
            // Form & Sidebar
            { "FormTitle", ("司机送货记录管理系统", "Driver Delivery Management System") },
            { "SidebarTitle", ("食品工厂送货系统", "Delivery Manager") },
            { "MenuTripEntry", ("行程录入", "Trip Entry") },
            { "MenuHistory", ("历史行程", "Trip History") },
            { "MenuDrivers", ("司机管理", "Drivers") },
            { "MenuCustomers", ("客户管理", "Customers") },
            { "MenuSettings", ("系统配置", "System Settings") },
            { "LanguageLabel", ("Language / 语言:", "Language / 语言:") },
            
            // Trip Entry Panel
            { "TripEntryTitle", ("行程录入与计算", "Trip Entry & Routing") },
            { "SelectDriver", ("选择司机:", "Select Driver:") },
            { "DeliveryDate", ("送货日期:", "Delivery Date:") },
            { "AddDeliveryStop", ("新增送货地点:", "Add Delivery Stop:") },
            { "SelectCustomer", ("选择客户:", "Select Customer:") },
            { "StopDuration", ("停留时间 (分钟):", "Stop Duration (mins):") },
            { "BtnAddStop", ("+ 添加送货点", "+ Add Stop") },
            { "BtnMoveUp", ("↑ 上移", "↑ Move Up") },
            { "BtnMoveDown", ("↓ 下移", "↓ Move Down") },
            { "BtnDeleteStop", ("删除选中", "Delete Stop") },
            { "RouteLegsHeader", ("地图路线详情 (系统根据顺序逐段计算)", "Calculated Route Legs (Ordered Step-by-Step)") },
            
            // Grid Columns for stops
            { "GridSeq", ("序号", "Seq") },
            { "GridCustomer", ("客户名称", "Customer") },
            { "GridAddress", ("送货地址", "Delivery Address") },
            { "GridStopTime", ("停留(分)", "Stop (m)") },
            
            // Grid Columns for routes
            { "GridOrigin", ("起点", "Origin") },
            { "GridDestination", ("终点", "Destination") },
            { "GridDistance", ("距离(公里)", "Distance (km)") },
            { "GridDrivingTime", ("行驶时间", "Driving Time") },
            
            // Trip Stats
            { "TripSummaryTitle", (" 本日行程统计结果 ", " Daily Trip Summary ") },
            { "TotalDistance", ("总行驶里程:", "Total Distance:") },
            { "TotalDrivingTime", ("总驾驶时间:", "Total Driving Time:") },
            { "TotalStopTime", ("总停留时间:", "Total Stop Time:") },
            { "TotalWorkTime", ("总工作时间:", "Total Work Time:") },
            { "AverageSpeed", ("平均车速:", "Average Speed:") },
            { "BtnReCalculate", (" 重新计算路线 ", " Re-calculate ") },
            { "BtnSaveTrip", (" 【确认保存】 ", " Save Trip ") },
            { "CalculatingProgress", ("正在计算路线，请稍候...", "Calculating route segments, please wait...") },

            // History Panel
            { "HistoryTitle", ("历史行程记录", "Historical Trip Records") },
            { "HistorySelectDate", ("选择日期:", "Select Date:") },
            { "HistoryShowAll", ("查看全部日期", "Show All Dates") },
            { "BtnSearch", ("查询记录", "Search") },
            { "BtnExportExcel", (" 导出 Excel 报表 ", " Export Excel ") },
            
            // Grid Columns for history
            { "GridHistDate", ("送货日期", "Date") },
            { "GridHistDriver", ("司机姓名", "Driver") },
            { "GridHistStops", ("送货点个数", "Stops Count") },
            { "GridHistDist", ("总里程(公里)", "Distance (km)") },
            { "GridHistWork", ("总工作时间", "Total Work Time") },
            { "GridHistSpeed", ("平均速度(km/h)", "Avg Speed (km/h)") },
            { "BtnEditTrip", (" 编辑选中行程 ", " Edit Trip ") },
            { "BtnDeleteTrip", (" 删除选中行程 ", " Delete Trip ") },

            // Driver Panel
            { "DriverTitle", ("司机人员管理", "Driver Management") },
            { "DriverNameLabel", ("司机姓名:", "Driver Name:") },
            { "BtnAddDriver", ("新增司机", "Add Driver") },
            { "BtnUpdateDriver", ("修改姓名", "Update Name") },
            
            // Grid Columns for drivers
            { "GridDriverId", ("司机ID", "Driver ID") },
            { "GridDriverName", ("司机姓名", "Driver Name") },
            { "BtnDeleteDriver", (" 删除选中司机 ", " Delete Driver ") },

            // Customer Panel
            { "CustomerTitle", ("客户及送货地址管理", "Customer & Address Management") },
            { "CustomerNameLabel", ("客户名称:", "Customer Name:") },
            { "CustomerAddressLabel", ("送货地址:", "Delivery Address:") },
            { "BtnAddCustomer", ("新增客户", "Add Customer") },
            { "BtnUpdateCustomer", ("修改信息", "Update Info") },
            
            // Grid Columns for customers
            { "GridCustomerId", ("客户ID", "Customer ID") },
            { "GridCustomerName", ("客户名称", "Customer Name") },
            { "GridCustomerAddr", ("送货地址", "Delivery Address") },
            { "BtnDeleteCustomer", (" 删除选中客户 ", " Delete Customer ") },

            // Settings Panel
            { "SettingsTitle", ("系统配置", "System Settings") },
            { "CompanyAddressLabel", ("公司地址 (作为所有送货行程的起点与终点):", "Company Address (Starting & Ending Location for all trips):") },
            { "GoogleApiKeyLabel", ("Google Maps API Key (用于路段路线的计算):", "Google Maps API Key (Required for distance calculations):") },
            { "BtnSaveSettings", (" 保存系统配置 ", " Save Configuration ") },
            { "SettingsFirstRunNotice", ("【提示】系统首次运行，请配置公司地址和 Google 地图 API Key。", "【Notice】System is running for the first time. Please configure the company address and Google Maps API Key.") },
            
            // Prompts, Warnings & Titles
            { "SettingsMissingError", ("请先配置公司地址，否则无法启用其他功能板块。", "Please configure the company address first, otherwise other features cannot be enabled.") },
            { "ConfigIncompleteTitle", ("系统配置未完成", "Configuration Incomplete") },
            { "WelcomeNotice", ("欢迎使用！请先配置您的公司地址和 Google Maps API Key 以激活行程路线计算功能。", "Welcome! Please configure your company address and Google Maps API Key first to enable route calculations.") },
            { "InitTitle", ("系统初始化", "System Initialization") },
            { "DriverNameEmpty", ("司机姓名不能为空。", "Driver name cannot be empty.") },
            { "WarningTitle", ("警告", "Warning") },
            { "DriverExists", ("该司机姓名已存在。", "This driver name already exists.") },
            { "SuccessTitle", ("成功", "Success") },
            { "DriverAddedSuccess", ("司机新增成功！", "Driver added successfully!") },
            { "SelectDriverModify", ("请先从列表中选择要修改的司机。", "Please select a driver from the list to modify.") },
            { "DriverUpdatedSuccess", ("修改司机姓名成功！", "Driver name updated successfully!") },
            { "ConfirmDeleteDriver", ("确认删除司机【{0}】吗？这不会删除历史行程，但其历史行程将保留当前名字。", "Are you sure you want to delete driver 【{0}】? This will not delete historical trips, but their existing trips will retain the current name.") },
            { "ConfirmTitle", ("确认", "Confirm") },
            { "DriverDeletedSuccess", ("删除司机成功！", "Driver deleted successfully!") },
            { "CustomerNameAddressEmpty", ("客户名称和送货地址均不能为空。", "Customer name and delivery address cannot be empty.") },
            { "CustomerExists", ("该客户名称已存在。", "This customer name already exists.") },
            { "CustomerAddedSuccess", ("新增客户及地址成功！", "Customer added successfully!") },
            { "SelectCustomerModify", ("请从列表中选择要修改的客户。", "Please select a customer from the list to modify.") },
            { "CustomerUpdatedSuccess", ("修改客户信息成功！", "Customer info updated successfully!") },
            { "ConfirmDeleteCustomer", ("确认删除客户【{0}】及其地址吗？", "Are you sure you want to delete customer 【{0}】 and their address?") },
            { "CustomerDeletedSuccess", ("删除客户成功！", "Customer deleted successfully!") },
            { "CompanyAddressRequired", ("公司地址为必填项。", "Company address is a required field.") },
            { "SettingsSavedSuccess", ("系统设置保存成功！", "System settings saved successfully!") },
            { "SaveSettingsException", ("保存设置时发生异常: {0}", "Exception occurred while saving settings: {0}") },
            { "SaveFailedTitle", ("保存失败", "Save Failed") },
            { "SelectCustomerStop", ("请先选择送货点客户。", "Please select a customer stop first.") },
            { "SelectStopToDelete", ("请先在列表中选中要删除的行。", "Please select the stop in the list to delete first.") },
            { "ConfigCompanyAddressFirst", ("请先在系统配置中设置公司地址！", "Please configure the company address in System Settings first!") },
            { "RouteCalcError", ("路线计算错误：\n{0}", "Route calculation error:\n{0}") },
            { "CalculationFailedTitle", ("计算失败", "Calculation Failed") },
            { "SelectDriverFirst", ("请先选择司机姓名。", "Please select a driver name first.") },
            { "TripStopsEmpty", ("送货地址列表为空，无法保存行程。", "The delivery stop list is empty. Cannot save trip.") },
            { "ReCalcBeforeSave", ("请重新计算路线，获取最新行程数据后再行保存。", "Please re-calculate the route to obtain the latest route data before saving.") },
            { "DriverNotFound", ("司机在人员管理库中未找到，请重新确认。", "Driver not found in the database. Please verify.") },
            { "TripSavedSuccess", ("行程记录保存成功！已更新至历史数据库。", "Trip record saved successfully! Historical database updated.") },
            { "TripSaveFailed", ("行程保存失败: {0}", "Failed to save trip: {0}") },
            { "SelectTripEdit", ("请先选中一条历史记录进行编辑。", "Please select a historical record to edit.") },
            { "ConfirmDeleteTrip", ("确认删除司机【{0}】在【{1}】的送货行程记录吗？", "Are you sure you want to delete the trip record for driver 【{0}】 on 【{1}】?") },
            { "TripDeletedSuccess", ("历史行程删除成功！", "Historical trip deleted successfully!") },
            { "NoTripDataExport", ("当前查询结果下没有要导出的行程数据。", "There is no trip data to export in the current query.") },
            { "ExcelFileFilter", ("Excel 文件 (*.xlsx)|*.xlsx", "Excel Files (*.xlsx)|*.xlsx") },
            { "ExcelFileNameTemplate", ("食品工厂司机送货记录_{0}.xlsx", "Food_Factory_Driver_Delivery_Records_{0}.xlsx") },
            { "ExcelSaveTitle", ("选择 Excel 报表导出保存路径", "Select Save Path for Excel Report") },
            { "ExcelExportSuccess", ("Excel 报表生成并导出成功！", "Excel report generated and exported successfully!") },
            { "ExcelExportFailed", ("导出 Excel 失败：\n{0}", "Failed to export Excel:\n{0}") },
            { "AllHistoryDesc", ("全部历史记录", "All_History") },
            
            // Format units
            { "UnitKilometer", (" {0} 公里", " {0} km") },
            { "UnitHourMinute", ("{0} 小时 {1} 分钟", "{0} hrs {1} mins") },
            { "UnitMinute", ("{0} 分钟", "{0} mins") },
            { "UnitSpeed", (" {0} 公里/小时", " {0} km/h") },
            { "AddressCompany", ("公司地址", "Company Address") },
            { "AddressReturn", ("返回公司", "Return to Company") }
        };

        private string GetText(string key, params object[] args)
        {
            if (Translations.TryGetValue(key, out var t))
            {
                string template = _settings.Language == "en" ? t.En : t.Zh;
                if (args != null && args.Length > 0)
                {
                    return string.Format(template, args);
                }
                return template;
            }
            return key;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Load data from JSON storage
            LoadAllData();

            // 2. Setup language selector index without triggering save/refresh loop
            this.cbLanguage.SelectedIndexChanged -= cbLanguage_SelectedIndexChanged;
            if (_settings.Language == "en")
            {
                cbLanguage.SelectedIndex = 1; // English
            }
            else
            {
                cbLanguage.SelectedIndex = 0; // 简体中文
                _settings.Language = "zh-CN";
            }
            this.cbLanguage.SelectedIndexChanged += cbLanguage_SelectedIndexChanged;

            // 3. Apply bilingual texts across all UI elements
            UpdateUILanguage();

            // 4. Initialize UI views
            RefreshDriverDropdown();
            RefreshCustomerDropdown();
            RefreshDriversGrid();
            RefreshCustomersGrid();
            RefreshHistoryGrid();

            // 5. Check if company address is configured
            CheckSettingsAndActivate();
        }

        #region Language Switcher Logic
        private void cbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            string newLang = cbLanguage.SelectedIndex == 1 ? "en" : "zh-CN";
            if (_settings.Language != newLang)
            {
                _settings.Language = newLang;
                
                // Update UI text values
                UpdateUILanguage();

                // Re-populate grids in case they hold static header text
                RefreshDriversGrid();
                RefreshCustomersGrid();
                RefreshHistoryGrid();

                // Refresh current stats if any route was rendered
                if (_currentTripDeliveryPoints.Count > 0 && _calculatedSegments != null)
                {
                    RenderSegmentsAndStatsFromTrip(new Trip
                    {
                        Date = dtpDate.Value,
                        DriverName = cbDriver.SelectedItem?.ToString() ?? "",
                        DeliveryPoints = _currentTripDeliveryPoints,
                        CompanyAddress = _settings.CompanyAddress,
                        RouteSegments = _calculatedSegments,
                        TotalDistanceKm = _calculatedSegments.Sum(s => s.DistanceKm),
                        TotalDrivingTimeMinutes = _calculatedSegments.Sum(s => s.DurationMinutes),
                        TotalStopTimeMinutes = _currentTripDeliveryPoints.Sum(p => p.StopTimeMinutes),
                        TotalWorkTimeMinutes = _calculatedSegments.Sum(s => s.DurationMinutes) + _currentTripDeliveryPoints.Sum(p => p.StopTimeMinutes),
                        AverageSpeedKmh = _calculatedSegments.Sum(s => s.DurationMinutes) > 0 ? (_calculatedSegments.Sum(s => s.DistanceKm) / (_calculatedSegments.Sum(s => s.DurationMinutes) / 60.0)) : 0
                    });
                }

                // Save updated configuration
                try
                {
                    DataService.SaveSettings(_settings);
                }
                catch
                {
                    // Fail silently
                }
            }
        }

        private void UpdateUILanguage()
        {
            // 1. Form & Sidebar
            this.Text = GetText("FormTitle");
            lblSidebarTitle.Text = GetText("SidebarTitle");
            btnMenuTripEntry.Text = "   " + GetText("MenuTripEntry");
            btnMenuHistory.Text = "   " + GetText("MenuHistory");
            btnMenuDrivers.Text = "   " + GetText("MenuDrivers");
            btnMenuCustomers.Text = "   " + GetText("MenuCustomers");
            btnMenuSettings.Text = "   " + GetText("MenuSettings");
            lblLanguage.Text = GetText("LanguageLabel");

            // 2. Trip Entry Panel Controls
            lblTripEntryTitle.Text = GetText("TripEntryTitle");
            lblSelectDriver.Text = GetText("SelectDriver");
            lblSelectDate.Text = GetText("DeliveryDate");
            lblAddPointHeader.Text = GetText("AddDeliveryStop");
            lblCustomerSel.Text = GetText("SelectCustomer");
            lblStopTimeSel.Text = GetText("StopDuration");
            btnAddPoint.Text = GetText("BtnAddStop");
            btnMoveUp.Text = GetText("BtnMoveUp");
            btnMoveDown.Text = GetText("BtnMoveDown");
            btnDeletePoint.Text = GetText("BtnDeleteStop");
            lblRoutesHeader.Text = GetText("RouteLegsHeader");
            gbStats.Text = GetText("TripSummaryTitle");
            
            lblStatDistanceTitle.Text = GetText("TotalDistance");
            lblStatDrivingTitle.Text = GetText("TotalDrivingTime");
            lblStatStopTitle.Text = GetText("TotalStopTime");
            lblStatWorkTitle.Text = GetText("TotalWorkTime");
            lblStatSpeedTitle.Text = GetText("AverageSpeed");
            
            btnCalculateRoute.Text = GetText("BtnReCalculate");
            btnSaveTrip.Text = GetText("BtnSaveTrip");
            lblCalculating.Text = GetText("CalculatingProgress");

            // Grid column headers translation: dgvPoints
            dgvPoints.Columns["Seq"].HeaderText = GetText("GridSeq");
            dgvPoints.Columns["Customer"].HeaderText = GetText("GridCustomer");
            dgvPoints.Columns["Address"].HeaderText = GetText("GridAddress");
            dgvPoints.Columns["StopTime"].HeaderText = GetText("GridStopTime");

            // Grid column headers translation: dgvRoutes
            dgvRoutes.Columns["Origin"].HeaderText = GetText("GridOrigin");
            dgvRoutes.Columns["Destination"].HeaderText = GetText("GridDestination");
            dgvRoutes.Columns["Distance"].HeaderText = GetText("GridDistance");
            dgvRoutes.Columns["Duration"].HeaderText = GetText("GridDrivingTime");

            // 3. History Panel Controls
            lblHistoryTitle.Text = GetText("HistoryTitle");
            lblHistorySelectDate.Text = GetText("HistorySelectDate");
            chkAllDates.Text = GetText("HistoryShowAll");
            btnQuery.Text = GetText("BtnSearch");
            btnExport.Text = GetText("BtnExportExcel");
            btnEditHistory.Text = GetText("BtnEditTrip");
            btnDeleteHistory.Text = GetText("BtnDeleteTrip");

            // Grid column headers translation: dgvHistory
            dgvHistory.Columns["Date"].HeaderText = GetText("GridHistDate");
            dgvHistory.Columns["Driver"].HeaderText = GetText("GridHistDriver");
            dgvHistory.Columns["Points"].HeaderText = GetText("GridHistStops");
            dgvHistory.Columns["Distance"].HeaderText = GetText("GridHistDist");
            dgvHistory.Columns["WorkTime"].HeaderText = GetText("GridHistWork");
            dgvHistory.Columns["AvgSpeed"].HeaderText = GetText("GridHistSpeed");

            // 4. Drivers Panel Controls
            lblDriversTitle.Text = GetText("DriverTitle");
            lblDriverNameLabel.Text = GetText("DriverNameLabel");
            btnAddDriver.Text = GetText("BtnAddDriver");
            btnUpdateDriver.Text = GetText("BtnUpdateDriver");
            btnDeleteDriver.Text = GetText("BtnDeleteDriver");
            dgvDrivers.Columns["Name"].HeaderText = GetText("GridDriverName");

            // 5. Customers Panel Controls
            lblCustomersTitle.Text = GetText("CustomerTitle");
            lblCustomerNameLabel.Text = GetText("CustomerNameLabel");
            lblCustomerAddressLabel.Text = GetText("CustomerAddressLabel");
            btnAddCustomer.Text = GetText("BtnAddCustomer");
            btnUpdateCustomer.Text = GetText("BtnUpdateInfo"); // Add default fallback if missing
            btnDeleteCustomer.Text = GetText("BtnDeleteCustomer");
            dgvCustomers.Columns["Name"].HeaderText = GetText("GridCustomerName");
            dgvCustomers.Columns["Address"].HeaderText = GetText("GridCustomerAddr");

            // 6. Settings Panel Controls
            lblSettingsTitle.Text = GetText("SettingsTitle");
            lblCompanyAddressLabel.Text = GetText("CompanyAddressLabel");
            lblGoogleApiKeyLabel.Text = GetText("GoogleApiKeyLabel");
            btnSaveSettings.Text = GetText("BtnSaveSettings");

            // Sync warning text if first run notice was active
            if (string.IsNullOrWhiteSpace(_settings.CompanyAddress))
            {
                lblSettingsWarning.Text = GetText("SettingsFirstRunNotice");
            }
        }
        #endregion

        #region Data Load & Save Helpers
        private void LoadAllData()
        {
            _settings = DataService.LoadSettings();
            _drivers = DataService.LoadDrivers();
            _customers = DataService.LoadCustomers();
            _trips = DataService.LoadTrips();
        }

        private void CheckSettingsAndActivate()
        {
            txtCompanyAddress.Text = _settings.CompanyAddress;
            txtGoogleMapsApiKey.Text = _settings.GoogleMapsApiKey;

            if (string.IsNullOrWhiteSpace(_settings.CompanyAddress))
            {
                lblSettingsWarning.Text = GetText("SettingsFirstRunNotice");
                
                // Switch to Settings panel and force configuration
                SwitchToPanel(panelSettings, btnMenuSettings);
                MessageBox.Show(GetText("WelcomeNotice"), GetText("InitTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblSettingsWarning.Text = string.Empty;
                // Switch to Trip Entry panel by default
                SwitchToPanel(panelTripEntry, btnMenuTripEntry);
            }
        }
        #endregion

        #region Panel Switching & Menu UI Styles
        private void SwitchToPanel(Panel activePanel, Button activeMenuButton)
        {
            // Check if settings are missing before allowing navigation to other panels
            if (activePanel != panelSettings && string.IsNullOrWhiteSpace(_settings.CompanyAddress))
            {
                MessageBox.Show(GetText("SettingsMissingError"), GetText("ConfigIncompleteTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SwitchToPanel(panelSettings, btnMenuSettings);
                return;
            }

            // Hide all sub-panels
            panelTripEntry.Visible = false;
            panelHistory.Visible = false;
            panelDrivers.Visible = false;
            panelCustomers.Visible = false;
            panelSettings.Visible = false;

            // Show active panel
            activePanel.Visible = true;
            activePanel.BringToFront();

            // Reset all menu buttons text color
            btnMenuTripEntry.ForeColor = Color.FromArgb(148, 163, 184); // Slate 400
            btnMenuTripEntry.BackColor = Color.Transparent;

            btnMenuHistory.ForeColor = Color.FromArgb(148, 163, 184);
            btnMenuHistory.BackColor = Color.Transparent;

            btnMenuDrivers.ForeColor = Color.FromArgb(148, 163, 184);
            btnMenuDrivers.BackColor = Color.Transparent;

            btnMenuCustomers.ForeColor = Color.FromArgb(148, 163, 184);
            btnMenuCustomers.BackColor = Color.Transparent;

            btnMenuSettings.ForeColor = Color.FromArgb(148, 163, 184);
            btnMenuSettings.BackColor = Color.Transparent;

            // Highlight selected menu button
            activeMenuButton.ForeColor = Color.White;
            activeMenuButton.BackColor = Color.FromArgb(30, 41, 59); // Slate 800
        }

        private void btnMenuTripEntry_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelTripEntry, btnMenuTripEntry);
            RefreshDriverDropdown();
            RefreshCustomerDropdown();
        }

        private void btnMenuHistory_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelHistory, btnMenuHistory);
            RefreshHistoryGrid();
        }

        private void btnMenuDrivers_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelDrivers, btnMenuDrivers);
            RefreshDriversGrid();
        }

        private void btnMenuCustomers_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelCustomers, btnMenuCustomers);
            RefreshCustomersGrid();
        }

        private void btnMenuSettings_Click(object sender, EventArgs e)
        {
            SwitchToPanel(panelSettings, btnMenuSettings);
        }
        #endregion

        #region Driver Management Logic
        private void RefreshDriversGrid()
        {
            dgvDrivers.Rows.Clear();
            foreach (var driver in _drivers)
            {
                dgvDrivers.Rows.Add(driver.Id, driver.Name);
            }
            txtDriverName.Clear();
            _selectedDriver = null;
        }

        private void RefreshDriverDropdown()
        {
            cbDriver.Items.Clear();
            foreach (var driver in _drivers)
            {
                cbDriver.Items.Add(driver.Name);
            }
            if (cbDriver.Items.Count > 0)
            {
                cbDriver.SelectedIndex = 0;
            }
        }

        private void dgvDrivers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count > 0)
            {
                var row = dgvDrivers.SelectedRows[0];
                Guid id = (Guid)row.Cells[0].Value;
                _selectedDriver = _drivers.FirstOrDefault(d => d.Id == id);
                if (_selectedDriver != null)
                {
                    txtDriverName.Text = _selectedDriver.Name;
                }
            }
        }

        private void btnAddDriver_Click(object sender, EventArgs e)
        {
            string name = txtDriverName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(GetText("DriverNameEmpty"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_drivers.Any(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(GetText("DriverExists"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var driver = new Driver { Name = name };
            _drivers.Add(driver);
            DataService.SaveDrivers(_drivers);
            RefreshDriversGrid();
            RefreshDriverDropdown();
            MessageBox.Show(GetText("DriverAddedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdateDriver_Click(object sender, EventArgs e)
        {
            if (_selectedDriver == null)
            {
                MessageBox.Show(GetText("SelectDriverModify"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newName = txtDriverName.Text.Trim();
            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show(GetText("DriverNameEmpty"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_drivers.Any(d => d.Id != _selectedDriver.Id && d.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(GetText("DriverExists"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sync driver name in history trips
            foreach (var trip in _trips.Where(t => t.DriverId == _selectedDriver.Id))
            {
                trip.DriverName = newName;
            }

            _selectedDriver.Name = newName;
            DataService.SaveDrivers(_drivers);
            DataService.SaveTrips(_trips);
            RefreshDriversGrid();
            RefreshDriverDropdown();
            MessageBox.Show(GetText("DriverUpdatedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteDriver_Click(object sender, EventArgs e)
        {
            if (_selectedDriver == null)
            {
                MessageBox.Show(GetText("SelectDriverModify"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(GetText("ConfirmDeleteDriver", _selectedDriver.Name), GetText("ConfirmTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _drivers.Remove(_selectedDriver);
                DataService.SaveDrivers(_drivers);
                RefreshDriversGrid();
                RefreshDriverDropdown();
                MessageBox.Show(GetText("DriverDeletedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region Customer Address Management Logic
        private void RefreshCustomersGrid()
        {
            dgvCustomers.Rows.Clear();
            foreach (var cust in _customers)
            {
                dgvCustomers.Rows.Add(cust.Id, cust.Name, cust.Address);
            }
            txtCustomerName.Clear();
            txtCustomerAddress.Clear();
            _selectedCustomer = null;
        }

        private void RefreshCustomerDropdown()
        {
            cbCustomer.Items.Clear();
            foreach (var cust in _customers)
            {
                cbCustomer.Items.Add(cust.Name);
            }
            if (cbCustomer.Items.Count > 0)
            {
                cbCustomer.SelectedIndex = 0;
            }
        }

        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count > 0)
            {
                var row = dgvCustomers.SelectedRows[0];
                Guid id = (Guid)row.Cells[0].Value;
                _selectedCustomer = _customers.FirstOrDefault(c => c.Id == id);
                if (_selectedCustomer != null)
                {
                    txtCustomerName.Text = _selectedCustomer.Name;
                    txtCustomerAddress.Text = _selectedCustomer.Address;
                }
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            string name = txtCustomerName.Text.Trim();
            string addr = txtCustomerAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(addr))
            {
                MessageBox.Show(GetText("CustomerNameAddressEmpty"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_customers.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(GetText("CustomerExists"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = new Customer { Name = name, Address = addr };
            _customers.Add(customer);
            DataService.SaveCustomers(_customers);
            RefreshCustomersGrid();
            RefreshCustomerDropdown();
            MessageBox.Show(GetText("CustomerAddedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show(GetText("SelectCustomerModify"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtCustomerName.Text.Trim();
            string addr = txtCustomerAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(addr))
            {
                MessageBox.Show(GetText("CustomerNameAddressEmpty"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_customers.Any(c => c.Id != _selectedCustomer.Id && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(GetText("CustomerExists"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedCustomer.Name = name;
            _selectedCustomer.Address = addr;
            DataService.SaveCustomers(_customers);
            RefreshCustomersGrid();
            RefreshCustomerDropdown();
            MessageBox.Show(GetText("CustomerUpdatedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (_selectedCustomer == null)
            {
                MessageBox.Show(GetText("SelectCustomerModify"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(GetText("ConfirmDeleteCustomer", _selectedCustomer.Name), GetText("ConfirmTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                _customers.Remove(_selectedCustomer);
                DataService.SaveCustomers(_customers);
                RefreshCustomersGrid();
                RefreshCustomerDropdown();
                MessageBox.Show(GetText("CustomerDeletedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion

        #region Settings Configuration Logic
        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            string address = txtCompanyAddress.Text.Trim();
            string apiKey = txtGoogleMapsApiKey.Text.Trim();

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show(GetText("CompanyAddressRequired"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _settings.CompanyAddress = address;
            _settings.GoogleMapsApiKey = apiKey;

            try
            {
                DataService.SaveSettings(_settings);
                lblSettingsWarning.Text = string.Empty;
                MessageBox.Show(GetText("SettingsSavedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Automatically route to Trip Entry panel
                SwitchToPanel(panelTripEntry, btnMenuTripEntry);
            }
            catch (Exception ex)
            {
                MessageBox.Show(GetText("SaveSettingsException", ex.Message), GetText("SaveFailedTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Trip Entry & Route Calculation Logic
        private void RefreshTripPointsGrid()
        {
            dgvPoints.Rows.Clear();
            for (int i = 0; i < _currentTripDeliveryPoints.Count; i++)
            {
                var pt = _currentTripDeliveryPoints[i];
                dgvPoints.Rows.Add(i + 1, pt.CustomerName, pt.Address, pt.StopTimeMinutes);
            }
            
            // Auto trigger route calculation since points changed
            _ = CalculateRouteAsync();
        }

        private void btnAddPoint_Click(object sender, EventArgs e)
        {
            if (cbCustomer.SelectedIndex < 0)
            {
                MessageBox.Show(GetText("SelectCustomerStop"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = cbCustomer.SelectedItem.ToString() ?? "";
            var cust = _customers.FirstOrDefault(c => c.Name == name);
            if (cust == null) return;

            int stopTime = (int)numStopTime.Value;

            var pt = new DeliveryPoint
            {
                CustomerId = cust.Id,
                CustomerName = cust.Name,
                Address = cust.Address,
                StopTimeMinutes = stopTime
            };

            _currentTripDeliveryPoints.Add(pt);
            RefreshTripPointsGrid();
        }

        private void btnDeletePoint_Click(object sender, EventArgs e)
        {
            if (dgvPoints.SelectedRows.Count > 0)
            {
                int idx = dgvPoints.SelectedRows[0].Index;
                if (idx >= 0 && idx < _currentTripDeliveryPoints.Count)
                {
                    _currentTripDeliveryPoints.RemoveAt(idx);
                    RefreshTripPointsGrid();
                }
            }
            else
            {
                MessageBox.Show(GetText("SelectStopToDelete"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMoveUp_Click(object sender, EventArgs e)
        {
            if (dgvPoints.SelectedRows.Count > 0)
            {
                int idx = dgvPoints.SelectedRows[0].Index;
                if (idx > 0 && idx < _currentTripDeliveryPoints.Count)
                {
                    var temp = _currentTripDeliveryPoints[idx];
                    _currentTripDeliveryPoints[idx] = _currentTripDeliveryPoints[idx - 1];
                    _currentTripDeliveryPoints[idx - 1] = temp;
                    RefreshTripPointsGrid();
                    
                    // Maintain selection
                    dgvPoints.ClearSelection();
                    dgvPoints.Rows[idx - 1].Selected = true;
                }
            }
        }

        private void btnMoveDown_Click(object sender, EventArgs e)
        {
            if (dgvPoints.SelectedRows.Count > 0)
            {
                int idx = dgvPoints.SelectedRows[0].Index;
                if (idx >= 0 && idx < _currentTripDeliveryPoints.Count - 1)
                {
                    var temp = _currentTripDeliveryPoints[idx];
                    _currentTripDeliveryPoints[idx] = _currentTripDeliveryPoints[idx + 1];
                    _currentTripDeliveryPoints[idx + 1] = temp;
                    RefreshTripPointsGrid();

                    // Maintain selection
                    dgvPoints.ClearSelection();
                    dgvPoints.Rows[idx + 1].Selected = true;
                }
            }
        }

        private async void btnCalculateRoute_Click(object sender, EventArgs e)
        {
            await CalculateRouteAsync();
        }

        private void cbDriver_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckAndLoadExistingTripForDriverAndDate();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            CheckAndLoadExistingTripForDriverAndDate();
        }

        private void CheckAndLoadExistingTripForDriverAndDate()
        {
            if (cbDriver.SelectedIndex < 0) return;
            string driverName = cbDriver.SelectedItem.ToString() ?? "";
            DateTime date = dtpDate.Value.Date;

            var driverObj = _drivers.FirstOrDefault(d => d.Name == driverName);
            if (driverObj == null) return;

            var existingTrip = _trips.FirstOrDefault(t => t.Date.Date == date && t.DriverId == driverObj.Id);
            if (existingTrip != null)
            {
                _editingTripId = existingTrip.Id;
                _currentTripDeliveryPoints = existingTrip.DeliveryPoints.ToList();
                _calculatedSegments = existingTrip.RouteSegments.ToList();
                RenderSegmentsAndStatsFromTrip(existingTrip);
            }
            else
            {
                _editingTripId = null;
                _currentTripDeliveryPoints.Clear();
                _calculatedSegments = null;
                dgvPoints.Rows.Clear();
                dgvRoutes.Rows.Clear();
                ResetStatsLabels();
            }
        }

        private void RenderSegmentsAndStatsFromTrip(Trip trip)
        {
            // Load delivery points grid
            dgvPoints.Rows.Clear();
            for (int i = 0; i < trip.DeliveryPoints.Count; i++)
            {
                var pt = trip.DeliveryPoints[i];
                dgvPoints.Rows.Add(i + 1, pt.CustomerName, pt.Address, pt.StopTimeMinutes);
            }

            // Load route segments grid
            dgvRoutes.Rows.Clear();
            if (trip.RouteSegments != null)
            {
                for (int i = 0; i < trip.RouteSegments.Count; i++)
                {
                    var seg = trip.RouteSegments[i];
                    string displayOrigin = i == 0 ? GetText("AddressCompany") : trip.DeliveryPoints[i - 1].CustomerName;
                    string displayDest = i == trip.RouteSegments.Count - 1 ? GetText("AddressReturn") : trip.DeliveryPoints[i].CustomerName;

                    dgvRoutes.Rows.Add(displayOrigin, displayDest, seg.DistanceKm, FormatDuration(seg.DurationMinutes));
                }
            }

            // Update stats labels
            lblStatDistanceValue.Text = GetText("UnitKilometer", Math.Round(trip.TotalDistanceKm, 2));
            lblStatDrivingValue.Text = FormatDuration(trip.TotalDrivingTimeMinutes);
            lblStatStopValue.Text = GetText("UnitMinute", trip.TotalStopTimeMinutes);
            lblStatWorkValue.Text = FormatDuration(trip.TotalWorkTimeMinutes);
            lblStatSpeedValue.Text = GetText("UnitSpeed", Math.Round(trip.AverageSpeedKmh, 1));
        }

        private void ResetStatsLabels()
        {
            lblStatDistanceValue.Text = "--";
            lblStatDrivingValue.Text = "--";
            lblStatStopValue.Text = "--";
            lblStatWorkValue.Text = "--";
            lblStatSpeedValue.Text = "--";
        }

        private void SetCalculatingState(bool calculating)
        {
            lblCalculating.Visible = calculating;
            btnCalculateRoute.Enabled = !calculating;
            btnSaveTrip.Enabled = !calculating;
            btnAddPoint.Enabled = !calculating;
            btnDeletePoint.Enabled = !calculating;
            btnMoveUp.Enabled = !calculating;
            btnMoveDown.Enabled = !calculating;
            cbDriver.Enabled = !calculating;
            dtpDate.Enabled = !calculating;
        }

        private async Task CalculateRouteAsync()
        {
            if (string.IsNullOrWhiteSpace(_settings.CompanyAddress))
            {
                MessageBox.Show(GetText("ConfigCompanyAddressFirst"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SwitchToPanel(panelSettings, btnMenuSettings);
                return;
            }

            if (_currentTripDeliveryPoints.Count == 0)
            {
                dgvRoutes.Rows.Clear();
                ResetStatsLabels();
                _calculatedSegments = null;
                return;
            }

            SetCalculatingState(true);

            try
            {
                string origin = _settings.CompanyAddress;
                var segments = new List<RouteSegment>();

                // Build segment pairs
                var addressList = new List<string> { origin };
                foreach (var pt in _currentTripDeliveryPoints)
                {
                    addressList.Add(pt.Address);
                }
                addressList.Add(origin);

                for (int i = 0; i < addressList.Count - 1; i++)
                {
                    string start = addressList[i];
                    string end = addressList[i + 1];

                    RouteSegment segment;
                    if (RouteCacheService.TryGet(start, end, out var cachedSegment))
                    {
                        segment = cachedSegment!;
                    }
                    else
                    {
                        segment = await GeocodingService.GetRouteSegmentAsync(start, end, _settings.GoogleMapsApiKey);
                        RouteCacheService.Add(segment);
                    }
                    segments.Add(segment);
                }

                // Render grid
                dgvRoutes.Rows.Clear();
                double totalDistance = 0;
                double totalDrivingTime = 0;
                double totalStopTime = 0;

                for (int i = 0; i < segments.Count; i++)
                {
                    var seg = segments[i];
                    string displayOrigin = i == 0 ? GetText("AddressCompany") : _currentTripDeliveryPoints[i - 1].CustomerName;
                    string displayDest = i == segments.Count - 1 ? GetText("AddressReturn") : _currentTripDeliveryPoints[i].CustomerName;

                    dgvRoutes.Rows.Add(displayOrigin, displayDest, seg.DistanceKm, FormatDuration(seg.DurationMinutes));
                    totalDistance += seg.DistanceKm;
                    totalDrivingTime += seg.DurationMinutes;
                }

                foreach (var pt in _currentTripDeliveryPoints)
                {
                    totalStopTime += pt.StopTimeMinutes;
                }

                double totalWorkTime = totalDrivingTime + totalStopTime;
                double avgSpeed = totalDrivingTime > 0 ? (totalDistance / (totalDrivingTime / 60.0)) : 0;

                _calculatedSegments = segments;

                // Update UI Labels
                lblStatDistanceValue.Text = GetText("UnitKilometer", Math.Round(totalDistance, 2));
                lblStatDrivingValue.Text = FormatDuration(totalDrivingTime);
                lblStatStopValue.Text = GetText("UnitMinute", totalStopTime);
                lblStatWorkValue.Text = FormatDuration(totalWorkTime);
                lblStatSpeedValue.Text = GetText("UnitSpeed", Math.Round(avgSpeed, 1));
            }
            catch (Exception ex)
            {
                MessageBox.Show(GetText("RouteCalcError", ex.Message), GetText("CalculationFailedTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                dgvRoutes.Rows.Clear();
                ResetStatsLabels();
                _calculatedSegments = null;
            }
            finally
            {
                SetCalculatingState(false);
            }
        }

        private string FormatDuration(double minutes)
        {
            int hrs = (int)(minutes / 60);
            int mins = (int)Math.Round(minutes % 60);
            if (mins >= 60)
            {
                hrs += 1;
                mins -= 60;
            }
            if (hrs > 0)
            {
                return GetText("UnitHourMinute", hrs, mins);
            }
            return GetText("UnitMinute", mins);
        }

        private void btnSaveTrip_Click(object sender, EventArgs e)
        {
            if (cbDriver.SelectedIndex < 0)
            {
                MessageBox.Show(GetText("SelectDriverFirst"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentTripDeliveryPoints.Count == 0)
            {
                MessageBox.Show(GetText("TripStopsEmpty"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_calculatedSegments == null || _calculatedSegments.Count != _currentTripDeliveryPoints.Count + 1)
            {
                MessageBox.Show(GetText("ReCalcBeforeSave"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string driverName = cbDriver.SelectedItem.ToString() ?? "";
            var driverObj = _drivers.FirstOrDefault(d => d.Name == driverName);
            if (driverObj == null)
            {
                MessageBox.Show(GetText("DriverNotFound"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime date = dtpDate.Value.Date;

            double totalDistance = _calculatedSegments.Sum(s => s.DistanceKm);
            double totalDrivingTime = _calculatedSegments.Sum(s => s.DurationMinutes);
            double totalStopTime = _currentTripDeliveryPoints.Sum(pt => pt.StopTimeMinutes);

            Trip tripToSave;
            if (_editingTripId.HasValue)
            {
                tripToSave = _trips.FirstOrDefault(t => t.Id == _editingTripId.Value) ?? new Trip();
            }
            else
            {
                // Check if driver already has trip on that day (double safeguard)
                var existing = _trips.FirstOrDefault(t => t.Date.Date == date && t.DriverId == driverObj.Id);
                if (existing != null)
                {
                    tripToSave = existing;
                }
                else
                {
                    tripToSave = new Trip();
                    _trips.Add(tripToSave);
                }
            }

            tripToSave.DriverId = driverObj.Id;
            tripToSave.DriverName = driverObj.Name;
            tripToSave.Date = date;
            tripToSave.DeliveryPoints = _currentTripDeliveryPoints.ToList();
            tripToSave.CompanyAddress = _settings.CompanyAddress;
            tripToSave.RouteSegments = _calculatedSegments.ToList();
            
            tripToSave.TotalDistanceKm = totalDistance;
            tripToSave.TotalDrivingTimeMinutes = totalDrivingTime;
            tripToSave.TotalStopTimeMinutes = totalStopTime;
            tripToSave.TotalWorkTimeMinutes = totalDrivingTime + totalStopTime;
            tripToSave.AverageSpeedKmh = totalDrivingTime > 0 ? (totalDistance / (totalDrivingTime / 60.0)) : 0;

            try
            {
                DataService.SaveTrips(_trips);
                MessageBox.Show(GetText("TripSavedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear state
                _editingTripId = null;
                _currentTripDeliveryPoints.Clear();
                _calculatedSegments = null;
                
                dgvPoints.Rows.Clear();
                dgvRoutes.Rows.Clear();
                ResetStatsLabels();

                // Go to history tab to view
                SwitchToPanel(panelHistory, btnMenuHistory);
                RefreshHistoryGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(GetText("TripSaveFailed", ex.Message), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region History & Excel Export Logic
        private void RefreshHistoryGrid()
        {
            dgvHistory.Rows.Clear();

            bool showAll = chkAllDates.Checked;
            DateTime filterDate = dtpHistoryQuery.Value.Date;

            var filteredTrips = _trips
                .Where(t => showAll || t.Date.Date == filterDate)
                .OrderByDescending(t => t.Date)
                .ToList();

            foreach (var trip in filteredTrips)
            {
                dgvHistory.Rows.Add(
                    trip.Date.ToString("yyyy-MM-dd"),
                    trip.DriverName,
                    trip.DeliveryPoints.Count,
                    Math.Round(trip.TotalDistanceKm, 2),
                    FormatDuration(trip.TotalWorkTimeMinutes),
                    Math.Round(trip.AverageSpeedKmh, 1)
                );
            }
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            RefreshHistoryGrid();
        }

        private void btnEditHistory_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show(GetText("SelectTripEdit"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = dgvHistory.SelectedRows[0].Index;
            bool showAll = chkAllDates.Checked;
            DateTime filterDate = dtpHistoryQuery.Value.Date;

            var filteredTrips = _trips
                .Where(t => showAll || t.Date.Date == filterDate)
                .OrderByDescending(t => t.Date)
                .ToList();

            if (idx >= 0 && idx < filteredTrips.Count)
            {
                var selectedTrip = filteredTrips[idx];

                // Load selected trip back to Edit tab
                _editingTripId = selectedTrip.Id;
                _currentTripDeliveryPoints = selectedTrip.DeliveryPoints.ToList();
                _calculatedSegments = selectedTrip.RouteSegments?.ToList() ?? new List<RouteSegment>();

                // Select matching driver
                cbDriver.SelectedIndex = cbDriver.FindStringExact(selectedTrip.DriverName);
                
                // Select date
                dtpDate.Value = selectedTrip.Date;

                // Load UI views
                RenderSegmentsAndStatsFromTrip(selectedTrip);

                // Switch panel
                SwitchToPanel(panelTripEntry, btnMenuTripEntry);
            }
        }

        private void btnDeleteHistory_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show(GetText("SelectTripEdit"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idx = dgvHistory.SelectedRows[0].Index;
            bool showAll = chkAllDates.Checked;
            DateTime filterDate = dtpHistoryQuery.Value.Date;

            var filteredTrips = _trips
                .Where(t => showAll || t.Date.Date == filterDate)
                .OrderByDescending(t => t.Date)
                .ToList();

            if (idx >= 0 && idx < filteredTrips.Count)
            {
                var targetTrip = filteredTrips[idx];
                var result = MessageBox.Show(GetText("ConfirmDeleteTrip", targetTrip.DriverName, targetTrip.Date.ToString("yyyy-MM-dd")), GetText("ConfirmTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    _trips.Remove(targetTrip);
                    DataService.SaveTrips(_trips);
                    RefreshHistoryGrid();
                    MessageBox.Show(GetText("TripDeletedSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            bool showAll = chkAllDates.Checked;
            DateTime filterDate = dtpHistoryQuery.Value.Date;

            var filteredTrips = _trips
                .Where(t => showAll || t.Date.Date == filterDate)
                .OrderByDescending(t => t.Date)
                .ToList();

            if (filteredTrips.Count == 0)
            {
                MessageBox.Show(GetText("NoTripDataExport"), GetText("WarningTitle"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                string desc = showAll ? GetText("AllHistoryDesc") : filterDate.ToString("yyyy-MM-dd");
                sfd.Filter = GetText("ExcelFileFilter");
                sfd.FileName = GetText("ExcelFileNameTemplate", desc);
                sfd.Title = GetText("ExcelSaveTitle");

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExcelExportService.ExportTrips(sfd.FileName, filteredTrips, desc);
                        MessageBox.Show(GetText("ExcelExportSuccess"), GetText("SuccessTitle"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(GetText("ExcelExportFailed", ex.Message), GetText("SaveFailedTitle"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion
    }
}
