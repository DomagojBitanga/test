using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    public static class Admin
    {
  
        private static string file = "movies.txt";

        public static List<Movie> LoadMovies()
        {
            List<Movie> movies = new List<Movie>();

            if (!File.Exists(file)) return movies;

            StreamReader sr = new StreamReader(file);
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                try
                {
                    string[] p = line.Split('|');

                    movies.Add(new Movie
                    {
                        Naziv = p[0],
                        Redatelj = p[1],
                        Godina = int.Parse(p[2]),
                        Zanr = p[3],
                        Trajanje = int.Parse(p[4]),
                        Pogledano = bool.Parse(p[5])
                    });
                }
                catch
                {
                }
            }
            sr.Close();
            return movies;
        }


        public static void SaveMovie(string s)
        {
            StreamWriter sw = new StreamWriter(file, true);
            sw.WriteLine(s);
            sw.Close();
        }

        public static List<string> GetAllAsStrings()
        {
            List<string> lines = new List<string>();
            if (File.Exists(file))
            {
                lines = File.ReadAllLines(file).ToList();
            }
            return lines;
        }

        public static List<Movie> SearchByTitleOrDirector(string query)
        {
            List<Movie> all = LoadMovies();
            List<Movie> result = new List<Movie>();

            foreach (var m in all)
            {

                if (m.Naziv.ToLower().Contains(query.ToLower()) ||
                    m.Redatelj.ToLower().Contains(query.ToLower()))
                {
                    result.Add(m);
                }
            }
            return result;
        }


        public static List<string> GetCountByGenre()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();

            foreach (Movie m in LoadMovies())
            {
                if (!stats.ContainsKey(m.Zanr))
                    stats.Add(m.Zanr, 0);

                stats[m.Zanr]++;
            }

            List<string> output = new List<string>();
            foreach (var item in stats)
            {
                output.Add(item.Key + ": " + item.Value);
            }
            return output;
        }
    }
}
