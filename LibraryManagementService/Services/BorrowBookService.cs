namespace LibraryManagementService.services;

using dtos.BorrowDtos;
using models;
using Microsoft.AspNetCore.Identity;
using Extenstion;

public class BorrowBookService : IBorrowBookService
{
    private readonly IBorrowBookRepository _borrowBookRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly ILogger<BorrowBookService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BorrowBookService(
        IBorrowBookRepository borrowBookRepository,
        UserManager<AppUser> userManager,
        ILogger<BorrowBookService> logger,
        IHttpContextAccessor httpContextAccessor)
    {
        _borrowBookRepository = borrowBookRepository;
        _userManager = userManager;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<BorrowBookResponse?> BorrowBooksAsync(
        List<int> bookIds,
        string userId)
    {
        
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            "Borrow books started. Count: {Count}, BookIds: {BookIds}",
            bookIds.Count,
            string.Join(", ", bookIds));

        try
        {
            if (bookIds.Count == 0)
                throw new InvalidOperationException(
                    "At least one book is required.");

            if (bookIds.Any(id => id <= 0))
                throw new InvalidOperationException(
                    "Book IDs must be greater than zero.");

            if (bookIds.Distinct().Count() != bookIds.Count)
                throw new InvalidOperationException(
                    "Duplicate book IDs are not allowed.");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new InvalidOperationException("User not found.");

            var transaction = await _borrowBookRepository.BorrowBooksAsync(
                bookIds,
                userId,
                user.BorrowingPeriodDays);

            if (transaction == null)
                return null;

            _logger.LogInformation(
                "Borrow books successful. TransactionId: {TransactionId}",
                transaction.Id);

            return new BorrowBookResponse()
            {
                Message = "Books borrowed successfully.",
                TransactionId = transaction.Id,
                BorrowedAt = transaction.BorrowedAt,
                DueDate = transaction.DueDate,
                BookNames = transaction.BorrowDetails
                    .Select(d => d.Book.Title)
                    .ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Borrow books failed.");
            throw;
        }
    }

    
    public async Task<List<BorrowBookResponse>?> ReturnBooksAsync(
        List<int> borrowDetailIds,
        string userId)
    {
        
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            "Return books started. Count: {Count}, BookIds: {BookIds}",
            borrowDetailIds.Count,
            string.Join(", ", borrowDetailIds));
        
        if (borrowDetailIds.Count == 0)
            throw new InvalidOperationException(
                "At least one book is required.");

        if (borrowDetailIds.Any(id => id <= 0))
            throw new InvalidOperationException(
                "Borrow detail IDs must be greater than zero.");

        if (borrowDetailIds.Distinct().Count() != borrowDetailIds.Count)
            throw new InvalidOperationException(
                "Duplicate borrow detail IDs are not allowed.");

        var details = await _borrowBookRepository.ReturnBooksAsync(
            borrowDetailIds,
            userId);

        if (details == null)
            return null;

        return details.Select(detail => new BorrowBookResponse()
        {
            Message = "Book returned successfully.",
            TransactionId = detail.BorrowTransactionId,
            BorrowedAt = detail.BorrowTransaction.BorrowedAt,
            DueDate = detail.BorrowTransaction.DueDate,
            BookNames = new List<string>
            {
                detail.Book.Title
            }
        }).ToList();
    }

    
    public async Task<List<GetBorrowBookResponse>> GetUserBorrowsAsync(
        string userId)
    {

        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            "Get user: {userId} borrows started ",
            userId
        );
        
        var borrowTransactions =
            await _borrowBookRepository.GetUserBorrowsAsync(userId);

        return borrowTransactions
            .SelectMany(ToResponses)
            .ToList();
    }

    public async Task<List<GetBorrowBookResponse>?> GetByIdAsync(
        int transactionId,
        string userId)
    {
        
        _logger.LogUserInformation(
            _httpContextAccessor.HttpContext,
            $"Get borrows by transaction id started, transaction: {transactionId} userId: {userId}",
            transactionId,
            userId
        );
        
        var transaction = await _borrowBookRepository.GetByIdAsync(
            transactionId,
            userId);

        if (transaction == null)
            return null;

        return ToResponses(transaction).ToList();
    }

    private static IEnumerable<GetBorrowBookResponse> ToResponses(
        BorrowTransactions transaction)
    {
        return transaction.BorrowDetails.Select(detail =>
            new GetBorrowBookResponse()
            {
                TransactionId = transaction.Id,
                BorrowDetailId = detail.Id,
                BookId = detail.BookId,
                BookTitle = detail.Book.Title,
                UserId = transaction.UserId,
                UserName = transaction.User.FullName,
                BorrowedAt = transaction.BorrowedAt,
                DueDate = transaction.DueDate,
                ReturnedAt = detail.ReturnedAt,
                Status = detail.Status
            });
    }
}