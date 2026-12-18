namespace LibraryManagementTest.Repository;

using LibraryManagementService.data;
using LibraryManagementService.dtos.BookDtos;
using LibraryManagementService.models;
using LibraryManagementService.repository;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class BookRepositoryTests
{
    private ApplicationDbContext _context = null!;
    private BookRepository _repository = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new BookRepository(_context);

        SeedBooks();
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    private void SeedBooks()
    {
        var books = new List<Book>
        {
            new()
            {
                Id = 1,
                Title = "Clean Code",
                Author = "Robert Martin",
                ISBN = "ISBN001",
                Category = "Programming",
                PublicationYear = 2008,
                TotalCopies = 5,
                AvailableCopies = 3,
                IsDeleted = false
            },
            new()
            {
                Id = 2,
                Title = "Clean Architecture",
                Author = "Robert Martin",
                ISBN = "ISBN002",
                Category = "Programming",
                PublicationYear = 2017,
                TotalCopies = 4,
                AvailableCopies = 0,
                IsDeleted = false
            },
            new()
            {
                Id = 3,
                Title = "The Hobbit",
                Author = "J.R.R. Tolkien",
                ISBN = "ISBN003",
                Category = "Fantasy",
                PublicationYear = 1937,
                TotalCopies = 3,
                AvailableCopies = 2,
                IsDeleted = false
            },
            new()
            {
                Id = 4,
                Title = "Deleted Book",
                Author = "Unknown",
                ISBN = "ISBN004",
                Category = "Other",
                PublicationYear = 2020,
                TotalCopies = 1,
                AvailableCopies = 1,
                IsDeleted = true
            }
        };

        _context.Books.AddRange(books);
        _context.SaveChanges();
    }

    // CountAsync

    [Test]
    public async Task CountAsync_ShouldExcludeDeletedBooks()
    {
        var result = await _repository.CountAsync();

        Assert.That(result, Is.EqualTo(3));
    }

    // GetAllAsync

    [Test]
    public async Task GetAllAsync_ShouldReturnBooksOrderedByTitle()
    {
        var result = await _repository.GetAllAsync(0, 10);

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result[0].Title, Is.EqualTo("Clean Architecture"));
            Assert.That(result[1].Title, Is.EqualTo("Clean Code"));
            Assert.That(result[2].Title, Is.EqualTo("The Hobbit"));
        });
    }

    [Test]
    public async Task GetAllAsync_ShouldApplyPagination()
    {
        var result = await _repository.GetAllAsync(0, 2);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task GetAllAsync_ShouldReturnSecondPage()
    {
        var result = await _repository.GetAllAsync(2, 2);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("The Hobbit"));
    }

    // GetByIdAsync

    [Test]
    public async Task GetByIdAsync_ShouldReturnBook_WhenBookExists()
    {
        var result = await _repository.GetByIdAsync(1);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Clean Code"));
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenBookDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenBookIsDeleted()
    {
        var result = await _repository.GetByIdAsync(4);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_ShouldTrackBook_WhenAsNoTrackingIsFalse()
    {
        var result = await _repository.GetByIdAsync(1, false);

        Assert.That(result, Is.Not.Null);
        Assert.That(_context.Entry(result!).State, Is.EqualTo(EntityState.Unchanged));
    }

    // IsbnExistsAsync

    [Test]
    public async Task IsbnExistsAsync_ShouldReturnTrue_WhenAnyIsbnExists()
    {
        var result = await _repository.IsbnExistsAsync(
            new List<string> { "ISBN001", "ISBN999" });

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task IsbnExistsAsync_ShouldReturnFalse_WhenNoIsbnExists()
    {
        var result = await _repository.IsbnExistsAsync(
            new List<string> { "ISBN999", "ISBN888" });

        Assert.That(result, Is.False);
    }

    [Test]
    public async Task IsbnExistsAsync_ShouldReturnTrue_WhenIsbnExistsForAnotherBook()
    {
        var result = await _repository.IsbnExistsAsync("ISBN001", 2);

        Assert.That(result, Is.True);
    }

    [Test]
    public async Task IsbnExistsAsync_ShouldReturnFalse_WhenIsbnBelongsToExcludedBook()
    {
        var result = await _repository.IsbnExistsAsync("ISBN001", 1);

        Assert.That(result, Is.False);
    }

    // AddRange and SaveChangesAsync

    [Test]
    public async Task AddRange_ShouldAddBooks()
    {
        var books = new List<Book>
        {
            new()
            {
                Id = 5,
                Title = "Refactoring",
                Author = "Martin Fowler",
                ISBN = "ISBN005",
                Category = "Programming",
                PublicationYear = 2018,
                TotalCopies = 2,
                AvailableCopies = 2,
                IsDeleted = false
            }
        };

        _repository.AddRange(books);
        await _repository.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(5);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Refactoring"));
    }

    // SearchAsync

    [Test]
    public async Task SearchAsync_ShouldFilterByTitle()
    {
        var request = new SearchBooksRequest
        {
            Title = "Clean"
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task SearchAsync_ShouldFilterByAuthor()
    {
        var request = new SearchBooksRequest
        {
            Author = "Robert Martin"
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task SearchAsync_ShouldFilterByISBN()
    {
        var request = new SearchBooksRequest
        {
            ISBN = "ISBN001"
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].ISBN, Is.EqualTo("ISBN001"));
    }

    [Test]
    public async Task SearchAsync_ShouldFilterByCategory()
    {
        var request = new SearchBooksRequest
        {
            Category = "Fantasy"
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Title, Is.EqualTo("The Hobbit"));
    }

    [Test]
    public async Task SearchAsync_ShouldReturnAvailableBooks()
    {
        var request = new SearchBooksRequest
        {
            IsAvailable = true
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result, Is.All.Matches<Book>(b => b.AvailableCopies > 0));
    }

    [Test]
    public async Task SearchAsync_ShouldReturnUnavailableBooks()
    {
        var request = new SearchBooksRequest
        {
            IsAvailable = false
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].AvailableCopies, Is.EqualTo(0));
    }

    [Test]
    public async Task SearchAsync_ShouldSortByTitleDescending()
    {
        var request = new SearchBooksRequest
        {
            SortBy = "Title",
            SortDescending = true
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result[0].Title, Is.EqualTo("The Hobbit"));
        Assert.That(result[2].Title, Is.EqualTo("Clean Architecture"));
    }

    [Test]
    public async Task SearchAsync_ShouldSortByPublicationYearAscending()
    {
        var request = new SearchBooksRequest
        {
            SortBy = "PublicationYear",
            SortDescending = false
        };

        var result = await _repository.SearchAsync(request, 0, 10);

        Assert.That(result[0].PublicationYear, Is.EqualTo(1937));
        Assert.That(result[2].PublicationYear, Is.EqualTo(2017));
    }

    [Test]
    public async Task SearchAsync_ShouldApplyPagination()
    {
        var request = new SearchBooksRequest();

        var result = await _repository.SearchAsync(request, 0, 2);

        Assert.That(result, Has.Count.EqualTo(2));
    }

    // CountSearchAsync

    [Test]
    public async Task CountSearchAsync_ShouldReturnFilteredCount()
    {
        var request = new SearchBooksRequest
        {
            Category = "Programming"
        };

        var result = await _repository.CountSearchAsync(request);

        Assert.That(result, Is.EqualTo(2));
    }

    [Test]
    public async Task CountSearchAsync_ShouldExcludeDeletedBooks()
    {
        var request = new SearchBooksRequest();

        var result = await _repository.CountSearchAsync(request);

        Assert.That(result, Is.EqualTo(3));
    }
}
