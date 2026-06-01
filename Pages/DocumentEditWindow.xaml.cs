using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace GORTEN.Pages
{
    public partial class DocumentEditWindow : Window
    {
        private int contractId;
        private string documentsFolder;
        private string selectedFilePath;

        public DocumentEditWindow(int contractId)
        {
            InitializeComponent();
            this.contractId = contractId;

            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            documentsFolder = Path.Combine(appFolder, "Documents");

            if (!Directory.Exists(documentsFolder))
                Directory.CreateDirectory(documentsFolder);

            // Placeholder
            txtDescription.Text = "";
            txtDescription.GotFocus += (s, e) => { if (txtDescription.Text == "") txtDescription.Text = ""; };
        }

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Title = "Выберите файл",
                Filter = "Все файлы|*.*"
            };

            if (openDialog.ShowDialog() == true)
            {
                selectedFilePath = openDialog.FileName;
                txtSelectedFile.Text = Path.GetFileName(selectedFilePath);
                txtSelectedFile.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80));
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка: выбран ли файл
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Выберите файл", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка: введено ли название документа
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Введите название документа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string fileName = Path.GetFileName(selectedFilePath);
            string extension = Path.GetExtension(fileName);

            // Очистка названия от символов, запрещённых в именах файлов
            string cleanDescription = txtDescription.Text.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                cleanDescription = cleanDescription.Replace(c, '_');
            }

            // Формирование имени файла по шаблону: Контракт_ID_Название.расширение
            string newFileName = $"Контракт_{contractId}_{cleanDescription}{extension}";
            string newFilePath = Path.Combine(documentsFolder, newFileName);

            // Если файл с таким именем уже существует, добавляем числовой суффикс
            int counter = 1;
            while (File.Exists(newFilePath))
            {
                newFilePath = Path.Combine(documentsFolder,
                    $"Контракт_{contractId}_{cleanDescription}_{counter}{extension}");
                counter++;
            }

            // Копирование файла в папку документов
            try
            {
                File.Copy(selectedFilePath, newFilePath, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при копировании файла: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}