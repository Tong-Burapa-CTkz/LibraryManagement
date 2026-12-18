namespace LibraryManagementService.services;

using dtos;
using dtos.BookDtos;
using models;
using repository;
using Extenstion;

public class BookService : IBookService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<BookService> _logger;

    public BookService(
        IHttpContextAccessor httpContextAccessor,
        IBookRepository bookRepository,
        ILogger<BookService> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _bookRepository = bookRepository;
        _logger = logger;
    }

    public async Task<GetPaginationBooksResponse> GetAll(
        GetBooksRequest request)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            "Get books started. Page: {PageNumber}, PageSize: {PageSize}",
            request.PageNumber,
            request.PageSize);

        try
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var totalCount = await _bookRepository.CountAsync();

            var books = await _bookRepository.GetAllAsync(
                (pageNumber - 1) * pageSize,
                pageSize);

            var totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize);

            _logger.LogInformation(
                "Get books successful. Page: {PageNumber}, Count: {Count}",
                pageNumber,
                books.Count);

            return new GetPaginationBooksResponse
            {
                Books = books.Select(ToResponse).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = pageNumber < totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get books failed.");
            throw;
        }
    }

    public async Task<GetBookResponse?> GetById(int id)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext, 
            "Get books by id started: {BookId}", id);
        
        try
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
            {
                return null;
            }

            _logger.LogInformation(
                "Get book successful. BookId: {BookId}", id);

            return ToResponse(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Get book failed. BookId: {BookId}", id);
            throw;
        }
    }

    public async Task<BookResponse> Create(
        List<CreateBookRequest> requests)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            "Create books started. Count: {Count}", requests.Count);

        try
        {
            var isbns = requests
                .Select(r => r.ISBN.Trim())
                .ToList();

            if (isbns.Distinct().Count() != isbns.Count)
            {
                _logger.LogWarning(
                    "Create books failed: duplicate ISBNs in request.");

                throw new InvalidOperationException(
                    "Duplicate ISBNs found in the request.");
            }

            var isbnExists = await _bookRepository.IsbnExistsAsync(isbns);

            if (isbnExists)
            {
                _logger.LogWarning(
                    "Create books failed: ISBN already exists.");

                throw new InvalidOperationException(
                    "One or more books with these ISBNs already exist.");
            }

            var books = requests.Select(request => new Book
            {
                ISBN = request.ISBN.Trim(),
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Publisher = request.Publisher.Trim(),
                PublicationYear = request.PublicationYear,
                Category = request.Category.Trim(),
                ShelfLocation = request.ShelfLocation.Trim(),
                TotalCopies = request.TotalCopies,
                AvailableCopies = request.TotalCopies,
                CreatedBy = _httpContextAccessor.HttpContext.User.Identity.Name,
                UpdatedBy = _httpContextAccessor.HttpContext.User.Identity.Name,
            }).ToList();

            _bookRepository.AddRange(books);

            await _bookRepository.SaveChangesAsync();

            _logger.LogInformation(
                "Create books successful. Count: {Count}", books.Count);

            return new BookResponse
            {
                Message = "Books created successfully.",
                BookNames = books.Select(b => b.Title).ToList()
            };
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create books failed.");
            throw;
        }
    }

    public async Task<BookResponse?> Update(
        int id,
        UpdateBookRequest request)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext, 
            "Update book started. BookId: {BookId}", id);

        try
        {
            var book = await _bookRepository.GetByIdAsync(
                id,
                asNoTracking: false);

            if (book == null)
            {
                _logger.LogWarning(
                    "Update book failed: book not found. BookId: {BookId}",
                    id);

                return null;
            }

            var isbn = request.ISBN.Trim();

            var isbnExists = await _bookRepository.IsbnExistsAsync(
                isbn,
                id);

            if (isbnExists)
            {
                _logger.LogWarning(
                    "Update book failed: ISBN already exists. BookId: {BookId}",
                    id);

                throw new InvalidOperationException(
                    "A book with this ISBN already exists.");
            }

            var borrowedCopies =
                book.TotalCopies - book.AvailableCopies;

            if (request.TotalCopies < borrowedCopies)
            {
                _logger.LogWarning(
                    "Update book failed: total copies below borrowed copies. BookId: {BookId}",
                    id);

                throw new InvalidOperationException(
                    $"Cannot reduce total copies below {borrowedCopies}. " +
                    "Some copies are currently borrowed.");
            }

            book.ISBN = isbn;
            book.Title = request.Title.Trim();
            book.Author = request.Author.Trim();
            book.Publisher = request.Publisher.Trim();
            book.PublicationYear = request.PublicationYear;
            book.Category = request.Category.Trim();
            book.ShelfLocation = request.ShelfLocation.Trim();

            book.TotalCopies = request.TotalCopies;
            book.AvailableCopies = request.TotalCopies - borrowedCopies;
            book.UpdatedAt = DateTime.UtcNow;
            book.UpdatedBy = _httpContextAccessor.HttpContext.User.Identity.Name;

            await _bookRepository.SaveChangesAsync();

            _logger.LogInformation(
                "Update book successful. BookId: {BookId}", id);

            return new BookResponse
            {
                Message = "Book updated successfully.",
                BookNames = new List<string> { book.Title }
            };
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Update book failed. BookId: {BookId}", id);
            throw;
        }
    }

    public async Task<BookResponse?> Delete(int id)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext, 
            "Delete book started. BookId: {BookId}", id);

        try
        {
            var book = await _bookRepository.GetByIdAsync(
                id,
                asNoTracking: false);

            if (book == null)
            {
                _logger.LogWarning(
                    "Delete book failed: book not found. BookId: {BookId}",
                    id);

                return null;
            }

            var bookName = book.Title;

            book.IsDeleted = true;
            book.UpdatedAt = DateTime.UtcNow;

            await _bookRepository.SaveChangesAsync();

            _logger.LogInformation(
                "Delete book successful. BookId: {BookId}", id);

            return new BookResponse
            {
                Message = "Book deleted successfully.",
                BookNames = new List<string> { bookName }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Delete book failed. BookId: {BookId}", id);
            throw;
        }
    }

    public async Task<GetPaginationBooksResponse> Search(
        SearchBooksRequest request)
    {
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,"Search books started.");
        
        _logger.LogInformation(
            "Title: {Title}, Author: {Author}, ISBN: {ISBN}, Category: {Category}, IsAvailable: {IsAvailable}",
            request.Title ?? "Not specified",
            request.Author ?? "Not specified",
            request.ISBN ?? "Not specified",
            request.Category ?? "Not specified",
            request.IsAvailable?.ToString() ?? "Not specified");

        try
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var totalCount = await _bookRepository.CountSearchAsync(request);

            var books = await _bookRepository.SearchAsync(
                request,
                (pageNumber - 1) * pageSize,
                pageSize);

            var totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize);

            _logger.LogInformation(
                "Search books successful. Count: {Count}",
                books.Count);

            return new GetPaginationBooksResponse
            {
                Books = books.Select(ToResponse).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = pageNumber < totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search books failed.");
            throw;
        }
    }
    
    public async Task<List<GetBookResponse>> GetDeletedBooks()
    {
        var books = await _bookRepository.GetDeletedBooksAsync();

        return books.Select(book => new GetBookResponse
        {
            Id = book.Id,
            ISBN = book.ISBN,
            Title = book.Title,
            Author = book.Author,
            Publisher = book.Publisher,
            PublicationYear = book.PublicationYear,
            Category = book.Category,
            ShelfLocation = book.ShelfLocation,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            IsAvailable = book.IsAvailable
        }).ToList();
    }
    
    public async Task<BookResponse?> Restore(int id)
    {
        var book = await _bookRepository.GetDeletedByIdAsync(id);

        if (book == null)
            return null;

        book.IsDeleted = false;
        book.UpdatedAt = DateTime.UtcNow;

        await _bookRepository.SaveChangesAsync();

        return new BookResponse
        {
            Message = "Book restored successfully.",
            BookNames = new List<string> { book.Title }
        };
    }

    private static GetBookResponse ToResponse(Book book)
    {
        return new GetBookResponse
        {
            Id = book.Id,
            ISBN = book.ISBN,
            Title = book.Title,
            Author = book.Author,
            Publisher = book.Publisher,
            PublicationYear = book.PublicationYear,
            Category = book.Category,
            ShelfLocation = book.ShelfLocation,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            IsAvailable = book.IsAvailable,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }
}
