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

namespace zd3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Playlist playlist;
        public MainWindow()
        {
            InitializeComponent();
            playlist = new Playlist();
            UpdateListBox();
            UpdateStatus();
        }
        private void UpdateListBox()
        {
            lstSongs.Items.Clear();
            foreach (var song in playlist.GetSongs())
            {
                lstSongs.Items.Add(song); 
            }
        }
        private void UpdateStatus()
        {
            if (playlist.IsEmpty)
            {
                lblStatus.Text = "Плейлист пуст";
            }
            else
            {
                try
                {
                    lblStatus.Text = string.Format("Текущая: {0} | Индекс: {1} | Всего: {2}", playlist.CurrentSong.ToString(), playlist.CurrentIndex, playlist.Count);

                    for (int i = 0; i < lstSongs.Items.Count; i++)
                    {
                        var item = lstSongs.ItemContainerGenerator.ContainerFromIndex(i) as System.Windows.Controls.ListBoxItem;
                        if (item != null)
                        {
                            if (i == playlist.CurrentIndex)
                                item.Background = System.Windows.Media.Brushes.LightBlue;
                            else
                                item.Background = System.Windows.Media.Brushes.Transparent;
                        }
                    }
                }
                catch { lblStatus.Text = "Плейлист пуст"; }
            }
        }
        // Добавление
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthor.Text) || string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Заполните автора и название!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string file = string.IsNullOrWhiteSpace(txtFile.Text) ? "unknown.mp3" : txtFile.Text;

            if (playlist.AddSong(txtAuthor.Text, txtTitle.Text, file))
            {
                txtAuthor.Clear();
                txtTitle.Clear();
                txtFile.Clear();
                UpdateListBox();
                UpdateStatus();
            }
            else
            {
                MessageBox.Show("Такая песня уже существует в плейлисте!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        // Следующая 
        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            if (!playlist.NextSong())
            {
                MessageBox.Show("Это последняя песня в плейлисте!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            UpdateStatus();
        }
        // Предыдущая 
        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            if (!playlist.PreviousSong())
            {
                MessageBox.Show("Это первая песня в плейлисте!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            UpdateStatus();
        }
        // В начало
        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            playlist.GoToStart();
            UpdateStatus();
        }
        // Перейти к выбранной
        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            if (lstSongs.SelectedItem is Song selected)
            {
                int index = playlist.GetSongs().IndexOf(selected);
                playlist.GoToIndex(index);
                UpdateStatus();
            }
            else
            {
                MessageBox.Show("Выберите песню из списка!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        // Удалить выбранную
        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            if (lstSongs.SelectedItem is Song selected)
            {
                if (MessageBox.Show(string.Format("Удалить песню \"{0}\"?", selected.ToString()), "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    playlist.RemoveSong(selected);
                    UpdateListBox();
                    UpdateStatus();
                }
            }
            else
            {
                MessageBox.Show("Выберите песню для удаления!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        // Удалить по значению
        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            // Создаем окно для ввода данных
            Window dialog = new Window();
            dialog.Title = "Удаление по значению";
            dialog.Width = 400;
            dialog.Height = 300;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dialog.ResizeMode = ResizeMode.NoResize;

            StackPanel panel = new StackPanel { Margin = new Thickness(10) };

            panel.Children.Add(new TextBlock { Text = "Автор:", Margin = new Thickness(0, 0, 0, 5) });
            TextBox txtAuthorInput = new TextBox { Margin = new Thickness(0, 0, 0, 10), Height = 30 };
            panel.Children.Add(txtAuthorInput);

            panel.Children.Add(new TextBlock { Text = "Название:", Margin = new Thickness(0, 0, 0, 5) });
            TextBox txtTitleInput = new TextBox { Margin = new Thickness(0, 0, 0, 10), Height = 30 };
            panel.Children.Add(txtTitleInput);

            panel.Children.Add(new TextBlock { Text = "Файл:", Margin = new Thickness(0, 0, 0, 5) });
            TextBox txtFileInput = new TextBox { Margin = new Thickness(0, 0, 0, 10), Height = 30 };
            panel.Children.Add(txtFileInput);

            StackPanel buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            Button okButton = new Button { Content = "Удалить", Width = 80, Height = 30, Margin = new Thickness(5) };
            Button cancelButton = new Button { Content = "Отмена", Width = 80, Height = 30, Margin = new Thickness(5) };
            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            panel.Children.Add(buttonPanel);

            dialog.Content = panel;

            bool result = false;
            okButton.Click += (s, args) => { result = true; dialog.Close(); };
            cancelButton.Click += (s, args) => dialog.Close();

            dialog.ShowDialog();

            if (result)
            {
                string author = txtAuthorInput.Text;
                string title = txtTitleInput.Text;
                string filename = txtFileInput.Text;

                if (!string.IsNullOrWhiteSpace(author) && !string.IsNullOrWhiteSpace(title))
                {
                    Song songToRemove = new Song(author, title, filename);
                    if (playlist.RemoveSong(songToRemove))
                    {
                        MessageBox.Show("Песня удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        UpdateListBox();
                        UpdateStatus();
                    }
                    else
                    {
                        MessageBox.Show("Песня не найдена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }
        // Очистить плейлист 
        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Очистить весь плейлист?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                playlist.Clear();
                UpdateListBox();
                UpdateStatus();
            }
        }

        private void MenuItem_Click_8(object sender, RoutedEventArgs e)
        {
            Close();
        }
        // Перейти по индексу
        private void MenuItem_Click_9(object sender, RoutedEventArgs e)
        {
            if (playlist.IsEmpty)
            {
                MessageBox.Show("Плейлист пуст!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(txtIndex.Text, out int index))
            {
                if (playlist.GoToIndex(index))
                {
                    UpdateStatus();
                    txtIndex.Clear();
                }
                else
                {
                    MessageBox.Show(string.Format("Индекс {0} вне диапазона (0 - {1})!", index, playlist.Count - 1),
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Введите корректный индекс!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        // Удалить по индексу
        private void MenuItem_Click_10(object sender, RoutedEventArgs e)
        {
            if (playlist.IsEmpty)
            {
                MessageBox.Show("Плейлист пуст!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (int.TryParse(txtIndex.Text, out int index))
            {
                if (playlist.RemoveAt(index))
                {
                    MessageBox.Show(string.Format("Песня с индексом {0} удалена!", index), "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateListBox();
                    UpdateStatus();
                    txtIndex.Clear();
                }
                else
                {
                    MessageBox.Show(string.Format("Индекс {0} вне диапазона (0 - {1})!", index, playlist.Count - 1),
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Введите корректный индекс!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
