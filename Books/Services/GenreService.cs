using Books.DTO;
using Books.Helper;
using Books.Repository;
using Shared.DTO;

namespace Books.Services;

public class GenreService(GenreRepository genreRepository)
{
    private readonly GenreRepository _genreRepository = genreRepository;

    public async Task<ApiResponse<List<GenreDTO>>> GetGenres()
    {
        var genres = await _genreRepository.GetGenresAsync();
        var genresDTO = genres.Select(g => g.MapGenreToGenreDTO()).ToList();

        return ApiResponse<List<GenreDTO>>.Success(genresDTO, 200);
    }
}
