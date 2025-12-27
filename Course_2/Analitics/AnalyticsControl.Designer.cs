using System.Windows.Forms.DataVisualization.Charting;

namespace Course_2.Analitics
{
    partial class AnalyticsControl
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl1;
        private TabPage tabPageOrders;
        private TabPage tabPageRevenue;
        private TabPage tabPageProducts;
        private TabPage tabPageSpares;

        private Chart chartOrders;
        private Chart chartRevenue;
        private Chart chartProducts;
        private Chart chartSpares;

        private Panel panelControls;
        private Label lblStart;
        private DateTimePicker dtpStartDate;
        private Label lblEnd;
        private DateTimePicker dtpEndDate;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private Button btnRefresh;
        private ComboBox cmbChartType;
        private Label label5;
        private Button btnExport;

        private Panel panelStatus;
        private Label lblRefreshStatus;
        private Label lblDataInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();
            ChartArea chartArea2 = new ChartArea();
            Legend legend2 = new Legend();
            Series series2 = new Series();
            ChartArea chartArea3 = new ChartArea();
            Legend legend3 = new Legend();
            Series series3 = new Series();
            ChartArea chartArea4 = new ChartArea();
            Legend legend4 = new Legend();
            Series series4 = new Series();

            tabControl1 = new TabControl();
            tabPageOrders = new TabPage();
            chartOrders = new Chart();
            tabPageRevenue = new TabPage();
            chartRevenue = new Chart();
            tabPageProducts = new TabPage();
            chartProducts = new Chart();
            tabPageSpares = new TabPage();
            chartSpares = new Chart();

            panelControls = new Panel();
            lblStart = new Label();
            dtpStartDate = new DateTimePicker();
            lblEnd = new Label();
            dtpEndDate = new DateTimePicker();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            btnRefresh = new Button();
            label5 = new Label();
            cmbChartType = new ComboBox();
            btnExport = new Button();

            panelStatus = new Panel();
            lblDataInfo = new Label();
            lblRefreshStatus = new Label();

            tabControl1.SuspendLayout();
            tabPageOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartOrders).BeginInit();
            tabPageRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartRevenue).BeginInit();
            tabPageProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartProducts).BeginInit();
            tabPageSpares.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSpares).BeginInit();
            panelControls.SuspendLayout();
            panelStatus.SuspendLayout();
            SuspendLayout();
            // 
            // panelControls
            // 
            panelControls.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelControls.BackColor = SystemColors.Control;
            panelControls.BorderStyle = BorderStyle.FixedSingle;
            panelControls.Location = new Point(0, 0);
            panelControls.Margin = new Padding(3, 4, 3, 4);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(1371, 48); 
            panelControls.TabIndex = 0;
            // lblStart
            lblStart.AutoSize = true;
            lblStart.Location = new Point((panelControls.Width / 2) - 220, 14);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(20, 20);
            lblStart.TabIndex = 0;
            lblStart.Text = "С:";
            // dtpStartDate
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point((panelControls.Width / 2) - 190, 9);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(120, 27);
            dtpStartDate.TabIndex = 1;
            // lblEnd
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point((panelControls.Width / 2) - 60, 14);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(24, 20);
            lblEnd.TabIndex = 2;
            lblEnd.Text = "По:";
            // dtpEndDate
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point((panelControls.Width / 2) - 30, 9);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(120, 27);
            dtpEndDate.TabIndex = 3;
            // btnApplyFilter
            btnApplyFilter.BackColor = Color.MediumSlateBlue;
            btnApplyFilter.ForeColor = SystemColors.ButtonFace;
            btnApplyFilter.Location = new Point((panelControls.Width / 2) + 110, 6);
            btnApplyFilter.Margin = new Padding(3, 4, 3, 4);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(90, 34);
            btnApplyFilter.TabIndex = 4;
            btnApplyFilter.Text = "Применить";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // btnResetFilter
            btnResetFilter.BackColor = Color.MediumSlateBlue;
            btnResetFilter.ForeColor = SystemColors.ButtonFace;
            btnResetFilter.Location = new Point((panelControls.Width / 2) + 206, 6);
            btnResetFilter.Margin = new Padding(3, 4, 3, 4);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(90, 34);
            btnResetFilter.TabIndex = 5;
            btnResetFilter.Text = "Сбросить";
            btnResetFilter.UseVisualStyleBackColor = false;
            btnResetFilter.Click += btnResetFilter_Click;
            // btnRefresh
            btnRefresh.BackColor = Color.MediumSlateBlue;
            btnRefresh.ForeColor = SystemColors.ButtonFace;
            btnRefresh.Location = new Point((panelControls.Width / 2) + 302, 6);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 34);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // label5 
            label5.AutoSize = true;
            label5.Location = new Point(980, 14);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 7;
            label5.Text = "Тип графика:";
            // cmbChartType
            cmbChartType.BackColor = Color.MediumSlateBlue;
            cmbChartType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChartType.ForeColor = SystemColors.ButtonHighlight;
            cmbChartType.FormattingEnabled = true;
            cmbChartType.Location = new Point(1085, 9);
            cmbChartType.Margin = new Padding(3, 4, 3, 4);
            cmbChartType.Name = "cmbChartType";
            cmbChartType.Size = new Size(137, 28);
            cmbChartType.TabIndex = 8;
            cmbChartType.SelectedIndexChanged += cmbChartType_SelectedIndexChanged;
            // btnExport
            btnExport.BackColor = Color.MediumSlateBlue;
            btnExport.ForeColor = SystemColors.ButtonFace;
            btnExport.Location = new Point(1230, 6);
            btnExport.Margin = new Padding(3, 4, 3, 4);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(91, 34);
            btnExport.TabIndex = 9;
            btnExport.Text = "Экспорт";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
         
            panelControls.Controls.Add(lblStart);
            panelControls.Controls.Add(dtpStartDate);
            panelControls.Controls.Add(lblEnd);
            panelControls.Controls.Add(dtpEndDate);
            panelControls.Controls.Add(btnApplyFilter);
            panelControls.Controls.Add(btnResetFilter);
            panelControls.Controls.Add(btnRefresh);
            panelControls.Controls.Add(label5);
            panelControls.Controls.Add(cmbChartType);
            panelControls.Controls.Add(btnExport);
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPageOrders);
            tabControl1.Controls.Add(tabPageRevenue);
            tabControl1.Controls.Add(tabPageProducts);
            tabControl1.Controls.Add(tabPageSpares);
            tabControl1.Location = new Point(0, 52); 
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1371, 700);
            tabControl1.TabIndex = 1;
            // 
            // tabPageOrders
            // 
            tabPageOrders.Controls.Add(chartOrders);
            tabPageOrders.Location = new Point(4, 29);
            tabPageOrders.Margin = new Padding(3, 4, 3, 4);
            tabPageOrders.Name = "tabPageOrders";
            tabPageOrders.Padding = new Padding(3, 4, 3, 4);
            tabPageOrders.Size = new Size(1363, 667);
            tabPageOrders.TabIndex = 0;
            tabPageOrders.Text = "Заказы";
            tabPageOrders.UseVisualStyleBackColor = true;
            // chartOrders
            chartArea1.Name = "ChartArea1";
            chartOrders.ChartAreas.Add(chartArea1);
            chartOrders.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartOrders.Legends.Add(legend1);
            chartOrders.Location = new Point(3, 4);
            chartOrders.Margin = new Padding(3, 4, 3, 4);
            chartOrders.Name = "chartOrders";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartOrders.Series.Add(series1);
            chartOrders.Size = new Size(1357, 659);
            chartOrders.TabIndex = 0;
            chartOrders.Text = "chart1";
            // 
            // tabPageRevenue
            // 
            tabPageRevenue.Controls.Add(chartRevenue);
            tabPageRevenue.Location = new Point(4, 29);
            tabPageRevenue.Margin = new Padding(3, 4, 3, 4);
            tabPageRevenue.Name = "tabPageRevenue";
            tabPageRevenue.Padding = new Padding(3, 4, 3, 4);
            tabPageRevenue.Size = new Size(1363, 667);
            tabPageRevenue.TabIndex = 1;
            tabPageRevenue.Text = "Выручка";
            tabPageRevenue.UseVisualStyleBackColor = true;
            // chartRevenue
            chartArea2.Name = "ChartArea1";
            chartRevenue.ChartAreas.Add(chartArea2);
            chartRevenue.Dock = DockStyle.Fill;
            legend2.Name = "Legend1";
            chartRevenue.Legends.Add(legend2);
            chartRevenue.Location = new Point(3, 4);
            chartRevenue.Margin = new Padding(3, 4, 3, 4);
            chartRevenue.Name = "chartRevenue";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartRevenue.Series.Add(series2);
            chartRevenue.Size = new Size(1357, 659);
            chartRevenue.TabIndex = 0;
            chartRevenue.Text = "chart2";
            // 
            // tabPageProducts
            // 
            tabPageProducts.Controls.Add(chartProducts);
            tabPageProducts.Location = new Point(4, 29);
            tabPageProducts.Margin = new Padding(3, 4, 3, 4);
            tabPageProducts.Name = "tabPageProducts";
            tabPageProducts.Size = new Size(1363, 667);
            tabPageProducts.TabIndex = 2;
            tabPageProducts.Text = "Товары";
            tabPageProducts.UseVisualStyleBackColor = true;
            // chartProducts
            chartArea3.Name = "ChartArea1";
            chartProducts.ChartAreas.Add(chartArea3);
            chartProducts.Dock = DockStyle.Fill;
            legend3.Name = "Legend1";
            chartProducts.Legends.Add(legend3);
            chartProducts.Location = new Point(0, 0);
            chartProducts.Margin = new Padding(3, 4, 3, 4);
            chartProducts.Name = "chartProducts";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartProducts.Series.Add(series3);
            chartProducts.Size = new Size(1363, 667);
            chartProducts.TabIndex = 0;
            chartProducts.Text = "chart3";
            // 
            // tabPageSpares
            // 
            tabPageSpares.Controls.Add(chartSpares);
            tabPageSpares.Location = new Point(4, 29);
            tabPageSpares.Margin = new Padding(3, 4, 3, 4);
            tabPageSpares.Name = "tabPageSpares";
            tabPageSpares.Size = new Size(1363, 667);
            tabPageSpares.TabIndex = 3;
            tabPageSpares.Text = "Запчасти";
            tabPageSpares.UseVisualStyleBackColor = true;
            // chartSpares
            chartArea4.Name = "ChartArea1";
            chartSpares.ChartAreas.Add(chartArea4);
            chartSpares.Dock = DockStyle.Fill;
            legend4.Name = "Legend1";
            chartSpares.Legends.Add(legend4);
            chartSpares.Location = new Point(0, 0);
            chartSpares.Margin = new Padding(3, 4, 3, 4);
            chartSpares.Name = "chartSpares";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartSpares.Series.Add(series4);
            chartSpares.Size = new Size(1363, 667);
            chartSpares.TabIndex = 0;
            chartSpares.Text = "chart4";
            // 
            // panelStatus
            // 
            panelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelStatus.BackColor = SystemColors.ControlDark;
            panelStatus.Controls.Add(lblDataInfo);
            panelStatus.Controls.Add(lblRefreshStatus);
            panelStatus.ForeColor = SystemColors.ControlText;
            panelStatus.Location = new Point(0, 760);
            panelStatus.Margin = new Padding(3, 4, 3, 4);
            panelStatus.Name = "panelStatus";
            panelStatus.Size = new Size(1371, 40);
            panelStatus.TabIndex = 2;

            // lblDataInfo
            lblDataInfo.AutoSize = true;
            lblDataInfo.Font = new Font("Segoe UI", 9F);
            lblDataInfo.Location = new Point(11, 11);
            lblDataInfo.Name = "lblDataInfo";
            lblDataInfo.Size = new Size(165, 20);
            lblDataInfo.TabIndex = 0;
            lblDataInfo.Text = "Данные не загружены";

            // lblRefreshStatus
            lblRefreshStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRefreshStatus.AutoSize = true;
            lblRefreshStatus.Font = new Font("Segoe UI", 9F);
            lblRefreshStatus.Location = new Point(1143, 11);
            lblRefreshStatus.Name = "lblRefreshStatus";
            lblRefreshStatus.Size = new Size(215, 20);
            lblRefreshStatus.TabIndex = 1;
            lblRefreshStatus.Text = "Автообновление: выключено";
            // 
            // AnalyticsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelStatus);
            Controls.Add(tabControl1);
            Controls.Add(panelControls);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AnalyticsControl";
            Size = new Size(1371, 800);
            Load += AnalyticsControl_Load;

            tabControl1.ResumeLayout(false);
            tabPageOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartOrders).EndInit();
            tabPageRevenue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartRevenue).EndInit();
            tabPageProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartProducts).EndInit();
            tabPageSpares.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartSpares).EndInit();
            panelControls.ResumeLayout(false);
            panelControls.PerformLayout();
            panelStatus.ResumeLayout(false);
            panelStatus.PerformLayout();
            ResumeLayout(false);
        }
    }
}
