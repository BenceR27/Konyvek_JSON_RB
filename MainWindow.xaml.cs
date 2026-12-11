using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace Konyvek_JSON_RB
{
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
            if (File.Exists("konyvek.json"))
            {
                string konyvekstring = File.ReadAllText("konyvek.json");
                var opciok = new JsonSerializerOptions { IncludeFields = true };
                konyvek = JsonSerializer.Deserialize<List<Konyv>>(konyvekstring, opciok) ?? new List<Konyv>();
                dataGrid.ItemsSource = konyvek;
            }
        }

        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true, 
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(konyvek, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
        private void UjKonvyButton(object sender, RoutedEventArgs e)
        {
            List<string> szerzokLista = szerzoTextBox.Text
                .Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            List<string> kategoriakLista = new List<string>();
            if (!string.IsNullOrEmpty(kategoriaComboBox.Text))
            {
                kategoriakLista.Add(kategoriaComboBox.Text);
            }

            Konyv uj = new Konyv(
                cimTextBox.Text,
                szerzokLista,
                new Kiado(kiadoTextBox.Text, int.Parse(kiadasEveTextBox.Text), kiadoOrszagTextBox.Text),
                int.Parse(oldalszamTextBox.Text),
                kategoriakLista,
                int.Parse(arTextBox.Text),
                elkeszultRadioButton.IsChecked == true
            );

            konyvek.Add(uj);
            kiiras();
        }
        private void KonyvTorleseButton(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                konyvek.Remove(selectedKonyv);
                kiiras();
            }
        }
        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                cimTextBox.Text = selectedKonyv.cim;
                szerzoTextBox.Text = selectedKonyv.SzerzokSzoveg;
                kiadoTextBox.Text = selectedKonyv.kiado?.nev;
                kiadasEveTextBox.Text = selectedKonyv.kiado?.kiadas_ev.ToString();
                kiadoOrszagTextBox.Text = selectedKonyv.kiado?.orszag;
                oldalszamTextBox.Text = selectedKonyv.oldalszam.ToString();
                kategoriaComboBox.Text = selectedKonyv.kategoriak?.FirstOrDefault() ?? "";

                arTextBox.Text = selectedKonyv.ar.ToString();
                elkeszultRadioButton.IsChecked = selectedKonyv.elkeszult;
            }

        }
        private void frissites(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv selectedKonyv)
            {
                selectedKonyv.cim = cimTextBox.Text;

                selectedKonyv.szerzok = szerzoTextBox.Text
                    .Split(',')
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .ToList();

                selectedKonyv.kiado.nev = kiadoTextBox.Text;
                selectedKonyv.kiado.kiadas_ev = int.Parse(kiadasEveTextBox.Text);
                selectedKonyv.kiado.orszag = kiadoOrszagTextBox.Text;
                selectedKonyv.oldalszam = int.Parse(oldalszamTextBox.Text);

                if (!string.IsNullOrEmpty(kategoriaComboBox.Text))
                {
                    selectedKonyv.kategoriak = new List<string> { kategoriaComboBox.Text };
                }

                selectedKonyv.ar = int.Parse(arTextBox.Text);
                selectedKonyv.elkeszult = elkeszultRadioButton.IsChecked == true;

                kiiras();

            }
    }
}
