using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_MovieDesktop
{
    internal class Database
    {
        private const string connectionString = "Server=localhost; Database=moviedb;Uid=root;Pws=;";

        public static List<Movie> GetMovies()
        {
            List<Movie> movies = new List<Movie>();
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM movies";
                using (var command = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string title = reader.GetString("title");
                            string genre = reader.GetString("genre");
                            int year = reader.GetInt32("year");
                            double rating = reader.GetDouble("rating");
                            Movie movie = new Movie(id, title, genre, year, rating);
                            movies.Add(movie);
                        }
                    }
                }
            }
            return movies;
        }

        public static void UpdateMovie(int id, string title, string genre, int year, double rating)
        {
            using (var connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE movies SET title=@title, genre=@genre, year=@year, rating=@rating WHERE id=@id";
                using (var command = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@genre", genre);
                    command.Parameters.AddWithValue("@year", year);
                    command.Parameters.AddWithValue("@rating", rating);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
