using KatalogOkienkowy3K;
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
            if (ComboBoxKategoriaProduktow.SelectedItem is ComboBoxItem)
            {
                WalidujFormularz();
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

            if (pole == EtykietaNazwa)
            {
                pole.Background = string.IsNullOrWhiteSpace(pole.Text) ? Brushes.MistyRose : Brushes.White;
            }
            else if (pole == EtykietaCena)
            {
                bool poprawnaCena = double.TryParse(pole.Text, out double cena) && cena >= 0;
                pole.Background = poprawnaCena ? Brushes.White : Brushes.MistyRose;
            }
            else if (pole == EtykietaIlosc)
            {
                bool poprawnaIlosc = int.TryParse(pole.Text, out int ilosc) && ilosc >= 0;
                pole.Background = poprawnaIlosc ? Brushes.White : Brushes.MistyRose;
            }

            WalidujFormularz();
            GenerujPodglad();
        }

        private void WalidujFormularz()
        {
            bool poprawnaNazwa = !string.IsNullOrWhiteSpace(EtykietaNazwa.Text);
            bool poprawnaCena = double.TryParse(EtykietaCena.Text, out double cena) && cena >= 0;
            bool poprawnaIlosc = int.TryParse(EtykietaIlosc.Text, out int ilosc) && ilosc >= 0;
            bool wybranoKategorie = ComboBoxKategoriaProduktow.SelectedItem is ComboBoxItem;

            PrzyciskDodaj.IsEnabled = poprawnaNazwa && poprawnaCena && poprawnaIlosc && wybranoKategorie;
        }

        public void GenerujPodglad()
        {
            string kategoria = ComboBoxKategoriaProduktow.SelectedItem is ComboBoxItem wybranaPozycja
                ? wybranaPozycja.Content.ToString() ?? "Bez kategorii"
                : "Bez kategorii";

            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {EtykietaNazwa.Text}\n";
            podgladProduktu += $"Cena: {EtykietaCena.Text}\n";
            podgladProduktu += $"Ilość: {EtykietaIlosc.Text}\n";
            podgladProduktu += $"Kategoria: {kategoria}\n";
            podgladProduktu += $"Dostępność: {CzekboxDostepnosciProduktu.Content}\n";
            EtykietaPodglad.Text = podgladProduktu;
        }
        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EtykietaNazwa.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return; 
            }
            string nazwa = EtykietaNazwa.Text;
            if (double.TryParse(EtykietaCena.Text, out double cena) == false || cena < 0)
            {
                MessageBox.Show("Cena produktu musi być liczbą nieujemną.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (int.TryParse(EtykietaIlosc.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość produktu musi być liczbą całkowitą nieujemną.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (ComboBoxKategoriaProduktow.SelectedItem is not ComboBoxItem wybranaPozycja)
            {
                MessageBox.Show("Nie wybrano kategorii produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            // zapis do kontrolki zamiast okienka - użytkownik nic nie musi klikać
            EtykietaKomunikat.Text = $"Dodano produkt: {nazwa}";
            string kategoria = wybranaPozycja.Content.ToString() ?? "Brak kategorii";
            bool dostepny = CzekboxDostepnosciProduktu.IsChecked == true;
            Produkt nowyProdukt = new Produkt(nazwa, cena, kategoria, ilosc);
            nowyProdukt.Dostepny = dostepny;
            produkty.Add(nowyProdukt);
            // AktualizujStatystyki();
            WyczyscFormularz();
        }
        private void WyczyscFormularz()
        {
            EtykietaNazwa.Text = string.Empty;
            EtykietaCena.Text = string.Empty;
            EtykietaIlosc.Text = string.Empty;
            ComboBoxKategoriaProduktow.SelectedIndex = -1;
            CzekboxDostepnosciProduktu.IsChecked = false;
            EtykietaPodglad.Text = string.Empty;
            EtykietaNazwa.Focus();
        }
        // kliknięcie "Odśwież" - ponownie liczymy liczbę produktów i wartość magazynu
        private void OdswiezStatystyki(object sender, RoutedEventArgs e)
        {
            AktualizujStatystyki();
        }
        // kliknięcie "Wyczyść" - formularz wraca do stanu początkowego, komunikat znika
        private void WyczyscKlik(object sender, RoutedEventArgs e)
        {
            WyczyscFormularz();
            EtykietaKomunikat.Text = "";
        }
    }
}