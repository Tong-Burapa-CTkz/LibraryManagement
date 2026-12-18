namespace LibraryManagementService.repositories;

using data;
using models;
using services;
using Microsoft.EntityFrameworkCore;

public class BorrowBookRepository : IBorrowBookRepository
{
    private readonly ApplicationDbContext _context;

    public BorrowBookRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BorrowTransactions?> BorrowBooksAsync(
        List<int> bookIds,
        string userId,
        int borrowingPeriodDays)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var books = await _context.Books
            .Where(b => bookIds.Contains(b.Id) && !b.IsDeleted)
            .ToListAsync();

        if (books.Count != bookIds.Count)
            return null;

        foreach (var bookId in bookIds)
        {
            var affectedRows = await _context.Books
                .Where(b =>
                    b.Id == bookId &&
                    !b.IsDeleted &&
                    b.AvailableCopies > 0)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        b => b.AvailableCopies,
                        b => b.AvailableCopies - 1));

            if (affectedRows == 0)
            {
                throw new InvalidOperationException(
                    $"Book with ID {bookId} is unavailable.");
            }
        }

        var borrowedAt = DateTime.UtcNow;

        var borrowTransaction = new BorrowTransactions
        {
            UserId = userId,
            BorrowedAt = borrowedAt,
            DueDate = borrowedAt.AddDays(borrowingPeriodDays),
            Status = "Borrowed"
        };

        foreach (var bookId in bookIds)
        {
            borrowTransaction.BorrowDetails.Add(new BorrowDetails
            {
                BookId = bookId,
                Status = "Borrowed"
            });
        }

        _context.BorrowTransactions.Add(borrowTransaction);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        // Load book information for the response.
        return await _context.BorrowTransactions
            .AsNoTracking()
            .Include(t => t.BorrowDetails)
                .ThenInclude(d => d.Book)
            .FirstOrDefaultAsync(t => t.Id == borrowTransaction.Id);
    }


    public async Task<List<BorrowDetails>?> ReturnBooksAsync(
        List<int> borrowDetailIds,
        string userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var details = await _context.BorrowDetails
            .Include(d => d.BorrowTransaction)
            .Where(d => borrowDetailIds.Contains(d.Id))
            .ToListAsync();

        if (details.Count != borrowDetailIds.Count)
            return null;

        if (details.Any(d => d.BorrowTransaction.UserId != userId))
            throw new UnauthorizedAccessException(
                "You cannot return another user's book.");

        if (details.Any(d => d.Status != "Borrowed"))
            throw new InvalidOperationException(
                "One or more books have already been returned.");

        var returnedAt = DateTime.UtcNow;

        foreach (var detail in details)
        {
            detail.Status = "Returned";
            detail.ReturnedAt = returnedAt;

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == detail.BookId);

            if (book == null)
                throw new InvalidOperationException(
                    $"Book with ID {detail.BookId} was not found.");

            book.AvailableCopies++;
        }

        await _context.SaveChangesAsync();

        var transactionIds = details
            .Select(d => d.BorrowTransactionId)
            .Distinct()
            .ToList();

        foreach (var transactionId in transactionIds)
        {
            var hasRemainingBooks = await _context.BorrowDetails
                .AnyAsync(d =>
                    d.BorrowTransactionId == transactionId &&
                    d.Status == "Borrowed");

            if (!hasRemainingBooks)
            {
                var borrowTransaction = await _context.BorrowTransactions
                    .FindAsync(transactionId);

                if (borrowTransaction != null)
                    borrowTransaction.Status = "Returned";
            }
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return await _context.BorrowDetails
            .AsNoTracking()
            .Include(d => d.Book)
            .Include(d => d.BorrowTransaction)
            .Where(d => borrowDetailIds.Contains(d.Id))
            .ToListAsync();
    }

    public async Task<List<BorrowTransactions>> GetUserBorrowsAsync(
        string userId)
    {
        return await _context.BorrowTransactions
            .AsNoTracking()
            .Include(t => t.User)
            .Include(t => t.BorrowDetails)
                .ThenInclude(d => d.Book)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.BorrowedAt)
            .ToListAsync();
    }

    public async Task<BorrowTransactions?> GetByIdAsync(
        int transactionId,
        string userId)
    {
        return await _context.BorrowTransactions
            .AsNoTracking()
            .Include(t => t.User)
            .Include(t => t.BorrowDetails)
                .ThenInclude(d => d.Book)
            .FirstOrDefaultAsync(t =>
                t.Id == transactionId &&
                t.UserId == userId);
    }
}