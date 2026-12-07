using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KatalogOkienkowy
{
    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();

            produkty = new List<Produkt>
            {
                new Produkt("Procesor intel core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna nvidia geforce rtx 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna asus rog strix z500-e", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć ram corsair vengence lpx 16gb", 499.99, "Pamięci ram", 25),
                new Produkt("Dysk ssd samsung 97b evb plus 1tb", 699.99, "Dyski ssd", 15)
            };

            AktualizujStatystyki();

            //EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            //EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";

            //TextBlock dopisek = new TextBlock();
            //dopisek.Text = "a";
            //dopisek.FontSize = 14;
            //Glownystackpanel.Children.Add(dopisek);
            PrzyciskDodaj.IsEnabled = false;
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";

            //zadanie 3
            if (produkty.Count > 0)
            {
                PrzyciskUsun.IsEnabled = true;
            }
            else
            {
                PrzyciskUsun.IsEnabled = false;
            }
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (produkty.Count > 0)
            {
                // zadanie 2
                MessageBoxResult result = MessageBox.Show($"Usunąć produkt {produkty[produkty.Count - 1].Nazwa}?",
                                          "Usuwanie produktu",
                                          MessageBoxButton.YesNo,
                                          MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    produkty.RemoveAt(produkty.Count - 1);
                }
                AktualizujStatystyki();
            }
            else
            {
                // zadanie 1
                MessageBox.Show("Brak produktów do usunięcia.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?", 
                                                      "Zamknięcie", 
                                                      MessageBoxButton.YesNo, 
                                                      MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void NowyUkladZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxKategoriaProduktow.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategorii";
                GenerujPodglad();
            }
        }

        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            if (CzekboxDostepnosciProduktu.IsChecked == true)
            {
                CzekboxDostepnosciProduktu.Content = "Produkt dostępny";
            }
            else
            {
                CzekboxDostepnosciProduktu.Content = "Produkt niedostępny";
            }
            GenerujPodglad();
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;
            if (pole == EtykietaCena || pole == EtykietaIlosc)
            {
                bool poprawneDane = true;

                if (pole.Text == "")
                {
                    poprawneDane = false;
                }
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0)
                    {
                        poprawneDane = false;
                    }
                }
                else
                {
                    poprawneDane = false;
                }
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;

                if (EtykietaNazwa.Background == Brushes.White && EtykietaCena.Background == Brushes.White && EtykietaIlosc.Background == Brushes.White)
                {
                    PrzyciskDodaj.IsEnabled = true;
                }
                else
                {
                    PrzyciskDodaj.IsEnabled = false;
                }
                GenerujPodglad();
            }
        }

        public void GenerujPodglad()
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {EtykietaNazwa.Text}\n";
            podgladProduktu += $"Cena: {EtykietaCena.Text}\n";
            podgladProduktu += $"Ilość: {EtykietaIlosc.Text}\n";
            podgladProduktu += $"Kategoria: {ComboBoxKategoriaProduktow.SelectedItem?.ToString() ?? "Bez kategorii"}\n";
            podgladProduktu += $"Dostępność: {CzekboxDostepnosciProduktu.Content}\n";
            EtykietaPodglad.Text = podgladProduktu;
        }
    }
}