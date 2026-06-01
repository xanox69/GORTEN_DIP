using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GORTEN.Pages
{
    public partial class CalculatorPage : Page
    {
        public CalculatorPage()
        {
            InitializeComponent();
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex(@"^[0-9,\s]+$");
            e.Handled = !regex.IsMatch(e.Text);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateAndUpdate();
        }

        private void CalculateAndUpdate()
        {
            try
            {
                double nmck = ParseNumber(txtNMCK.Text);
                double cost = ParseNumber(txtCost.Text);

                // Разница
                double difference = nmck - cost;
                lblDifferenceRub.Text = FormatNumber(difference) + " ₽";

                // Маржинальность
                double margin = nmck > 0 ? (difference / nmck) * 100 : 0;
                lblMargin.Text = margin.ToString("F2") + " %";

                // Цвета
                if (difference > 0)
                {
                    lblDifferenceRub.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
                    lblMargin.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243));
                }
                else if (difference < 0)
                {
                    lblDifferenceRub.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
                    lblMargin.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
                }
                else
                {
                    lblDifferenceRub.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 152, 0));
                    lblMargin.Foreground =
                        new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 152, 0));
                }

                // Полный отчёт — простой текст, без рамок и «дизайна»
                string report = $"НМЦК:       {FormatNumber(nmck)} ₽\r\n";
                report += $"Себес:      {FormatNumber(cost)} ₽\r\n";
                report += $"\r\n";
                report += $"Прибыль:    {FormatNumber(difference)} ₽\r\n";
                report += $"Моржа:      {margin:F2} %\r\n";
                report += $"\r\n";
                report += $"+10%:    {FormatNumber(cost * 1.10)} ₽\r\n";
                report += $"+15%:    {FormatNumber(cost * 1.15)} ₽\r\n";
                report += $"+20%:    {FormatNumber(cost * 1.20)} ₽\r\n";
                report += $"+25%:    {FormatNumber(cost * 1.25)} ₽\r\n";
                report += $"+30%:    {FormatNumber(cost * 1.30)} ₽";

                txtFullReport.Text = report;
            }
            catch (Exception)
            {
                lblDifferenceRub.Text = "0 ₽";
                lblMargin.Text = "0 %";
                txtFullReport.Text = "Ошибка ввода. Проверьте данные.";
            }
        }

        private double ParseNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            string cleaned = input.Replace(" ", "").Replace(".", ",");
            return double.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out double result) ? result : 0;
        }

        private string FormatNumber(double number)
        {
            return number.ToString("#,##0.##", CultureInfo.CurrentCulture).Replace(",", " ");
        }

        private void CopyDifferenceRub_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(lblDifferenceRub.Text);
        }

        private void CopyMargin_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(lblMargin.Text);
        }
    }
}