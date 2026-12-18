namespace LibraryManagementService.repository;

using data;
using dtos.BookDtos;
using models;

using Microsoft.EntityFrameworkCore;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _context;

    public BookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CountAsync()
    {
        return await _context.Books
            .CountAsync(b => !b.IsDeleted);
    }

    public async Task<List<Book>> GetAllAsync(int skip, int take)
    {
        return await _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(
        int id,
        bool asNoTracking = true)
    {
        var query = _context.Books.AsQueryable();

        if (asNoTracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(
            b => b.Id == id && !b.IsDeleted);
    }

    public async Task<bool> IsbnExistsAsync(List<string> isbns)
    {
        return await _context.Books
            .AnyAsync(b => isbns.Contains(b.ISBN));
    }

    public async Task<bool> IsbnExistsAsync(
        string isbn,
        int excludeBookId)
    {
        return await _context.Books
            .AnyAsync(b => b.ISBN == isbn && b.Id != excludeBookId);
    }

    public void AddRange(List<Book> books)
    {
        _context.Books.AddRange(books);
    }

    public async Task<int> CountSearchAsync(SearchBooksRequest request)
    {
        var query = BuildSearchQuery(request);
        return await query.CountAsync();
    }

    public async Task<List<Book>> SearchAsync(
        SearchBooksRequest request,
        int skip,
        int take)
    {
        var query = BuildSearchQuery(request);

        IOrderedQueryable<Book> orderedQuery =
            (request.SortBy ?? "Title").ToLower() switch
            {
                "title" => request.SortDescending
                    ? query.OrderByDescending(b => b.Title)
                    : query.OrderBy(b => b.Title),

                "author" => request.SortDescending
                    ? query.OrderByDescending(b => b.Author)
                    : query.OrderBy(b => b.Author),

                "isbn" => request.SortDescending
                    ? query.OrderByDescending(b => b.ISBN)
                    : query.OrderBy(b => b.ISBN),

                "publicationyear" => request.SortDescending
                    ? query.OrderByDescending(b => b.PublicationYear)
                    : query.OrderBy(b => b.PublicationYear),

                _ => query.OrderBy(b => b.Title)
            };

        return await orderedQuery
            .ThenBy(b => b.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    private IQueryable<Book> BuildSearchQuery(SearchBooksRequest request)
    {
        var query = _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(b => b.Title.Contains(request.Title));

        if (!string.IsNullOrWhiteSpace(request.Author))
            query = query.Where(b => b.Author.Contains(request.Author));

        if (!string.IsNullOrWhiteSpace(request.ISBN))
            query = query.Where(b => b.ISBN.Contains(request.ISBN));

        if (!string.IsNullOrWhiteSpace(request.Category))
            query = query.Where(b => b.Category.Contains(request.Category));

        if (request.IsAvailable.HasValue)
        {
            query = request.IsAvailable.Value
                ? query.Where(b => b.AvailableCopies > 0)
                : query.Where(b => b.AvailableCopies == 0);
        }

        return query;
    }
    
    public async Task<List<Book>> GetDeletedBooksAsync()
    {
        return await _context.Books
            .Where(b => b.IsDeleted)
            .AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<Book?> GetDeletedByIdAsync(int id)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b => b.Id == id && b.IsDeleted);
    }
}
