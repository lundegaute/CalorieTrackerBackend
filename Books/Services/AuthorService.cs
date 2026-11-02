using Books.DTO;
using Books.Helper;
using Books.Repository;
using Shared.DTO;

namespace Books.Services;

public class AuthorService(AuthorRepository authorRepository)
{
    private readonly AuthorRepository _authorRepository = authorRepository;

    public async Task<ApiResponse<List<AuthorDTO>>> GetAuthors()
    {
        var authors = await _authorRepository.GetAuthorsAsync();
        var authorsDTO = authors.Select(a => a.MapAuthorToAuthorDTO()).ToList();

        return ApiResponse<List<AuthorDTO>>.Success(authorsDTO, 200);
    }
}
