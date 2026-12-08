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

namespace WPF_MovieDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int selectedMovieId;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgMovies.ItemsSource = Database.GetMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie selectedMovie)
            {
                selectedMovieId = selectedMovie.Id;
                tbTitle.Text = selectedMovie.Title;
                tbGenre.Text = selectedMovie.Genre;
                tbYear.Text = selectedMovie.Year.ToString();
                tbRating.Text = selectedMovie.Rating.ToString();
            }
        }

        private void btnModify_Click(object sender, RoutedEventArgs e)
        {
            if (dgMovies.SelectedItem is Movie selectedMovie)
            {
                if (string.IsNullOrWhiteSpace(tbTitle.Text) ||
                    string.IsNullOrWhiteSpace(tbGenre.Text) ||
                    !int.TryParse(tbYear.Text, out int year) ||
                    !double.TryParse(tbRating.Text, out double rating))
                {
                    MessageBox.Show("Please enter valid values for all fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    Database.UpdateMovie(selectedMovieId, tbTitle.Text, tbGenre.Text, year, rating);

                    dgMovies.ItemsSource = Database.GetMovies();

                    MessageBox.Show("Movie modified!", "Information", MessageBoxButton.OK, MessageBoxImage.Information);

                    tbTitle.Clear();
                    tbGenre.Clear();
                    tbYear.Clear();
                    tbRating.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a movie to modify.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void console_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnSize_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}