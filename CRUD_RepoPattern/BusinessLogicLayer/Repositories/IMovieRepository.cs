using BusinessLogicLayer.Models;
using System.Collections.Generic;

namespace BusinessLogicLayer.Repositories
{
    public interface IMovieRepository
    {
        IEnumerable<Movies> GetAllMovies();
        Movies GetMovieById(int id);
        void AddMovie(Movies movie);
        void UpdateMovie(Movies movie);
        void DeleteMovie(int id);
    }
}
