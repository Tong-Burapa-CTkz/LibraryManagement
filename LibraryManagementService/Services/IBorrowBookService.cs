namespace LibraryManagementService.services;

using dtos.BorrowDtos;

public interface IBorrowBookService
{
    Task<BorrowBookResponse?> BorrowBooksAsync(List<int> bookIds, string userId);

    Task<List<BorrowBookResponse>?> ReturnBooksAsync(List<int> borrowDetailIds, string userId);
    
    Task<List<GetBorrowBookResponse>> GetUserBorrowsAsync(string userId);

    Task<List<GetBorrowBookResponse>?> GetByIdAsync(int transactionId, string userId);
}