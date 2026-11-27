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
    /// Логика взаимодействия для PageSavedBuilds.xaml
    /// </summary>
    public partial class PageSavedBuilds : Page
    {
        public PageSavedBuilds()
        {
            InitializeComponent();
            LoadBuilds();
        }

        private void LoadBuilds()
        {
            using (pr11Entities db = new pr11Entities())
            {
                 
                BuildsList.ItemsSource = db.assembly_
                    .Include("partassembly_")
                    .Include("partassembly_.basepart_")
                    .ToList();
            }
        }

        private void BackToBuilder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageBuilder());
        }
    }
}