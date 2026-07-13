using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Linq;

namespace BusinessLogicLayer.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDb _context;

        public MovieRepository(AppDb context)
        {
            _context = context;
        }

        public IEnumerable<Movies> GetAllMovies() => _context.Movies.ToList();

        public Movies GetMovieById(int id) => _context.Movies.Find(id);

        public void AddMovie(Movies movie)
        {
            _context.Movies.Add(movie);
            _context.SaveChanges();
        }

        public void UpdateMovie(Movies movie)
        {
            _context.Movies.Update(movie);
            _context.SaveChanges();
        }

        public void DeleteMovie(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }
        }
    }
}
