using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace GORTEN.Pages
{
    public partial class ReferencePage : Page
    {
        public ReferencePage()
        {
            InitializeComponent();

            // Placeholder для поиска
            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Введите текст для поиска...")
                    txtSearch.Text = "";
            };
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                    txtSearch.Text = "Введите текст для поиска...";
            };

            // Установка placeholder
            txtSearch.Text = "Введите текст для поиска...";
            txtSearch.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
            txtSearch.GotFocus += (s, e) => txtSearch.Foreground = Brushes.White;
            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Введите текст для поиска...";
                    txtSearch.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
                }
                else
                    txtSearch.Foreground = Brushes.White;
            };
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtSearch.Text != "Введите текст для поиска..." && !string.IsNullOrWhiteSpace(txtSearch.Text))
                HighlightSearchText();
            else
                ClearHighlight();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (txtSearch.Text == "Введите текст для поиска..." || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Введите текст для поиска", "Поиск",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            HighlightSearchText();
        }

        private void HighlightSearchText()
        {
            ClearHighlight();

            string searchText = txtSearch.Text.Trim();
            if (searchText == "Введите текст для поиска..." || string.IsNullOrEmpty(searchText))
                return;

            TextPointer current = rtbContent.Document.ContentStart;
            while (current != null)
            {
                if (current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = current.GetTextInRun(LogicalDirection.Forward);
                    int index = textRun.IndexOf(searchText, System.StringComparison.OrdinalIgnoreCase);

                    if (index >= 0)
                    {
                        TextPointer start = current.GetPositionAtOffset(index);
                        TextPointer end = start.GetPositionAtOffset(searchText.Length);
                        TextRange range = new TextRange(start, end);
                        range.ApplyPropertyValue(TextElement.BackgroundProperty, new SolidColorBrush(Color.FromRgb(255, 235, 59)));
                        range.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.Black);
                    }
                }
                current = current.GetNextContextPosition(LogicalDirection.Forward);
            }
        }

        private void ClearHighlight()
        {
            TextRange documentRange = new TextRange(rtbContent.Document.ContentStart, rtbContent.Document.ContentEnd);
            documentRange.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.Transparent);
            documentRange.ApplyPropertyValue(TextElement.ForegroundProperty, Brushes.White);
        }
    }
}