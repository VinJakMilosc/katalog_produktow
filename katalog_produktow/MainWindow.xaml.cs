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
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.ComponentModel;

namespace katalog_produktow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();
        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3000, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 100, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 250, Ilosc = 0, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 900, Ilosc = 3, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 450, Ilosc = 2, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 39, Ilosc = 25, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 89, Ilosc = 0, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 650, Ilosc = 4, Kategoria = "Meble" });

            List<Produkt> tanieProdukty = new List<Produkt>();
            foreach (var produkt in produkty)
            {
                if (produkt.Cena < 100)
                {
                    tanieProdukty.Add(produkt);
                }
            }
            var tanieProduktyLinq = produkty.Where(p => p.Cena < 100).ToList();
            var tanieProduktyLinqSorted = tanieProduktyLinq.OrderBy(p => p.Cena).ToList();
            var elektronikaProdukty = produkty.Where(p => p.Kategoria == "Elektronika").ToList();
            var pierwszyProdukt = produkty.FirstOrDefault(p => p.Kategoria == "Elektronika");
            widok = CollectionViewSource.GetDefaultView(produkty);
            widok.Filter = PasujeDoFiltra;
            FiltrKategoriiComboBox.ItemsSource = new string[] { "Wszystkie", "Elektronika", "Odzież", "Książki", "Meble" };
            FiltrKategoriiComboBox.SelectedIndex = 0; //wybierz "Wszystkie" jako domyślnie
            //wypełniamy comboboxa od sortowania
            SortowanieComboBox.ItemsSource = new string[] { "Brak", "Alfabetycznie", "Cena rosnąco", "Cena malejąco" };
            SortowanieComboBox.SelectedIndex = 0; //wybierz "Brak" jako domyślnie
        }

        private bool PasujeDoFiltra(object o)
        {
            if (o is not Produkt p) return false;
            string szukanaNazwa = SzukajTextBox.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(szukanaNazwa)) return true;
            return p.Nazwa.ToLower().Contains(szukanaNazwa);
        }

        private void SzukajTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            widok?.Refresh();
        }

  
        

        private void Oblicz(object sender, RoutedEventArgs e)
        {
            //string stringcena = CenaTextBoxa.Text;
            //int cena = int.Parse(stringcena);

            //string stringilosc = IloscTextBoxa.Text;
            //int ilosc = int.Parse(stringilosc);

            //if (cena < 1 || ilosc < 1)
            //{
            //    MessageBox.Show("Cena i ilość muszą być większe niż zero.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            //    return;
            //}
            //else
            //{
            //    int wynik = cena * ilosc;
            //    WynicBlock.Text = $"Wynik: {wynik}";

            if (!double.TryParse(CenaTextBoxa.Text, out double cena))
            {
                WynicBlock.Text = "Niepoprawna wartość ceny";
                return;
            }

            if (!int.TryParse(IloscTextBoxa.Text, out int ilosc))
            {
                WynicBlock.Text = "Nie poprawna wartość ilości";
                return;
            }

            double wartoscZamowienia = cena * ilosc;

            if (PromocjeCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;
            }


            WynicBlock.Text = NazwaTextBoxa.Text + " " + wartoscZamowienia.ToString() + " " + ilosc + " " + KategorieComboBox.SelectedItem as string;
        }

  
        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBoxa.Text;
            double cena = double.Parse(CenaTextBoxa.Text);
            int ilosc = int.Parse(IloscTextBoxa.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria});
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranoProdukt)
            {
                MessageBoxResult wynik = MessageBox.Show($"Czy na pewno chcesz usunąć produkt {wybranoProdukt.Nazwa}?", "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranoProdukt);
                }
            }
            else
            {
                MessageBox.Show("Nie wybrano produktu do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PokazZaznaczony(object sender,SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            //Produkt p = ListaProduktow.SelectedItem as Produkt;
            NazwaTextBoxa.Text = p.Nazwa;
            CenaTextBoxa.Text = p.Cena.ToString("F2");
            IloscTextBoxa.Text = p.Ilosc.ToString();    

        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if(ListaProduktow.SelectedItem is not Produkt p) return;
            if (!double.TryParse(CenaTextBoxa.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(IloscTextBoxa.Text, out int ilosc) || ilosc < 0) return;
            string nazwa = NazwaTextBoxa.Text;
            p.Nazwa = nazwa;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynicBlock.Text = $"Zapisano zmiany dla produktu {p.Nazwa}";

        }

       

        private void TestLINQ(object sender, RoutedEventArgs e)
        {
            List<Produkt> braki = produkty.Where(p => p.Ilosc == 0).ToList();
            List<String> brakiNazwy = braki.Select(p => p.Nazwa).ToList();
            string brakNaStanie = String.Join(", ", brakiNazwy);
            Produkt? zabawka = produkty.FirstOrDefault(p => p.Kategoria == "Zabawki");
            string zabawkaNazwa = zabawka == null ? "brak" : zabawka.Nazwa;
        private void LinqTest(object sender, RoutedEventArgs e)
        {
            //selectem zmieniamy produkt na jego nazwe
            //(wybieramy sobie nazwę z obiektu Produkt)
            //zmienna będzie zawierała wszystkie nazwy produktów,
            //których ilość jest równa 0
            //najpierw wybierz produkty które mają ilość równą 0
            List<Produkt> braki = produkty.Where(p => p.Ilosc == 0).ToList();
            //a następnie wybierz ich nazwy
            List<String> brakiNazwy = braki.Select(p => p.Nazwa).ToList();
            //połącz wszystkie nazwy produktów w jeden string, oddzielając je przecinkiem
            string brakNaStanie = String.Join(", ", brakiNazwy);

            //zabawka może być produktem, albo null jeśli nie znajdzie takiego produktu
            Produkt? zabawka = produkty.FirstOrDefault(p => p.Kategoria == "Zabawki");
            //zawsze jak uzyjemy FirstOrDefault to musimy sprawdzić czy wynik nie jest null,
            //bo może nie znaleść takiego produktu
            //do zabawkaNazwa zapisz nazwe z obiektu albo "brak" jeśli zabawka jest null
            string zabawkaNazwa = zabawka == null ? "brak" : zabawka.Nazwa;
            string finalnyTekst = String.Empty;
            finalnyTekst += "Braki na stanie: " + brakNaStanie + "\n";
            finalnyTekst += "Ilość elektroniki: " + produkty.Where(p => p.Kategoria == "Elektronika").Count() + "\n";
            finalnyTekst += "Droższe niż 5000 zł: " + produkty.Any(p => p.Cena > 5000) + "\n";
            finalnyTekst += "Pierwsza zabawka: " + zabawkaNazwa + "\n";

            MessageBox.Show(finalnyTekst, "Wyniki LINQ", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}