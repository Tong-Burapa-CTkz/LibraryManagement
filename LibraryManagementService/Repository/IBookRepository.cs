namespace LibraryManagementService.repository;

using dtos.BookDtos;
using models;

public interface IBookRepository
{
    Task<int> CountAsync();
    Task<List<Book>> GetAllAsync(int skip, int take);
    Task<Book?> GetByIdAsync(int id, bool asNoTracking = true);
    Task<bool> IsbnExistsAsync(List<string> isbns);
    Task<bool> IsbnExistsAsync(string isbn, int excludeBookId);
    void AddRange(List<Book> books);
    Task<int> CountSearchAsync(SearchBooksRequest request);
    Task<List<Book>> SearchAsync(
        SearchBooksRequest request,
        int skip,
        int take);
    Task SaveChangesAsync();
    Task<List<Book>> GetDeletedBooksAsync();
    Task<Book?> GetDeletedByIdAsync(int id);
}
