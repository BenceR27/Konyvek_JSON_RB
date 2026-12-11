using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konyvek_JSON_RB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            string konyvekstring = File.ReadAllText("konyvek.json");
            var opciok = new JsonSerializerOptions { IncludeFields = true };
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekstring, opciok);
            dataGrid.ItemsSource = konyvek;
        }

        private void UjKonvyButton(object sender, RoutedEventArgs e)
        {

        }

        private void KonyvTorleseButton(object sender, RoutedEventArgs e)
        {

        }
    }
}