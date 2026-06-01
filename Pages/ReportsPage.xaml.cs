using GORTEN.Database;
using Microsoft.Win32;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using PdfSharp.Charting;
using PdfSharp.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace GORTEN.Pages
{
    public partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            InitializeComponent();
            dpDateFrom.SelectedDate = new DateTime(DateTime.Now.Year, 1, 1);
            dpDateTo.SelectedDate = DateTime.Now;
            GenerateReport();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            GenerateReport();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            try
            {
                DateTime? dateFrom = dpDateFrom.SelectedDate;
                DateTime? dateTo = dpDateTo.SelectedDate;

                SqlParameter[] GetParameters()
                {
                    if (dateFrom.HasValue && dateTo.HasValue)
                    {
                        return new SqlParameter[]
                        {
                            new SqlParameter("@DateFrom", dateFrom.Value),
                            new SqlParameter("@DateTo", dateTo.Value)
                        };
                    }
                    return null;
                }

                // Статистика по статусам
                string statsQuery = @"SELECT Status, COUNT(*) as Count, 
                                     ISNULL(SUM(Amount), 0) as TotalAmount 
                                     FROM Contracts 
                                     WHERE 1=1";
                if (dateFrom.HasValue && dateTo.HasValue)
                    statsQuery += " AND ConclusionDate BETWEEN @DateFrom AND @DateTo";
                statsQuery += " GROUP BY Status";

                DataTable dtStats = DatabaseHelper.ExecuteQuery(statsQuery, GetParameters());

                int wonCount = 0, lostCount = 0;
                decimal totalAmount = 0;
                foreach (DataRow row in dtStats.Rows)
                {
                    if (row["Status"].ToString() == "Выигран")
                    {
                        wonCount = Convert.ToInt32(row["Count"]);
                        totalAmount = row["TotalAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["TotalAmount"]);
                    }
                    else if (row["Status"].ToString() == "Проигран")
                    {
                        lostCount = Convert.ToInt32(row["Count"]);
                    }
                }

                lblWonCount.Text = wonCount.ToString();
                lblLostCount.Text = lostCount.ToString();
                lblTotalAmount.Text = $"{totalAmount:N2} руб.";

                int totalContracts = wonCount + lostCount;
                double winRate = totalContracts > 0 ? (double)wonCount / totalContracts * 100 : 0;
                lblWinRate.Text = $"{winRate:F1}%";

                decimal avgAmount = wonCount > 0 ? totalAmount / wonCount : 0;
                lblAvgAmount.Text = $"{avgAmount:N2} руб.";

                // Данные для графика по месяцам
                string monthlyQuery = @"SELECT 
                                        FORMAT(ConclusionDate, 'yyyy-MM') as Month,
                                        SUM(Amount) as Amount
                                        FROM Contracts
                                        WHERE Status = 'Выигран'";
                if (dateFrom.HasValue && dateTo.HasValue)
                    monthlyQuery += " AND ConclusionDate BETWEEN @DateFrom AND @DateTo";
                monthlyQuery += " GROUP BY FORMAT(ConclusionDate, 'yyyy-MM') ORDER BY Month";

                DataTable dtMonthly = DatabaseHelper.ExecuteQuery(monthlyQuery, GetParameters());

                var plotModel = new PlotModel
                {
                    Title = "Сумма выигранных контрактов",
                    TitleColor = OxyColors.White,
                    Background = OxyColors.Transparent,
                    TextColor = OxyColors.White
                };
                plotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Сумма (руб)", TitleColor = OxyColors.White, TextColor = OxyColors.White });
                var categoryAxis = new CategoryAxis { Position = AxisPosition.Bottom, Title = "Месяц", TitleColor = OxyColors.White, TextColor = OxyColors.White };
                plotModel.Axes.Add(categoryAxis);

                var series = new LineSeries { Color = OxyColors.LightGreen, MarkerType = MarkerType.Circle, MarkerSize = 4 };
                foreach (DataRow row in dtMonthly.Rows)
                {
                    series.Points.Add(new DataPoint(series.Points.Count, Convert.ToDouble(row["Amount"])));
                    categoryAxis.Labels.Add(row["Month"].ToString());
                }

                if (series.Points.Count > 0)
                    plotModel.Series.Add(series);
                MonthlyPlot.Model = plotModel;

                // Круговая диаграмма побед/поражений
                var pieModel = new PlotModel { Title = "Соотношение", TitleColor = OxyColors.White, Background = OxyColors.Transparent };
                var pieSeries = new PieSeries { InsideLabelPosition = 0.5, StrokeThickness = 0, TextColor = OxyColors.White };
                if (wonCount > 0)
                    pieSeries.Slices.Add(new PieSlice($"Выиграно ({wonCount})", wonCount) { Fill = OxyColors.LightGreen });
                if (lostCount > 0)
                    pieSeries.Slices.Add(new PieSlice($"Проиграно ({lostCount})", lostCount) { Fill = OxyColors.Red });
                if (pieSeries.Slices.Count > 0)
                    pieModel.Series.Add(pieSeries);
                WinLossPieChart.Model = pieModel;

                // Статусы исполнения
                string executionQuery = @"SELECT 
                                          ExecutionStatus,
                                          COUNT(*) as Count,
                                          SUM(Amount) as TotalAmount
                                          FROM Contracts
                                          WHERE Status = 'Выигран' AND ExecutionStatus IS NOT NULL";
                if (dateFrom.HasValue && dateTo.HasValue)
                    executionQuery += " AND ConclusionDate BETWEEN @DateFrom AND @DateTo";
                executionQuery += " GROUP BY ExecutionStatus";

                DataTable dtExecution = DatabaseHelper.ExecuteQuery(executionQuery, GetParameters());

                var execModel = new PlotModel { Title = "Статусы исполнения", TitleColor = OxyColors.White, Background = OxyColors.Transparent };
                var execPieSeries = new PieSeries { InsideLabelPosition = 0.5, StrokeThickness = 0, TextColor = OxyColors.White };
                foreach (DataRow row in dtExecution.Rows)
                {
                    string status = row["ExecutionStatus"].ToString();
                    int count = Convert.ToInt32(row["Count"]);
                    OxyColor color = status == "В работе" ? OxyColors.LightBlue :
                                     status == "Завершен" ? OxyColors.LightGreen : OxyColors.Red;
                    execPieSeries.Slices.Add(new PieSlice($"{status} ({count})", count) { Fill = color });
                }
                if (execPieSeries.Slices.Count > 0)
                    execModel.Series.Add(execPieSeries);
                ExecutionChart.Model = execModel;

                // Топ заказчиков
                string topCustomersQuery = @"SELECT TOP 5
                                             cust.Name as CustomerName,
                                             COUNT(*) as ContractsCount,
                                             ISNULL(SUM(c.Amount), 0) as TotalAmount
                                             FROM Contracts c
                                             LEFT JOIN Customers cust ON c.CustomerId = cust.Id
                                             WHERE c.Status = 'Выигран'";
                if (dateFrom.HasValue && dateTo.HasValue)
                    topCustomersQuery += " AND c.ConclusionDate BETWEEN @DateFrom AND @DateTo";
                topCustomersQuery += " GROUP BY cust.Name ORDER BY SUM(c.Amount) DESC";

                DataTable dtTopCustomers = DatabaseHelper.ExecuteQuery(topCustomersQuery, GetParameters());
                dgTopCustomers.ItemsSource = dtTopCustomers.DefaultView;

                lblStatus.Text = $"✅ Отчет сформирован за период: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Ошибка при формировании отчета";
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel файлы|*.xlsx",
                    FileName = $"GORTEN_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var wsMain = package.Workbook.Worksheets.Add("Основные показатели");
                        wsMain.Cells[1, 1].Value = "Показатель";
                        wsMain.Cells[1, 2].Value = "Значение";
                        wsMain.Cells[2, 1].Value = "Выиграно контрактов";
                        wsMain.Cells[2, 2].Value = lblWonCount.Text;
                        wsMain.Cells[3, 1].Value = "Проиграно контрактов";
                        wsMain.Cells[3, 2].Value = lblLostCount.Text;
                        wsMain.Cells[4, 1].Value = "Общая сумма выигранных";
                        wsMain.Cells[4, 2].Value = lblTotalAmount.Text;
                        wsMain.Cells[5, 1].Value = "Процент побед";
                        wsMain.Cells[5, 2].Value = lblWinRate.Text;
                        wsMain.Cells[6, 1].Value = "Средняя сумма выигранного контракта";
                        wsMain.Cells[6, 2].Value = lblAvgAmount.Text;
                        wsMain.Cells[8, 1].Value = "Период отчета";
                        wsMain.Cells[8, 2].Value = $"{dpDateFrom.SelectedDate:dd.MM.yyyy} - {dpDateTo.SelectedDate:dd.MM.yyyy}";
                        wsMain.Cells[9, 1].Value = "Дата формирования";
                        wsMain.Cells[9, 2].Value = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                        wsMain.Cells[1, 1, 9, 2].AutoFitColumns();

                        var wsCustomers = package.Workbook.Worksheets.Add("Топ заказчиков");
                        wsCustomers.Cells[1, 1].Value = "Заказчик";
                        wsCustomers.Cells[1, 2].Value = "Контрактов";
                        wsCustomers.Cells[1, 3].Value = "Сумма, руб";
                        int row = 2;
                        if (dgTopCustomers.ItemsSource is DataView customersView)
                        {
                            foreach (DataRowView dataRow in customersView)
                            {
                                wsCustomers.Cells[row, 1].Value = dataRow["CustomerName"]?.ToString() ?? "—";
                                wsCustomers.Cells[row, 2].Value = Convert.ToInt32(dataRow["ContractsCount"]);
                                wsCustomers.Cells[row, 3].Value = Convert.ToDecimal(dataRow["TotalAmount"]);
                                row++;
                            }
                        }
                        wsCustomers.Cells[1, 1, row - 1, 3].AutoFitColumns();

                        package.SaveAs(new FileInfo(saveDialog.FileName));
                    }
                    MessageBox.Show("Отчет успешно экспортирован в Excel", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    lblStatus.Text = "📎 Отчет экспортирован в Excel";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                lblStatus.Text = "❌ Ошибка экспорта в Excel";
            }
        }

        /// <summary>
        /// Экспорт отчета в PDF-файл
        /// </summary>
        private void BtnExportPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Диалог выбора места сохранения файла
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "PDF файлы|*.pdf",
                    FileName = $"GORTEN_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    using (var doc = new PdfSharp.Pdf.PdfDocument())
                    {
                        var page = doc.AddPage();
                        var gfx = PdfSharp.Drawing.XGraphics.FromPdfPage(page);

                        // Настройка шрифтов
                        var titleFont = new PdfSharp.Drawing.XFont("Segoe UI", 16, PdfSharp.Drawing.XFontStyle.Bold);
                        var headerFont = new PdfSharp.Drawing.XFont("Segoe UI", 12, PdfSharp.Drawing.XFontStyle.Bold);
                        var normalFont = new PdfSharp.Drawing.XFont("Segoe UI", 10);
                        var brush = PdfSharp.Drawing.XBrushes.Black;

                        double y = 50;      // Вертикальный отступ
                        double leftMargin = 50; // Левый отступ

                        // Заголовок отчета
                        gfx.DrawString("GORTEN - Отчет", titleFont, brush, leftMargin, y);
                        y += 30;

                        // Период отчета
                        gfx.DrawString($"Период: {dpDateFrom.SelectedDate:dd.MM.yyyy} - {dpDateTo.SelectedDate:dd.MM.yyyy}", normalFont, brush, leftMargin, y);
                        y += 30;

                        // Основные показатели
                        gfx.DrawString("Основные показатели", headerFont, brush, leftMargin, y);
                        y += 25;
                        gfx.DrawString($"Выиграно контрактов: {lblWonCount.Text}", normalFont, brush, leftMargin, y);
                        y += 20;
                        gfx.DrawString($"Проиграно контрактов: {lblLostCount.Text}", normalFont, brush, leftMargin, y);
                        y += 20;
                        gfx.DrawString($"Общая сумма выигранных: {lblTotalAmount.Text}", normalFont, brush, leftMargin, y);
                        y += 20;
                        gfx.DrawString($"Процент побед: {lblWinRate.Text}", normalFont, brush, leftMargin, y);
                        y += 20;
                        gfx.DrawString($"Средняя сумма выигранного контракта: {lblAvgAmount.Text}", normalFont, brush, leftMargin, y);

                        doc.Save(saveDialog.FileName);
                    }
                    MessageBox.Show("Отчет успешно экспортирован в PDF", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    lblStatus.Text = "📄 Отчет экспортирован в PDF";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                lblStatus.Text = "❌ Ошибка экспорта в PDF";
            }
        }
    }
}