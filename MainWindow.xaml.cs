using System;
using System.Data;
using System.Windows;
using MySql.Data.MySqlClient;
using MySqlConnector;

namespace Mozi
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadFilms();
        }

        private void LoadFilms()
        {
            try
            {
                using (var reader = Connect.ExecuteReader("SELECT * FROM filmek"))
                {
                    var dataTable = new DataTable();
                    dataTable.Load(reader);
                    FilmDataGrid.ItemsSource = dataTable.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt az adatok betöltésekor: {ex.Message}");
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void TicketsSoldButton_Click(object sender, RoutedEventArgs e)
        {
            if (FilmDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int filmId = Convert.ToInt32(selectedRow["id"]);
                try
                {
                    var sql = "SELECT SUM(darab) FROM jegyek WHERE film_id = @filmId";
                    var param = new MySqlConnector.MySqlParameter("@filmId", filmId);
                    var result = Connect.ExecuteReader(sql, param);
                    if (result.Read())
                    {
                        MessageBox.Show($"Eladott jegyek száma: {result.GetInt32(0)}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba történt: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Kérlek, válassz ki egy filmet!");
            }
        }

        private void MostExpensiveFilmButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var sql = "SELECT cim FROM filmek ORDER BY ar DESC LIMIT 1";
                var result = Connect.ExecuteReader(sql);
                if (result.Read())
                {
                    MessageBox.Show($"Legdrágább film: {result.GetString(0)}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt: {ex.Message}");
            }
        }
    }
}
