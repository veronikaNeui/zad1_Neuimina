using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zd2_Shop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Shop shop;
        public MainWindow()
        {
            InitializeComponent();
            shop = new Shop();

            // Добавим начальные товары
            shop.CreateProduct("Кола", 85, 200);
            shop.CreateProduct("Сок \"Добрый\"", 100, 50);

            RefreshProductList();
            UpdateStats();
            UpdateComboBox();

            // Вывод в консоль
            shop.WriteAllProducts();
        }
        private void RefreshProductList()
        {
            Dictionary<Product, int> products = shop.GetAllProducts();
            List<ProductViewModel> productList = new List<ProductViewModel>();

            foreach (var item in products)
            {
                ProductViewModel vm = new ProductViewModel();
                vm.Name = item.Key.Name;
                vm.Price = item.Key.Price;
                vm.Count = item.Value;
                productList.Add(vm);
            }

            lvProducts.ItemsSource = productList;
        }

        private void UpdateStats()
        {
            txtProfit.Text = shop.GetProfit() + " руб";
            txtTotalItems.Text = shop.GetTotalItems().ToString();
        }

        private void UpdateComboBox()
        {
            Dictionary<Product, int> products = shop.GetAllProducts();
            cmbProducts.Items.Clear();

            foreach (var item in products)
            {
                if (item.Value > 0)
                {
                    cmbProducts.Items.Add(item.Key.Name);
                }
            }

            if (cmbProducts.Items.Count > 0)
            {
                cmbProducts.SelectedIndex = 0;
            }
        }
        
        private void btnAdd_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = txtName.Text;
                if (name == "")
                {
                    MessageBox.Show("Введите название товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Введите корректную цену!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int count;
                if (!int.TryParse(txtCount.Text, out count) || count <= 0)
                {
                    MessageBox.Show("Введите корректное количество (больше 0)!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Используем CreateProduct как в описании
                shop.CreateProduct(name, price, count);

                MessageBox.Show($"Товар \"{name}\" добавлен в количестве {count} шт.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                txtName.Clear();
                txtPrice.Clear();
                txtCount.Text = "1";

                RefreshProductList();
                UpdateStats();
                UpdateComboBox();

                // Вывод в консоль
                shop.WriteAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSell_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbProducts.SelectedItem == null)
                {
                    MessageBox.Show("Выберите товар для продажи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string name = cmbProducts.SelectedItem.ToString();

                int count;
                if (!int.TryParse(txtSellCount.Text, out count))
                {
                    MessageBox.Show("Введите корректное количество!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (count <= 0)
                {
                    MessageBox.Show("Количество должно быть больше 0!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Поиск товара
                Product productToSell = shop.FindByName(name);
                if (productToSell == null)
                {
                    MessageBox.Show("Товар не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Dictionary<Product, int> products = shop.GetAllProducts();

                // Проверка наличия
                if (!products.ContainsKey(productToSell))
                {
                    MessageBox.Show("Товар не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка: если количество == 0
                if (products[productToSell] == 0)
                {
                    MessageBox.Show("Нет в наличии!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка: достаточно ли товара
                if (products[productToSell] < count)
                {
                    MessageBox.Show("Недостаточно товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Продажа
                shop.Sell(name, count);

                RefreshProductList();
                UpdateStats();
                UpdateComboBox();

                // Демонстрация перегрузок
                decimal profit1 = shop.GetProfit();
                decimal profit2 = shop.GetProfit(2);

                MessageBox.Show($"Продано {count} шт. товара \"{name}\"!\n" +
                    $"Прибыль магазина: {profit1} руб.\n" +
                    $"Прибыль с округлением: {profit2} руб.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                shop.GetProfit(true);
                shop.WriteAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
