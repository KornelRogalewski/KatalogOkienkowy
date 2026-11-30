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
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            produkty.RemoveAt(produkty.Count - 1);
            AktualizujStatystyki();
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //MessageBox.Show("");
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?", 
                                                      "Zamknięcie", 
                                                      MessageBoxButton.YesNo, 
                                                      MessageBoxImage.Question);
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}