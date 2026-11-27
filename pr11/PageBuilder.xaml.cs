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
    /// Логика взаимодействия для PageBuilder.xaml
    /// </summary>
    public partial class PageBuilder : Page
    {
        public PageBuilder()
        {
            InitializeComponent();
            LoadFilters();
            LoadParts();
        }

        private void LoadFilters()
        {
            using (pr11Entities db = new pr11Entities())
            {
                foreach (var t in db.parttype_.ToList())
                    TypeFilter.Items.Add(new ComboBoxItem { Content = t.name, Tag = t.id });

                foreach (var m in db.manufacturer_.ToList())
                    ManufacturerFilter.Items.Add(new ComboBoxItem { Content = m.name, Tag = m.id });
            }
        }

        private void LoadParts()
        {
            using (pr11Entities db = new pr11Entities())
            {

                var parts = db.basepart_.Include("manufacturer_").ToList();

                if (TypeFilter.SelectedIndex > 0)
                {
                    int typeId = (int)(TypeFilter.SelectedItem as ComboBoxItem).Tag;
                    parts = parts.Where(p => p.parttypeid == typeId).ToList();
                }

                if (ManufacturerFilter.SelectedIndex > 0)
                {
                    int manId = (int)(ManufacturerFilter.SelectedItem as ComboBoxItem).Tag;
                    parts = parts.Where(p => p.manufacturerid == manId).ToList();
                }

                PartsList.ItemsSource = parts;
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadParts();
        }

        private void AddPart_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var part = btn.Tag as basepart_;

            if (part == null) return;

            if (!CheckCompatibility(part))
            {
                MessageBox.Show("Эта деталь несовместима с уже выбранными!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            BuildManager.SelectPart(part);
            UpdateBuildUI();
        }

        private bool CheckCompatibility(basepart_ newPart)
        {
            using (pr11Entities db = new pr11Entities())
            {
                // 1. Проверка сокета
                var currentCpu = BuildManager.SelectedParts.ContainsKey(1) ? db.cpu_.Find(BuildManager.SelectedParts[1].id) : null;
                var currentMb = BuildManager.SelectedParts.ContainsKey(4) ? db.motherboard_.Find(BuildManager.SelectedParts[4].id) : null;

                if (newPart.parttypeid == 1 && currentMb != null)
                {
                    var cpu = db.cpu_.Find(newPart.id);
                    if (cpu.socketid != currentMb.socketid) return false;
                }
                if (newPart.parttypeid == 4 && currentCpu != null)
                {
                    var mb = db.motherboard_.Find(newPart.id);
                    if (mb.socketid != currentCpu.socketid) return false;
                }

                // 2. Форм-фактор материнки и корпуса
                var currentCase = BuildManager.SelectedParts.ContainsKey(5) ? db.case_.Find(BuildManager.SelectedParts[5].id) : null;
                if (newPart.parttypeid == 4 && currentCase != null)
                {
                    var mb = db.motherboard_.Find(newPart.id);
                    if (!db.boardformfactorcase_.Any(b => b.caseid == currentCase.id && b.formfactorid == mb.formfactorid)) return false;
                }
                if (newPart.parttypeid == 5 && currentMb != null)
                {
                    var c = db.case_.Find(newPart.id);
                    if (!db.boardformfactorcase_.Any(b => b.caseid == c.id && b.formfactorid == currentMb.formfactorid)) return false;
                }

                // 3. Тип памяти
                var currentRam = BuildManager.SelectedParts.ContainsKey(3) ? db.ram_.Find(BuildManager.SelectedParts[3].id) : null;
                if (newPart.parttypeid == 4 && currentRam != null)
                {
                    var mb = db.motherboard_.Find(newPart.id);
                    if (mb.memorytypeid != currentRam.memorytypeid) return false;
                }
                if (newPart.parttypeid == 3 && currentMb != null)
                {
                    var ram = db.ram_.Find(newPart.id);
                    if (ram.memorytypeid != currentMb.memorytypeid) return false;
                }

                // 4. Мощность БП
                var currentPsu = BuildManager.SelectedParts.ContainsKey(6) ? db.powersupply_.Find(BuildManager.SelectedParts[6].id) : null;
                var currentGpu = BuildManager.SelectedParts.ContainsKey(2) ? db.gpu_.Find(BuildManager.SelectedParts[2].id) : null;
                if (newPart.parttypeid == 6 && currentGpu != null)
                {
                    var psu = db.powersupply_.Find(newPart.id);
                    if (psu.power < currentGpu.recommendpower) return false;
                }
                if (newPart.parttypeid == 2 && currentPsu != null)
                {
                    var gpu = db.gpu_.Find(newPart.id);
                    if (currentPsu.power < gpu.recommendpower) return false;
                }

                return true;
            }
        }

        private void UpdateBuildUI()
        {
            var displayList = BuildManager.SelectedParts.Select(kv => new
            {
                Key = GetPartTypeName(kv.Key),
                Value = kv.Value
            }).ToList();

            CurrentBuildList.ItemsSource = null;
            CurrentBuildList.ItemsSource = displayList;
            TotalPriceText.Text = $"Итого: {BuildManager.TotalPrice:N0} руб.";
        }

        private string GetPartTypeName(int typeId)
        {
            switch (typeId)
            {
                case 1: return "Процессор";
                case 2: return "Видеокарта";
                case 3: return "Оперативная память";
                case 4: return "Материнская плата";
                case 5: return "Корпус";
                case 6: return "Блок питания";
                case 7: return "Кулер";
                case 8: return "Накопитель";
                default: return "Деталь";
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            BuildManager.Clear();
            UpdateBuildUI();
        }

        private void SaveBuild_Click(object sender, RoutedEventArgs e)
        {
            if (BuildManager.SelectedParts.Count == 0)
            {
                MessageBox.Show("Сборка пуста!");
                return;
            }

            SaveBuildWindow dialog = new SaveBuildWindow();
            if (dialog.ShowDialog() == true)
            {
                using (pr11Entities db = new pr11Entities())
                {
                    // ИСПОЛЬЗУЕМ assembly_ и partassembly_
                    var newAssembly = new assembly_ { name = dialog.BuildName, author = dialog.AuthorName };
                    db.assembly_.Add(newAssembly);
                    db.SaveChanges();

                    foreach (var part in BuildManager.SelectedParts.Values)
                    {
                        db.partassembly_.Add(new partassembly_ { assemblyid = newAssembly.id, partid = part.id });
                    }
                    db.SaveChanges();
                }
                MessageBox.Show("Сборка сохранена!");
                NavigationService.Navigate(new PageSavedBuilds());
            }
        }
    }
}