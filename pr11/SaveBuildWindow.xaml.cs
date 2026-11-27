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

namespace pr11
{
    /// <summary>
    /// Логика взаимодействия для SaveBuildWindow.xaml
    /// </summary>
    public partial class SaveBuildWindow : Window
    {
        public string BuildName { get; set; }
        public string AuthorName { get; set; }
        public SaveBuildWindow() { InitializeComponent(); }
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text)) { MessageBox.Show("Введите название!"); return; }
            BuildName = NameBox.Text;
            AuthorName = string.IsNullOrWhiteSpace(AuthorBox.Text) ? "Аноним" : AuthorBox.Text;
            DialogResult = true;
        }
    }
}