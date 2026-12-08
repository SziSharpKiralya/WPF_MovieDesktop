using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_MovieDesktop
{
    internal class MovieStats
    {
        private static List<Movie> movies = new List<Movie>();

        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving movies: {ex.Message}");
                Environment.Exit(1);
            }

            AverageRating();
            GreatestRating();
            CountMoviesAfter2000();
            SearchMoviesByGenre();
        }

        private static void AverageRating()
        {
            double averageRating = movies.Average(m => m.Rating);
            Console.WriteLine($"Average Rating: {averageRating:F2}");
        }

        private static void GreatestRating()
        {
            var greatestRatedMovie = movies.OrderByDescending(m => m.Rating).FirstOrDefault();
            if (greatestRatedMovie == null) { return; }
            Console.WriteLine($"Greatest Rated Movie:");
            Console.WriteLine($"Title: {greatestRatedMovie.Title}");
            Console.WriteLine($"Year: {greatestRatedMovie.Year}");
            Console.WriteLine($"Rating: {greatestRatedMovie.Rating}");
        }

        private static void CountMoviesAfter2000()
        {
            int count = movies.Count(m => m.Year > 2000);
            Console.WriteLine($"Number of movies released after 2000: {count}");
        }

        private static void SearchMoviesByGenre()
        {
            Console.Write("The name of the genre: ");
            string genre = Console.ReadLine();
            var filteredMovies = movies.Where(m => m.Genre.ToLower() == genre.ToLower()).ToList();
            if (filteredMovies.Count == 0)
            {
                Console.WriteLine($"No movies found for genre: {genre}");
            }
            else
            {
                Console.WriteLine($"Movies in the genre '{genre}':");
                foreach (var movie in filteredMovies)
                {
                    Console.WriteLine($"Title: {movie.Title}, Year: {movie.Year}, Rating: {movie.Rating}");
                }
            }
        }
    }
}
