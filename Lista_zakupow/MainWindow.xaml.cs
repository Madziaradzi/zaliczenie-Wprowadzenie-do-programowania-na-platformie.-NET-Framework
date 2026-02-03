using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ListaZakupow
{
    public partial class MainWindow : Window
    {
        private List<Produkt> listaProdaktow;
        private Produkt edytowanyProdukt;
        private string sciezkaPliku = "produkty.txt";

        public MainWindow()
        {
            InitializeComponent();
            listaProdaktow = new List<Produkt>();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WczytajZPliku();
            OdswiezListe();
        }

        private void DodajButton_Click(object sender, RoutedEventArgs e)
        {
            if (CzyDanePoprawne())
            {
                Produkt nowyProdukt = new Produkt();
                nowyProdukt.Nazwa = NazwaTextBox.Text.Trim();
                nowyProdukt.Ilosc = IloscTextBox.Text.Trim();

                listaProdaktow.Add(nowyProdukt);

                ZapiszDoPliku();
                OdswiezListe();
                WyczyscFormularz();

                BladTextBlock.Text = "Produkt został dodany!";
            }
        }

        private void EdytujProduktButton_Click(object sender, RoutedEventArgs e)
        {
            Button przycisk = sender as Button;
            Produkt produkt = przycisk.Tag as Produkt;

            edytowanyProdukt = produkt;
            NazwaTextBox.Text = produkt.Nazwa;
            IloscTextBox.Text = produkt.Ilosc;

            DodajButton.Visibility = Visibility.Collapsed;
            EdytujButton.Visibility = Visibility.Visible;
            AnulujButton.Visibility = Visibility.Visible;

            BladTextBlock.Text = "Tryb edycji - zmień dane i kliknij 'Zapisz zmiany'";
        }

        private void EdytujButton_Click(object sender, RoutedEventArgs e)
        {
            if (CzyDanePoprawne())
            {
                edytowanyProdukt.Nazwa = NazwaTextBox.Text.Trim();
                edytowanyProdukt.Ilosc = IloscTextBox.Text.Trim();

                ZapiszDoPliku();
                OdswiezListe();
                WyczyscFormularz();
                AnulujEdycje();

                BladTextBlock.Text = "Produkt został zaktualizowany!";
            }
        }

        private void AnulujButton_Click(object sender, RoutedEventArgs e)
        {
            AnulujEdycje();
            WyczyscFormularz();
        }

        private void UsunProduktButton_Click(object sender, RoutedEventArgs e)
        {
            Button przycisk = sender as Button;
            Produkt produkt = przycisk.Tag as Produkt;

            MessageBoxResult wynik = MessageBox.Show(
                "Czy na pewno chcesz usunąć produkt: " + produkt.Nazwa + "?",
                "Potwierdzenie usunięcia",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik == MessageBoxResult.Yes)
            {
                listaProdaktow.Remove(produkt);
                ZapiszDoPliku();
                OdswiezListe();

                BladTextBlock.Text = "Produkt został usunięty!";
            }
        }

        private void SzukajTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string szukanytekst = SzukajTextBox.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(szukanytekst))
            {
                OdswiezListe();
            }
            else
            {
                List<Produkt> znalezioneProdukty = new List<Produkt>();

                foreach (Produkt produkt in listaProdaktow)
                {
                    if (produkt.Nazwa.ToLower().Contains(szukanytekst))
                    {
                        znalezioneProdukty.Add(produkt);
                    }
                }

                ProduktyListView.ItemsSource = null;
                ProduktyListView.ItemsSource = znalezioneProdukty;
            }
        }

        private bool CzyDanePoprawne()
        {
            if (string.IsNullOrWhiteSpace(NazwaTextBox.Text))
            {
                BladTextBlock.Text = "Nazwa produktu nie może być pusta!";
                return false;
            }

            if (NazwaTextBox.Text.Trim().Length < 2)
            {
                BladTextBlock.Text = "Nazwa produktu musi mieć co najmniej 2 znaki!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(IloscTextBox.Text))
            {
                BladTextBlock.Text = "Ilość nie może być pusta!";
                return false;
            }

            int iloscLiczba;
            bool czyLiczba = int.TryParse(IloscTextBox.Text.Trim(), out iloscLiczba);

            if (czyLiczba == false)
            {
                BladTextBlock.Text = "Ilość musi być liczbą całkowitą!";
                return false;
            }

            if (iloscLiczba <= 0)
            {
                BladTextBlock.Text = "Ilość musi być większa od zera!";
                return false;
            }

            return true;
        }

        private void OdswiezListe()
        {
            ProduktyListView.ItemsSource = null;
            ProduktyListView.ItemsSource = listaProdaktow;
        }

        private void WyczyscFormularz()
        {
            NazwaTextBox.Text = "";
            IloscTextBox.Text = "";
            SzukajTextBox.Text = "";
        }

        private void AnulujEdycje()
        {
            edytowanyProdukt = null;
            DodajButton.Visibility = Visibility.Visible;
            EdytujButton.Visibility = Visibility.Collapsed;
            AnulujButton.Visibility = Visibility.Collapsed;
            BladTextBlock.Text = "";
        }

        private void ZapiszDoPliku()
        {
            try
            {
                using (StreamWriter pisarz = new StreamWriter(sciezkaPliku, false))
                {
                    foreach (Produkt produkt in listaProdaktow)
                    {
                        pisarz.WriteLine(produkt.Nazwa + "|" + produkt.Ilosc);
                    }
                }
            }
            catch (Exception blad)
            {
                MessageBox.Show("Błąd podczas zapisu do pliku: " + blad.Message,
                    "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WczytajZPliku()
        {
            if (File.Exists(sciezkaPliku))
            {
                try
                {
                    using (StreamReader czytacz = new StreamReader(sciezkaPliku))
                    {
                        string linia;
                        while ((linia = czytacz.ReadLine()) != null)
                        {
                            string[] czesci = linia.Split('|');
                            if (czesci.Length == 2)
                            {
                                Produkt produkt = new Produkt();
                                produkt.Nazwa = czesci[0];
                                produkt.Ilosc = czesci[1];
                                listaProdaktow.Add(produkt);
                            }
                        }
                    }
                }
                catch (Exception blad)
                {
                    MessageBox.Show("Błąd podczas odczytu z pliku: " + blad.Message,
                        "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}