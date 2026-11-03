using Books.DTO;
using Books.DTO.Requests;
using Books.Models;

namespace Books.Helper;

public static class Mapper
{

    public static BookDTO MapBookToBookDTO(this Book book)
    {
        return new BookDTO
        {
            Id = book.Id,
            UserId = book.UserId,
            Title = book.Title,
            Author = new AuthorDTO
            {
                AuthorId = book.Author?.Id ?? 1,
                FirstName = book.Author?.FirstName ?? "Unknown",
                LastName = book.Author?.LastName ?? "Unknown",
                Birth = book.Author?.Birth ?? null,
                WebUrl = book.Author?.WebUrl ?? null,

            },
            Genre = new GenreDTO
            {
                GenreId = book.Genre?.Id ?? 6, // 6 is Unknown genre in the db
                Name = book.Genre?.Name ?? "Unknown",
            },
            Series = book.Series,
            StartedReading = book.StartedReading,
            EndedReading = book.EndedReading,
            Pages = book.Pages,
            ReleaseYear = book.ReleaseYear,
            Hex = book.Hex,
        };
    }

    public static Book MapBookRequestToBook(int userID, AddBookRequest req, int authorId, int genreId)
    {
        return new Book
        {
            UserId = userID,
            Title = req.Title,
            AuthorId = authorId,
            GenreId = genreId,
            Series = req.Series,
            Pages = req.Pages,
            ReleaseYear = req.ReleaseYear,
            StartedReading = req.StartedReading,
            EndedReading = req.EndedReading,
        };
    }


    // Authors
    public static AuthorDTO MapAuthorToAuthorDTO(this Author author)
    {
        return new AuthorDTO
        {
            AuthorId = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            Birth = author.Birth,
            WebUrl = author.WebUrl,
        };
    }

    // Genres
    public static GenreDTO MapGenreToGenreDTO(this Genre genre)
    {
        return new GenreDTO
        {
            GenreId = genre.Id,
            Name = genre.Name,
        };
    }

}
