using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using GORTEN.Database;

namespace GORTEN.Pages
{
    public partial class DocumentsPage : Page
    {
        private string documentsFolder;
        private int? selectedContractId;
        private List<ContractInfo> contracts = new List<ContractInfo>();
        private List<DocumentInfo> allDocuments = new List<DocumentInfo>();
        private List<DocumentInfo> filteredDocuments = new List<DocumentInfo>();

        public DocumentsPage()
        {
            InitializeComponent();

            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            documentsFolder = Path.Combine(appFolder, "Documents");

            if (!Directory.Exists(documentsFolder))
                Directory.CreateDirectory(documentsFolder);

            LoadContracts();
            SetSearchPlaceholder();
        }

        private void SetSearchPlaceholder()
        {
            txtSearch.Text = "Поиск по названию документа...";
            txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136));
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Поиск по названию документа...")
                {
                    txtSearch.Text = "";
                    txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255));
                }
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Поиск по названию документа...";
                    txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136));
                }
            };
        }

        private void LoadContracts()
        {
            string query = @"SELECT c.Id, cust.Name as CustomerName, c.TenderName 
                           FROM Contracts c 
                           LEFT JOIN Customers cust ON c.CustomerId = cust.Id
                           ORDER BY c.Id DESC";
            DataTable dt = DatabaseHelper.ExecuteQuery(query);

            contracts.Clear();
            cmbContract.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                string customerName = row["CustomerName"]?.ToString() ?? "Не указан";
                string tenderName = row["TenderName"]?.ToString() ?? "Без названия";

                contracts.Add(new ContractInfo
                {
                    Id = id,
                    DisplayName = $"№{id} | {customerName} | {tenderName}"
                });
            }

            cmbContract.ItemsSource = contracts;
            cmbContract.DisplayMemberPath = "DisplayName";

            if (contracts.Count > 0)
                cmbContract.SelectedIndex = 0;
        }

        private void LoadDocuments()
        {
            
            if (!selectedContractId.HasValue) return; // Проверяем, выбран ли контракт. Если нет - выходим из метода

            // Очищаем текущий список документов
            allDocuments.Clear();

            
            string pattern = $"Контракт_{selectedContractId.Value}_*"; // Формируем шаблон поиска файлов для конкретного контракта

            // Получаем список всех файлов в папке documentsFolder,
            var files = Directory.GetFiles(documentsFolder)
                .Where(f => Path.GetFileName(f).StartsWith($"Контракт_{selectedContractId.Value}_"))
                .OrderByDescending(f => File.GetCreationTime(f))  // Сортируем от новых к старым
                .ToList();

            // Обрабатываем каждый найденный файл
            foreach (var file in files)
            {
                // Получаем имя файла (без пути)
                string fileName = Path.GetFileName(file);

                // Находим позицию первого подчеркивания (после "Контракт")
                int firstUnderscore = fileName.IndexOf('_');
                // Находим позицию второго подчеркивания (после ID контракта)
                int secondUnderscore = fileName.IndexOf('_', firstUnderscore + 1);

                // Извлекаем описание документа из имени файла
                string description = "";
                if (secondUnderscore > 0)
                {
                    // Берем часть имени после второго подчеркивания
                    string namePart = fileName.Substring(secondUnderscore + 1);
                    // Находим позицию последней точки (расширение файла)
                    int lastDot = namePart.LastIndexOf('.');
                    if (lastDot > 0)
                        // Убираем расширение, оставляем только описание
                        description = namePart.Substring(0, lastDot);
                    else
                        description = namePart;
                }

                // Добавляем информацию о документе в коллекцию
                allDocuments.Add(new DocumentInfo
                {
                    FullPath = file,                      // Полный путь к файлу
                    FileName = Path.GetFileName(file),    // Имя файла с расширением
                    Description = description,            // Описание (название документа)
                    CreatedAt = File.GetCreationTime(file) // Дата создания файла
                });
            }

            // Применяем фильтрацию (поиск) к загруженному списку документов
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (!selectedContractId.HasValue) return;

            string searchText = txtSearch.Text?.Trim();
            if (searchText == "Поиск по названию документа..." || string.IsNullOrEmpty(searchText))
            {
                filteredDocuments = allDocuments.ToList();
            }
            else
            {
                filteredDocuments = allDocuments
                    .Where(d => d.Description.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            dgDocuments.ItemsSource = filteredDocuments;
            lblCount.Text = $"Документов: {filteredDocuments.Count}";
        }

        private void CmbContract_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbContract.SelectedItem is ContractInfo selected)
            {
                selectedContractId = selected.Id;
                LoadDocuments();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text != "Поиск по названию документа...")
                ApplyFilter();
        }

        private void BtnResetSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "Поиск по названию документа...";
            txtSearch.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(136, 136, 136));
            ApplyFilter();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!selectedContractId.HasValue)
            {
                MessageBox.Show("Выберите контракт", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new DocumentEditWindow(selectedContractId.Value);
            if (dialog.ShowDialog() == true)
            {
                LoadDocuments();
            }
        }

        private void BtnOpenFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start("explorer.exe", documentsFolder);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть папку: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var doc = button?.Tag as DocumentInfo;
            if (doc != null && File.Exists(doc.FullPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = doc.FullPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть файл: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgDocuments.SelectedItem is DocumentInfo selected)
            {
                if (MessageBox.Show($"Удалить документ \"{selected.Description}\"?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (File.Exists(selected.FullPath))
                            File.Delete(selected.FullPath);

                        LoadDocuments();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите документ для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    public class ContractInfo
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
    }

    public class DocumentInfo
    {
        public string FullPath { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}