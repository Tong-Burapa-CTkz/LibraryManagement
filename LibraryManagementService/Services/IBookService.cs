
namespace LibraryManagementService.services;

using dtos;
using dtos.BookDtos;

public interface IBookService
{
    Task<GetPaginationBooksResponse> GetAll(GetBooksRequest request);
    Task<GetBookResponse?> GetById(int id);
    Task<BookResponse> Create(List<CreateBookRequest> requests);
    Task<BookResponse?> Update(int id, UpdateBookRequest request);
    Task<BookResponse?> Delete(int id);
    Task<GetPaginationBooksResponse> Search(SearchBooksRequest request);
    Task<List<GetBookResponse>> GetDeletedBooks();
    Task<BookResponse?> Restore(int id);
}