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

namespace boardgamedesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                datagridBoardGames.ItemsSource=Database.GetBoardGames();
                textboxCategory.ItemsSource = Database.GetCategories();


            }
            catch(Exception e)
            {
                MessageBox.Show("nem sikerült kapcsolódni az adatbázishoz\n" + e.Message, "adatbazis hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textboxName.Text) || textboxCategory.SelectedItem ==null || string.IsNullOrWhiteSpace(textboxPlayers.Text))
            {
                MessageBox.Show("Minden mezőt ki kell tölteni");
                return;
            }

            if (!int.TryParse(textboxPlayers.Text, out int players) || players<1)
            {
                MessageBox.Show("játékosok száma pozitiv egesz szam legyen");
                return;
            }

            Database.AddBoardgames(textboxName.Text, textboxCategory.Text, players);
            datagridBoardGames.ItemsSource = Database.GetBoardGames();
            textboxName.Clear();
            textboxCategory.SelectedIndex = -1;
            textboxPlayers.Clear();

            MessageBox.Show("sikeres felvétel");
        }


        
    }
}