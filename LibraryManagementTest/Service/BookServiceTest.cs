using LibraryManagementService.dtos;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementTest.Services;

using LibraryManagementService.dtos.BookDtos;
using LibraryManagementService.models;
using LibraryManagementService.repository;
using LibraryManagementService.services;
using Microsoft.Extensions.Logging;
using Moq;

[TestFixture]
public class BookServiceTests
{
    private Mock<IHttpContextAccessor> _httpContextAccessorMock = null!;
    private Mock<IBookRepository> _bookRepositoryMock = null!;
    private BookService _bookService = null!;

    [SetUp]
    public void SetUp()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _bookRepositoryMock = new Mock<IBookRepository>();

        _bookService = new BookService(
            _httpContextAccessorMock.Object,
            _bookRepositoryMock.Object,
            Mock.Of<ILogger<BookService>>()
        );
    }

    private static Book CreateBook(
        int id = 1,
        string title = "Clean Code",
        string isbn = "ISBN001")
    {
        return new Book
        {
            Id = id,
            ISBN = isbn,
            Title = title,
            Author = "Robert Martin",
            Publisher = "Prentice Hall",
            PublicationYear = 2008,
            Category = "Programming",
            ShelfLocation = "A1",
            TotalCopies = 5,
            AvailableCopies = 3,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    private static CreateBookRequest CreateRequest(
        string isbn = "ISBN001",
        string title = "Clean Code")
    {
        return new CreateBookRequest
        {
            ISBN = isbn,
            Title = title,
            Author = "Robert Martin",
            Publisher = "Prentice Hall",
            PublicationYear = 2008,
            Category = "Programming",
            ShelfLocation = "A1",
            TotalCopies = 5
        };
    }

    private static UpdateBookRequest UpdateRequest(
        string isbn = "ISBN001",
        string title = "Updated Book",
        int totalCopies = 5)
    {
        return new UpdateBookRequest
        {
            ISBN = isbn,
            Title = title,
            Author = "Updated Author",
            Publisher = "Updated Publisher",
            PublicationYear = 2025,
            Category = "Programming",
            ShelfLocation = "B1",
            TotalCopies = totalCopies
        };
    }

    // =========================
    // GetAll
    // =========================

    [Test]
    public async Task GetAll_ShouldReturnBooks_WhenBooksExist()
    {
        var books = new List<Book>
        {
            CreateBook(1, "Clean Code", "ISBN001"),
            CreateBook(2, "Clean Architecture", "ISBN002")
        };

        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ReturnsAsync(2);

        _bookRepositoryMock
            .Setup(x => x.GetAllAsync(0, 10))
            .ReturnsAsync(books);

        var result = await _bookService.GetAll(
            new GetBooksRequest
            {
                PageNumber = 1,
                PageSize = 10
            });

        Assert.Multiple(() =>
        {
            Assert.That(result.Books, Has.Count.EqualTo(2));
            Assert.That(result.PageNumber, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
            Assert.That(result.TotalCount, Is.EqualTo(2));
            Assert.That(result.TotalPages, Is.EqualTo(1));
            Assert.That(result.HasNextPage, Is.False);
            Assert.That(result.Books[0].Title, Is.EqualTo("Clean Code"));
        });
    }

    [Test]
    public async Task GetAll_ShouldReturnEmptyList_WhenNoBooksExist()
    {
        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ReturnsAsync(0);

        _bookRepositoryMock
            .Setup(x => x.GetAllAsync(0, 10))
            .ReturnsAsync(new List<Book>());

        var result = await _bookService.GetAll(
            new GetBooksRequest
            {
                PageNumber = 1,
                PageSize = 10
            });

        Assert.Multiple(() =>
        {
            Assert.That(result.Books, Is.Empty);
            Assert.That(result.TotalCount, Is.EqualTo(0));
            Assert.That(result.TotalPages, Is.EqualTo(0));
            Assert.That(result.HasNextPage, Is.False);
        });
    }

    [Test]
    public async Task GetAll_ShouldCalculateNextPage_WhenMoreBooksExist()
    {
        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ReturnsAsync(25);

        _bookRepositoryMock
            .Setup(x => x.GetAllAsync(10, 10))
            .ReturnsAsync(new List<Book> { CreateBook() });

        var result = await _bookService.GetAll(
            new GetBooksRequest
            {
                PageNumber = 2,
                PageSize = 10
            });

        Assert.Multiple(() =>
        {
            Assert.That(result.PageNumber, Is.EqualTo(2));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.HasNextPage, Is.True);
        });
    }

    [Test]
    public async Task GetAll_ShouldUseMinimumPageNumber_WhenPageNumberIsInvalid()
    {
        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ReturnsAsync(1);

        _bookRepositoryMock
            .Setup(x => x.GetAllAsync(0, 10))
            .ReturnsAsync(new List<Book>());

        var result = await _bookService.GetAll(
            new GetBooksRequest
            {
                PageNumber = 0,
                PageSize = 10
            });

        Assert.That(result.PageNumber, Is.EqualTo(1));
    }

    [Test]
    public async Task GetAll_ShouldLimitPageSizeTo100()
    {
        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ReturnsAsync(0);

        _bookRepositoryMock
            .Setup(x => x.GetAllAsync(0, 100))
            .ReturnsAsync(new List<Book>());

        var result = await _bookService.GetAll(
            new GetBooksRequest
            {
                PageNumber = 1,
                PageSize = 500
            });

        Assert.That(result.PageSize, Is.EqualTo(100));

        _bookRepositoryMock.Verify(
            x => x.GetAllAsync(0, 100),
            Times.Once);
    }

    [Test]
    public void GetAll_ShouldThrow_WhenRepositoryFails()
    {
        _bookRepositoryMock
            .Setup(x => x.CountAsync())
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(async () =>
            await _bookService.GetAll(
                new GetBooksRequest
                {
                    PageNumber = 1,
                    PageSize = 10
                }));
    }

    // =========================
    // GetById
    // =========================

    [Test]
    public async Task GetById_ShouldReturnBook_WhenBookExists()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, true))
            .ReturnsAsync(book);

        var result = await _bookService.GetById(1);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Title, Is.EqualTo("Clean Code"));
            Assert.That(result.ISBN, Is.EqualTo("ISBN001"));
        });
    }

    [Test]
    public async Task GetById_ShouldReturnNull_WhenBookDoesNotExist()
    {
        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(999, true))
            .ReturnsAsync((Book?)null);

        var result = await _bookService.GetById(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void GetById_ShouldThrow_WhenRepositoryFails()
    {
        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, true))
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(
            async () => await _bookService.GetById(1));
    }

    // =========================
    // Create
    // =========================

    [Test]
    public async Task Create_ShouldCreateBooks_WhenRequestsAreValid()
    {
        var requests = new List<CreateBookRequest>
        {
            CreateRequest("ISBN001", "Clean Code"),
            CreateRequest("ISBN002", "Clean Architecture")
        };

        List<Book>? addedBooks = null;

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync(
                It.IsAny<List<string>>()))
            .ReturnsAsync(false);

        _bookRepositoryMock
            .Setup(x => x.AddRange(It.IsAny<List<Book>>()))
            .Callback<List<Book>>(books => addedBooks = books);
        

        var result = await _bookService.Create(requests);

        Assert.Multiple(() =>
        {
            Assert.That(result.Message, Is.EqualTo("Books created successfully."));
            Assert.That(result.BookNames, Has.Count.EqualTo(2));
            Assert.That(addedBooks, Is.Not.Null);
            Assert.That(addedBooks!, Has.Count.EqualTo(2));
            Assert.That(addedBooks![0].AvailableCopies, Is.EqualTo(5));
            Assert.That(addedBooks[0].TotalCopies, Is.EqualTo(5));
        });

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public void Create_ShouldThrow_WhenDuplicateISBNsExistInRequest()
    {
        var requests = new List<CreateBookRequest>
        {
            CreateRequest("ISBN001", "Clean Code"),
            CreateRequest("ISBN001", "Another Book")
        };

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _bookService.Create(requests));

        _bookRepositoryMock.Verify(
            x => x.IsbnExistsAsync(It.IsAny<List<string>>()),
            Times.Never);

        _bookRepositoryMock.Verify(
            x => x.AddRange(It.IsAny<List<Book>>()),
            Times.Never);
    }

    [Test]
    public void Create_ShouldThrow_WhenISBNAlreadyExists()
    {
        var requests = new List<CreateBookRequest>
        {
            CreateRequest("ISBN001")
        };

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync(
                It.IsAny<List<string>>()))
            .ReturnsAsync(true);

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _bookService.Create(requests));

        _bookRepositoryMock.Verify(
            x => x.AddRange(It.IsAny<List<Book>>()),
            Times.Never);
    }

    [Test]
    public void Create_ShouldThrow_WhenSaveChangesFails()
    {
        var requests = new List<CreateBookRequest>
        {
            CreateRequest()
        };

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync(
                It.IsAny<List<string>>()))
            .ReturnsAsync(false);

        _bookRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(
            async () => await _bookService.Create(requests));
    }

    // =========================
    // Update
    // =========================

    [Test]
    public async Task Update_ShouldUpdateBook_WhenRequestIsValid()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync("ISBN002", 1))
            .ReturnsAsync(false);

        var result = await _bookService.Update(
            1,
            UpdateRequest("ISBN002", "Updated Book", 10));

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Message, Is.EqualTo("Book updated successfully."));
            Assert.That(book.ISBN, Is.EqualTo("ISBN002"));
            Assert.That(book.Title, Is.EqualTo("Updated Book"));
            Assert.That(book.TotalCopies, Is.EqualTo(10));
            Assert.That(book.AvailableCopies, Is.EqualTo(8));
        });

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public async Task Update_ShouldReturnNull_WhenBookDoesNotExist()
    {
        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(999, false))
            .ReturnsAsync((Book?)null);

        var result = await _bookService.Update(
            999,
            UpdateRequest());

        Assert.That(result, Is.Null);

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Test]
    public void Update_ShouldThrow_WhenISBNAlreadyExists()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync("ISBN002", 1))
            .ReturnsAsync(true);

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _bookService.Update(
                1,
                UpdateRequest("ISBN002")));

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Test]
    public void Update_ShouldThrow_WhenTotalCopiesBelowBorrowedCopies()
    {
        var book = CreateBook();

        // 5 total copies - 3 available = 2 borrowed copies.

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync("ISBN001", 1))
            .ReturnsAsync(false);

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _bookService.Update(
                1,
                UpdateRequest("ISBN001", "Updated Book", 1)));

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Test]
    public void Update_ShouldThrow_WhenSaveChangesFails()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);

        _bookRepositoryMock
            .Setup(x => x.IsbnExistsAsync("ISBN002", 1))
            .ReturnsAsync(false);

        _bookRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(
            async () => await _bookService.Update(
                1,
                UpdateRequest("ISBN002")));
    }

    // =========================
    // Delete
    // =========================

    [Test]
    public async Task Delete_ShouldSoftDeleteBook_WhenBookExists()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);
        

        var result = await _bookService.Delete(1);

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Message, Is.EqualTo("Book deleted successfully."));
            Assert.That(result.BookNames, Does.Contain("Clean Code"));
            Assert.That(book.IsDeleted, Is.True);
        });

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public async Task Delete_ShouldReturnNull_WhenBookDoesNotExist()
    {
        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(999, false))
            .ReturnsAsync((Book?)null);

        var result = await _bookService.Delete(999);

        Assert.That(result, Is.Null);

        _bookRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Test]
    public void Delete_ShouldThrow_WhenSaveChangesFails()
    {
        var book = CreateBook();

        _bookRepositoryMock
            .Setup(x => x.GetByIdAsync(1, false))
            .ReturnsAsync(book);

        _bookRepositoryMock
            .Setup(x => x.SaveChangesAsync())
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(
            async () => await _bookService.Delete(1));
    }

    // =========================
    // Search
    // =========================

    [Test]
    public async Task Search_ShouldReturnBooks_WhenBooksMatch()
    {
        var request = new SearchBooksRequest
        {
            PageNumber = 1,
            PageSize = 10
        };

        var books = new List<Book>
        {
            CreateBook(1, "Clean Code", "ISBN001"),
            CreateBook(2, "Clean Architecture", "ISBN002")
        };

        _bookRepositoryMock
            .Setup(x => x.CountSearchAsync(request))
            .ReturnsAsync(2);

        _bookRepositoryMock
            .Setup(x => x.SearchAsync(request, 0, 10))
            .ReturnsAsync(books);

        var result = await _bookService.Search(request);

        Assert.Multiple(() =>
        {
            Assert.That(result.Books, Has.Count.EqualTo(2));
            Assert.That(result.TotalCount, Is.EqualTo(2));
            Assert.That(result.PageNumber, Is.EqualTo(1));
            Assert.That(result.PageSize, Is.EqualTo(10));
            Assert.That(result.TotalPages, Is.EqualTo(1));
            Assert.That(result.HasNextPage, Is.False);
        });
    }

    [Test]
    public async Task Search_ShouldReturnEmptyList_WhenNoBooksMatch()
    {
        var request = new SearchBooksRequest
        {
            PageNumber = 1,
            PageSize = 10
        };

        _bookRepositoryMock
            .Setup(x => x.CountSearchAsync(request))
            .ReturnsAsync(0);

        _bookRepositoryMock
            .Setup(x => x.SearchAsync(request, 0, 10))
            .ReturnsAsync(new List<Book>());

        var result = await _bookService.Search(request);

        Assert.Multiple(() =>
        {
            Assert.That(result.Books, Is.Empty);
            Assert.That(result.TotalCount, Is.EqualTo(0));
            Assert.That(result.TotalPages, Is.EqualTo(0));
        });
    }

    [Test]
    public async Task Search_ShouldUseCorrectPagination()
    {
        var request = new SearchBooksRequest
        {
            PageNumber = 2,
            PageSize = 10
        };

        _bookRepositoryMock
            .Setup(x => x.CountSearchAsync(request))
            .ReturnsAsync(25);

        _bookRepositoryMock
            .Setup(x => x.SearchAsync(request, 10, 10))
            .ReturnsAsync(new List<Book> { CreateBook() });

        var result = await _bookService.Search(request);

        Assert.Multiple(() =>
        {
            Assert.That(result.PageNumber, Is.EqualTo(2));
            Assert.That(result.TotalPages, Is.EqualTo(3));
            Assert.That(result.HasNextPage, Is.True);
        });

        _bookRepositoryMock.Verify(
            x => x.SearchAsync(request, 10, 10),
            Times.Once);
    }

    [Test]
    public void Search_ShouldThrow_WhenRepositoryFails()
    {
        var request = new SearchBooksRequest
        {
            PageNumber = 1,
            PageSize = 10
        };

        _bookRepositoryMock
            .Setup(x => x.CountSearchAsync(request))
            .ThrowsAsync(new Exception("Database error"));

        Assert.ThrowsAsync<Exception>(
            async () => await _bookService.Search(request));
    }
}
