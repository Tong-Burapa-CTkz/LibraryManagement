namespace LibraryManagementService.services;

using models;

public interface IBorrowBookRepository
{
    Task<BorrowTransactions?> BorrowBooksAsync(List<int> bookIds,string userId, int borrowingPeriodDays);
    Task<List<BorrowDetails>?> ReturnBooksAsync(List<int> borrowDetailIds, string userId);
    Task<List<BorrowTransactions>> GetUserBorrowsAsync(string userId);
    Task<BorrowTransactions?> GetByIdAsync(int transactionId,string userId);
}