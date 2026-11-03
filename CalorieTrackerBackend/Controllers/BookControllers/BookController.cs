#if HAS_BOOKS
using Books.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Books.DTO;
using Books.DTO.Requests;


namespace CalorieTracker.Controllers.BookControllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookController : ControllerBase
{
    private readonly BookService _bookService;
    private readonly AuthorService _authorService;
    private readonly GenreService _genreService;

    public BookController(BookService bookService, AuthorService authorService, GenreService genreService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _genreService = genreService;
    }


    [HttpGet("GetBooks")]
    public async Task<ActionResult<ApiResponse<List<BookDTO>>>> GetBooks()
    {
        var userID = User.GetUserId();
        var books = await _bookService.GetBooks(userID);
        return Ok(books);
    }

    [HttpPost("Add")]
    public async Task<ActionResult<ApiResponse<string>>> AddBook([FromBody] AddBookRequest req)
    {
        var userID = User.GetUserId();
        var res = await _bookService.AddBook(userID, req);

        if (res.StatusCode == 404)
            return NotFound(res);
        if (res.StatusCode == 400)
            return BadRequest(res);
        return Ok(res);
    }

    [HttpPut("Update")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateBook([FromBody] UpdateBookRequest req)
    {
        var userID = User.GetUserId();
        var res = await _bookService.UpdateBook(userID, req);

        if (res.StatusCode == 404)
            return NotFound(res);
        return Ok(res);
    }

    [HttpDelete("Delete")]
    public async Task<ActionResult<ApiResponse<string>>> DeleteBook()
    {
        var userID = User.GetUserId();
        var books = await _bookService.GetBooks(userID);

        return Ok(books);
    }

    [HttpPut("UpdateHex")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateBookHexColor([FromBody] List<UpdateBookColorRequest> reqs)
    {
        var userID = User.GetUserId();
        var res = await _bookService.UpdateBookColor(userID, reqs);
        if (res.StatusCode == 404)
            return NotFound(res);
        return Ok(res);
    }



    // Authors & Genres
    [HttpGet("GetAuthors")]
    public async Task<ActionResult<ApiResponse<List<AuthorDTO>>>> GetAuthors()
    {
        var res = await _authorService.GetAuthors();
        return Ok(res);
    }

    [HttpGet("GetGenres")]
    public async Task<ActionResult<ApiResponse<List<GenreDTO>>>> GetGenres()
    {
        var res = await _genreService.GetGenres();
        return Ok(res);
    }

}

#endif