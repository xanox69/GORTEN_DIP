using System;
using System.Windows;
using System.Windows.Input;

namespace GORTEN.Pages
{
    public partial class SupplierDetailsWindow : Window
    {
        public SupplierDetailsWindow(SupplierViewModel supplier)
        {
            InitializeComponent();
            LoadData(supplier);
            DataContext = this;
        }

        public string StatusColor { get; set; } = "Green";

        private void LoadData(SupplierViewModel supplier)
        {
            txtName.Text = supplier.Name ?? "—";
            txtStatus.Text = supplier.Status ?? "—";
            txtProductGroup.Text = string.IsNullOrEmpty(supplier.ProductGroup) ? "—" : supplier.ProductGroup;
            txtEquipmentType.Text = string.IsNullOrEmpty(supplier.EquipmentType) ? "—" : supplier.EquipmentType;
            txtInn.Text = string.IsNullOrEmpty(supplier.Inn) ? "—" : supplier.Inn;
            txtEmail.Text = string.IsNullOrEmpty(supplier.Email) ? "—" : supplier.Email;
            txtWebsite.Text = string.IsNullOrEmpty(supplier.Website) ? "—" : supplier.Website;
            txtContacts.Text = string.IsNullOrEmpty(supplier.Contacts) ? "—" : supplier.Contacts;

            // Цвет статуса
            var status = supplier.Status;
            if (status == "Производитель")
                StatusColor = "Green";
            else if (status == "Дилер")
                StatusColor = "Blue";
            else if (status == "Производитель и Дилер")
                StatusColor = "Orange";
            else
                StatusColor = "Gray";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}