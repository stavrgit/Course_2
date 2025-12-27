using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.EntityFrameworkCore;
using Course_2.Data; 
using Course_2.Models;

namespace Course_2.Analitics
{
    public partial class AnalyticsControl : UserControl
    {
        private bool _isDisposed;
        private CancellationTokenSource? _cts;
        private readonly SemaphoreSlim _loadLock = new SemaphoreSlim(1, 1);

        private readonly DateTime defaultStart = new DateTime(2024, 1, 15);

        public AnalyticsControl()
        {
            InitializeComponent();
            if (dtpStartDate != null)
            {
                dtpStartDate.Value = defaultStart;
                dtpStartDate.MinDate = new DateTime(2000, 1, 1);
                dtpStartDate.MaxDate = DateTime.Today;
                dtpStartDate.ValueChanged += async (s, e) => await LoadChartDataAsync();
            }

            if (dtpEndDate != null)
            {
                dtpEndDate.Value = DateTime.Today;
                dtpEndDate.MinDate = defaultStart;
                dtpEndDate.MaxDate = DateTime.Today;
                dtpEndDate.ValueChanged += async (s, e) => await LoadChartDataAsync();
            }
            InitializeCharts();
            ApplyRoundedButtons();
            _ = LoadChartDataAsync();
            this.Disposed += AnalyticsControl_Disposed;
        }

        private void AnalyticsControl_Disposed(object? sender, EventArgs e)
        {
            if (_isDisposed) return;
            _isDisposed = true;
            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _loadLock?.Dispose();
            }
            catch { }
        }

        private void InitializeCharts()
        {
            ConfigureChart(chartOrders, "Количество заказов по дням", "Дата", "Количество заказов", SeriesChartType.Column);
            ConfigureChart(chartRevenue, "Выручка по дням", "Дата", "Сумма (руб)", SeriesChartType.Line);
            ConfigureChart(chartProducts, "Популярность товаров", "Товар", "Количество продаж", SeriesChartType.Pie);
            ConfigureChart(chartSpares, "Расход запчастей", "Запчасть", "Количество", SeriesChartType.Bar);

            SetChartStyle(chartOrders, Color.SteelBlue);
            SetChartStyle(chartRevenue, Color.ForestGreen);
            SetChartStyle(chartProducts, Color.Orange);
            SetChartStyle(chartSpares, Color.Tomato);

            if (chartOrders.ChartAreas.Count > 0)
                chartOrders.ChartAreas[0].AxisX.LabelStyle.Format = "dd.MM";
            if (chartRevenue.ChartAreas.Count > 0)
                chartRevenue.ChartAreas[0].AxisX.LabelStyle.Format = "dd.MM";
        }

        private void ConfigureChart(Chart chart, string title, string xAxisTitle, string yAxisTitle, SeriesChartType chartType)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();

            chart.ChartAreas.Add(new ChartArea());

            var chartTitle = new Title
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            chart.Titles.Add(chartTitle);

            chart.ChartAreas[0].AxisX.Title = xAxisTitle;
            chart.ChartAreas[0].AxisY.Title = yAxisTitle;
            chart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            chart.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 8);

            var series = new Series
            {
                Name = "Data",
                ChartType = chartType,
                IsValueShownAsLabel = true,
                LabelFormat = "N0",
                Font = new Font("Segoe UI", 8),
                BorderWidth = 2
            };

            chart.Series.Add(series);

            var legend = new Legend
            {
                Docking = Docking.Bottom,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.Transparent
            };
            chart.Legends.Add(legend);
        }

        private void SetChartStyle(Chart chart, Color seriesColor)
        {
            if (chart.Series.Count > 0)
            {
                chart.Series[0].Color = seriesColor;
                chart.Series[0].BackSecondaryColor = Color.LightGray;
                chart.Series[0].BackGradientStyle = GradientStyle.DiagonalRight;

                if (chart.Series[0].ChartType == SeriesChartType.Pie)
                {
                    chart.Series[0].Palette = ChartColorPalette.Pastel;
                }
            }

            chart.ChartAreas[0].BackColor = Color.White;
            chart.ChartAreas[0].ShadowColor = Color.Gray;
            chart.ChartAreas[0].ShadowOffset = 2;
        }

        public async Task LoadChartDataAsync()
        {
            if (_isDisposed) return;

            if (!await _loadLock.WaitAsync(0)) return;

            try
            {
                _cts?.Cancel();
                _cts?.Dispose();
                _cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                var token = _cts.Token;

                Cursor = Cursors.WaitCursor;

                var startDate = dtpStartDate != null ? dtpStartDate.Value.Date : defaultStart;
                var endDate = dtpEndDate != null ? dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1) : DateTime.Today.AddDays(1).AddSeconds(-1);

                using var db = new Service_center();
                var ordersByDay = await db.Orders
                    .Where(o => o.HireDate != null &&
                                o.HireDate.Value.ToDateTime(TimeOnly.MinValue) >= startDate &&
                                o.HireDate.Value.ToDateTime(TimeOnly.MinValue) <= endDate)
                    .GroupBy(o => o.HireDate)
                    .Select(g => new { Date = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Date)
                    .ToListAsync(token);
                var revenueByDay = await db.Orders
                    .Where(o => o.HireDate != null &&
                                o.HireDate.Value.ToDateTime(TimeOnly.MinValue) >= startDate &&
                                o.HireDate.Value.ToDateTime(TimeOnly.MinValue) <= endDate &&
                                o.RepairCost != null)
                    .GroupBy(o => o.HireDate)
                    .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.RepairCost) })
                    .OrderBy(x => x.Date)
                    .ToListAsync(token);
                var productPopularity = await db.ProductOrders
                    .Where(po => po.IdOrdersNavigation != null &&
                                 po.IdOrdersNavigation.HireDate != null &&
                                 po.IdOrdersNavigation.HireDate.Value.ToDateTime(TimeOnly.MinValue) >= startDate &&
                                 po.IdOrdersNavigation.HireDate.Value.ToDateTime(TimeOnly.MinValue) <= endDate)
                    .GroupBy(po => po.IdProductNavigation != null ? po.IdProductNavigation.Name : "Неизвестно")
                    .Select(g => new { Product = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync(token);
                var spareUsage = await db.SpareOrders
                    .Where(so => so.IdOrdersNavigation != null &&
                                 so.IdOrdersNavigation.HireDate != null &&
                                 so.IdOrdersNavigation.HireDate.Value.ToDateTime(TimeOnly.MinValue) >= startDate &&
                                 so.IdOrdersNavigation.HireDate.Value.ToDateTime(TimeOnly.MinValue) <= endDate)
                    .GroupBy(so => so.IdSpareNavigation != null ? so.IdSpareNavigation.Name : "Неизвестно")
                    .Select(g => new { Spare = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .Take(10)
                    .ToListAsync(token);

                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (_isDisposed) return;

                        UpdateChart(chartOrders, ordersByDay.Select(x => new ChartData { Label = x.Date?.ToString("dd.MM.yyyy") ?? "Не указана", Value = (double)x.Count }).ToList(), "Заказы");
                        UpdateChart(chartRevenue, revenueByDay.Select(x => new ChartData { Label = x.Date?.ToString("dd.MM.yyyy") ?? "Не указана", Value = (double)(x.Revenue ?? 0) }).ToList(), "Выручка, руб");
                        UpdateChart(chartProducts, productPopularity.Select(x => new ChartData { Label = x.Product ?? "Неизвестно", Value = (double)x.Count }).ToList(), "Продажи");
                        UpdateChart(chartSpares, spareUsage.Select(x => new ChartData { Label = x.Spare ?? "Неизвестно", Value = (double)x.Count }).ToList(), "Использования");

                        if (chartOrders.ChartAreas.Count > 0)
                        {
                            var area = chartOrders.ChartAreas[0];
                            area.AxisX.Minimum = startDate.ToOADate();
                            area.AxisX.Maximum = endDate.ToOADate();
                            area.AxisX.LabelStyle.Format = "dd.MM";
                            area.AxisX.Interval = 1;
                        }

                        if (chartRevenue.ChartAreas.Count > 0)
                        {
                            var area = chartRevenue.ChartAreas[0];
                            area.AxisX.Minimum = startDate.ToOADate();
                            area.AxisX.Maximum = endDate.ToOADate();
                            area.AxisX.LabelStyle.Format = "dd.MM";
                            area.AxisX.Interval = 1;
                        }

                        lblDataInfo.Text = $"Данные загружены: {DateTime.Now:HH:mm:ss}";
                    }));
                }
            }
            catch (OperationCanceledException) {  }
            catch (Exception ex)
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
            }
            finally
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action(() => Cursor = Cursors.Default));
                }
                _loadLock.Release();
            }
        }

        private void UpdateChart(Chart chart, List<ChartData> data, string seriesName)
        {
            if (chart.Series.Count == 0)
            {
                chart.Series.Add(new Series("Data") { ChartType = SeriesChartType.Column });
            }

            var series = chart.Series[0];
            series.Points.Clear();
            series.Name = seriesName;
            series.LegendText = seriesName;

            if (data == null || data.Count == 0)
            {
                int idx = series.Points.AddY(0);
                var p = series.Points[idx];
                p.Label = "Нет данных";
                p.AxisLabel = "";
                return;
            }

            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                int idx = series.Points.AddY(item.Value);
                var point = series.Points[idx];

                point.AxisLabel = item.Label;
                point.Label = item.Value.ToString("N0");
                point.ToolTip = $"{item.Label}: {item.Value:N0}";
                point.LegendText = item.Label;

                if (series.ChartType == SeriesChartType.Pie)
                {
                    point.Label = "#PERCENT{P1}";
                    point.LegendText = $"{item.Label}: {item.Value:N0}";
                }
            }

            if (chart.Legends.Count == 0)
                chart.Legends.Add(new Legend { Docking = Docking.Bottom, Alignment = StringAlignment.Center });

            chart.Legends[0].IsTextAutoFit = true;
            chart.ChartAreas[0].RecalculateAxesScale();
            chart.Invalidate();
        }

        private async void btnApplyFilter_Click(object sender, EventArgs e)
        {
            await LoadChartDataAsync();
        }

        private async void btnResetFilter_Click(object sender, EventArgs e)
        {
            if (dtpStartDate != null) dtpStartDate.Value = defaultStart;
            if (dtpEndDate != null) dtpEndDate.Value = DateTime.Today;
            await LoadChartDataAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadChartDataAsync();
        }

        private void cmbChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var chartType = cmbChartType.SelectedIndex switch
            {
                0 => SeriesChartType.Column,
                1 => SeriesChartType.Line,
                2 => SeriesChartType.Pie,
                3 => SeriesChartType.Bar,
                _ => SeriesChartType.Column
            };

            foreach (var ch in new[] { chartOrders, chartRevenue, chartProducts, chartSpares })
            {
                if (ch.Series.Count > 0) ch.Series[0].ChartType = chartType;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|BMP Image|*.bmp";
            saveDialog.FileName = $"Analytics_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var selectedChart = GetSelectedChart();
                    selectedChart.SaveImage(saveDialog.FileName, GetImageFormat(saveDialog.FileName));
                    MessageBox.Show("График успешно сохранен!", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Chart GetSelectedChart()
        {
            if (tabControl1.SelectedTab == tabPageOrders) return chartOrders;
            if (tabControl1.SelectedTab == tabPageRevenue) return chartRevenue;
            if (tabControl1.SelectedTab == tabPageProducts) return chartProducts;
            return chartSpares;
        }

        private ChartImageFormat GetImageFormat(string fileName)
        {
            return Path.GetExtension(fileName).ToLower() switch
            {
                ".jpg" or ".jpeg" => ChartImageFormat.Jpeg,
                ".bmp" => ChartImageFormat.Bmp,
                ".emf" => ChartImageFormat.Emf,
                _ => ChartImageFormat.Png
            };
        }

        private void Chart_MouseClick(object sender, MouseEventArgs e)
        {
            var chart = sender as Chart;
            if (chart == null) return;
            var result = chart.HitTest(e.X, e.Y);
            if (result.ChartElementType == ChartElementType.DataPoint)
            {
                var ser = chart.Series[result.Series.Name];
                int ptIndex = result.PointIndex;
                var pt = ser.Points[ptIndex];
                string label = pt.AxisLabel ?? ser.LegendText ?? ser.Name;
                string value = pt.YValues.Length > 0 ? pt.YValues[0].ToString() : "";
                MessageBox.Show($"{label}: {value}", "Детализация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void RoundButton(Button btn)
        {
            if (btn == null) return;
            int radius = 12;
            var path = new GraphicsPath();
            int d = radius * 2;
            path.StartFigure();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddLine(radius, 0, btn.Width - radius, 0);
            path.AddArc(btn.Width - d, 0, d, d, 270, 90);
            path.AddLine(btn.Width, radius, btn.Width, btn.Height - radius);
            path.AddArc(btn.Width - d, btn.Height - d, d, d, 0, 90);
            path.AddLine(btn.Width - radius, btn.Height, radius, btn.Height);
            path.AddArc(0, btn.Height - d, d, d, 90, 90);
            path.CloseFigure();
            btn.Region?.Dispose();
            btn.Region = new Region(path);
        }

        private void ApplyRoundedButtons()
        {
            var buttons = new Button[] { btnApplyFilter, btnResetFilter, btnRefresh, btnExport };
            foreach (var btn in buttons)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                RoundButton(btn);
                btn.SizeChanged += (s, e) =>
                {
                    var b = s as Button;
                    if (b == null) return;
                    b.Region?.Dispose();
                    RoundButton(b);
                };
            }
        }

        private void AnalyticsControl_Load(object sender, EventArgs e)
        {
            lblRefreshStatus.Text = "Автообновление: выключено";
            lblRefreshStatus.ForeColor = Color.Red;
            lblDataInfo.Text = "Данные не загружены";
        }

        private class ChartData
        {
            public string Label { get; set; } = "";
            public double Value { get; set; }
        }
    }
}
