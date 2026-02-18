using Avalonia.Controls;
using Avalonia.Interactivity;

namespace PersonnummerApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent(); // Initierar UI-komponenterna
        }

        private void OnKontrolleraClick(object sender, RoutedEventArgs e)
        {
            // Den hämtar inmatade värden från fälten
            string förnamn = FörnamnInput.Text ?? "";
            string efternamn = EfternamnInput.Text ?? "";
            string personnummer = PersonnummerInput.Text ?? "";

            // Kollar om något fält är tomt
            if (string.IsNullOrWhiteSpace(förnamn) ||
                string.IsNullOrWhiteSpace(efternamn) ||
                string.IsNullOrWhiteSpace(personnummer))
            {
                ResultatText.Text = "Alla fält måste fyllas i."; // Meddelar användaren
                return;
            }

            // Skapar en objekt med inmatade värden
            var person = new Models.Person(förnamn, efternamn, personnummer);

            // Kollar om personnumret är giltigt
            if (person.ÄrPersonnummerGiltigt())
            {
                string kön = person.AvgörKön(); // Bestämmer kön utifrån personnumret
                ResultatText.Text = $"Personnummer är giltigt!\nPersonen är en {kön}.";
            }
            else
            {
                ResultatText.Text = "Ogiltigt personnummer!"; // Felmeddelande om numret är ogiltigt
            }
        }

        private void OnAvslutaClick(object sender, RoutedEventArgs e)
        {
            Close(); // Stänger programmet
        }
    }
}
