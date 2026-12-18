
using LibraryManagementService.data;
using LibraryManagementService.models;
using LibraryManagementService.repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTest.Repository;

[TestFixture]
public class BorrowRepositoryTests
{
    private SqliteConnection _connection = null!;
    private ApplicationDbContext _context = null!;
    private BorrowBookRepository _repository = null!;

    private const string UserId = "user-001";
    private const string OtherUserId = "user-002";

    [SetUp]
    public async Task SetUp()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);

        await _context.Database.EnsureCreatedAsync();

        _repository = new BorrowBookRepository(_context);

        _context.Users.AddRange(
            new AppUser
            {
                Id = UserId,
                UserName = "testuser"
            },
            new AppUser
            {
                Id = OtherUserId,
                UserName = "otheruser"
            });

        _context.Books.AddRange(
            CreateBook(1, "Clean Code", "ISBN001", 5, 3),
            CreateBook(2, "Clean Architecture", "ISBN002", 4, 2),
            CreateBook(3, "The Hobbit", "ISBN003", 3, 0),
            CreateBook(4, "Deleted Book", "ISBN004", 1, 1, true));

        await _context.SaveChangesAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private static Book CreateBook(
        int id,
        string title,
        string isbn,
        int totalCopies,
        int availableCopies,
        bool isDeleted = false)
    {
        return new Book
        {
            Id = id,
            Title = title,
            Author = "Test Author",
            ISBN = isbn,
            Category = "Programming",
            PublicationYear = 2020,
            TotalCopies = totalCopies,
            AvailableCopies = availableCopies,
            IsDeleted = isDeleted
        };
    }

    private BorrowTransactions CreateBorrowTransaction(
        int id,
        string userId,
        DateTime borrowedAt,
        params int[] bookIds)
    {
        var transaction = new BorrowTransactions
        {
            Id = id,
            UserId = userId,
            BorrowedAt = borrowedAt,
            DueDate = borrowedAt.AddDays(7),
            Status = "Borrowed"
        };

        foreach (var bookId in bookIds)
        {
            transaction.BorrowDetails.Add(new BorrowDetails
            {
                BookId = bookId,
                Status = "Borrowed"
            });
        }

        return transaction;
    }

    // BorrowBooksAsync

    [Test]
    public async Task BorrowBooksAsync_ShouldBorrowBooks_WhenBooksAreAvailable()
    {
        var result = await _repository.BorrowBooksAsync(
            new List<int> { 1, 2 },
            UserId,
            7);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result!.UserId, Is.EqualTo(UserId));
            Assert.That(result.Status, Is.EqualTo("Borrowed"));
            Assert.That(result.BorrowDetails, Has.Count.EqualTo(2));
            Assert.That(
                result.DueDate,
                Is.EqualTo(result.BorrowedAt.AddDays(7)));
        });

        var book1 = await _context.Books.FindAsync(1);
        var book2 = await _context.Books.FindAsync(2);

        Assert.Multiple(() =>
        {
            Assert.That(book1!.AvailableCopies, Is.EqualTo(3));
            Assert.That(book2!.AvailableCopies, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task BorrowBooksAsync_ShouldReturnNull_WhenBookDoesNotExist()
    {
        var result = await _repository.BorrowBooksAsync(
            new List<int> { 1, 999 },
            UserId,
            7);

        Assert.That(result, Is.Null);

        var book = await _context.Books.FindAsync(1);

        Assert.That(book!.AvailableCopies, Is.EqualTo(3));
    }

    [Test]
    public async Task BorrowBooksAsync_ShouldReturnNull_WhenBookIsDeleted()
    {
        var result = await _repository.BorrowBooksAsync(
            new List<int> { 4 },
            UserId,
            7);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenBookIsUnavailable()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.BorrowBooksAsync(
                new List<int> { 3 },
                UserId,
                7));
    }

    [Test]
    public async Task BorrowBooksAsync_ShouldRollback_WhenOneBookIsUnavailable()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.BorrowBooksAsync(
                new List<int> { 1, 3 },
                UserId,
                7));

        var book1 = await _context.Books.FindAsync(1);

        Assert.That(book1!.AvailableCopies, Is.EqualTo(3));

        var transactions = await _context.BorrowTransactions.ToListAsync();

        Assert.That(transactions, Is.Empty);
    }

    // ReturnBooksAsync

    [Test]
    public async Task ReturnBooksAsync_ShouldReturnBooks_WhenUserOwnsThem()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow,
            1,
            2);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var detailIds = borrowTransaction.BorrowDetails
            .Select(d => d.Id)
            .ToList();

        var result = await _repository.ReturnBooksAsync(
            detailIds,
            UserId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Has.Count.EqualTo(2));

        Assert.That(
            result,
            Is.All.Matches<BorrowDetails>(d =>
                d.Status == "Returned" &&
                d.ReturnedAt.HasValue));

        var book1 = await _context.Books.FindAsync(1);
        var book2 = await _context.Books.FindAsync(2);

        var updatedTransaction =
            await _context.BorrowTransactions.FindAsync(1);

        Assert.Multiple(() =>
        {
            Assert.That(book1!.AvailableCopies, Is.EqualTo(4));
            Assert.That(book2!.AvailableCopies, Is.EqualTo(3));
            Assert.That(updatedTransaction!.Status, Is.EqualTo("Returned"));
        });
    }

    [Test]
    public async Task ReturnBooksAsync_ShouldReturnNull_WhenDetailDoesNotExist()
    {
        var result = await _repository.ReturnBooksAsync(
            new List<int> { 999 },
            UserId);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task ReturnBooksAsync_ShouldReturnNull_WhenOneDetailDoesNotExist()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow,
            1);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var result = await _repository.ReturnBooksAsync(
            new List<int> { borrowTransaction.BorrowDetails[0].Id, 999 },
            UserId);

        Assert.That(result, Is.Null);

        var book = await _context.Books.FindAsync(1);

        Assert.That(book!.AvailableCopies, Is.EqualTo(3));
    }

    [Test]
    public async Task ReturnBooksAsync_ShouldThrow_WhenUserDoesNotOwnBook()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            OtherUserId,
            DateTime.UtcNow,
            1);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var detailId = borrowTransaction.BorrowDetails[0].Id;

        Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await _repository.ReturnBooksAsync(
                new List<int> { detailId },
                UserId));

        var book = await _context.Books.FindAsync(1);

        Assert.That(book!.AvailableCopies, Is.EqualTo(3));
    }

    [Test]
    public async Task ReturnBooksAsync_ShouldThrow_WhenBookWasAlreadyReturned()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow,
            1);

        var detail = borrowTransaction.BorrowDetails[0];
        detail.Status = "Returned";
        detail.ReturnedAt = DateTime.UtcNow;

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _repository.ReturnBooksAsync(
                new List<int> { detail.Id },
                UserId));

        var book = await _context.Books.FindAsync(1);

        Assert.That(book!.AvailableCopies, Is.EqualTo(3));
    }

    // GetUserBorrowsAsync

    [Test]
    public async Task GetUserBorrowsAsync_ShouldReturnOnlyUserTransactions()
    {
        var firstTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow.AddDays(-2),
            1);

        var secondTransaction = CreateBorrowTransaction(
            2,
            UserId,
            DateTime.UtcNow,
            2);

        var otherTransaction = CreateBorrowTransaction(
            3,
            OtherUserId,
            DateTime.UtcNow,
            3);

        _context.BorrowTransactions.AddRange(
            firstTransaction,
            secondTransaction,
            otherTransaction);

        await _context.SaveChangesAsync();

        var result = await _repository.GetUserBorrowsAsync(UserId);

        Assert.That(result, Has.Count.EqualTo(2));

        Assert.Multiple(() =>
        {
            Assert.That(
                result[0].Id,
                Is.EqualTo(2));

            Assert.That(
                result[1].Id,
                Is.EqualTo(1));

            Assert.That(
                result.All(t => t.UserId == UserId),
                Is.True);
        });
    }

    [Test]
    public async Task GetUserBorrowsAsync_ShouldReturnEmptyList_WhenUserHasNoBorrows()
    {
        var result = await _repository.GetUserBorrowsAsync("unknown-user");

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetUserBorrowsAsync_ShouldIncludeBookAndUserInformation()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow,
            1);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var result = await _repository.GetUserBorrowsAsync(UserId);

        Assert.That(result, Has.Count.EqualTo(1));

        Assert.Multiple(() =>
        {
            Assert.That(result[0].User, Is.Not.Null);
            Assert.That(result[0].User.UserName, Is.EqualTo("testuser"));
            Assert.That(result[0].BorrowDetails, Has.Count.EqualTo(1));
            Assert.That(
                result[0].BorrowDetails[0].Book.Title,
                Is.EqualTo("Clean Code"));
        });
    }

    // GetByIdAsync

    [Test]
    public async Task GetByIdAsync_ShouldReturnTransaction_WhenUserOwnsIt()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            UserId,
            DateTime.UtcNow,
            1);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(1, UserId);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.UserId, Is.EqualTo(UserId));
            Assert.That(result.User, Is.Not.Null);
            Assert.That(result.BorrowDetails, Has.Count.EqualTo(1));
            Assert.That(
                result.BorrowDetails[0].Book.Title,
                Is.EqualTo("Clean Code"));
        });
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTransactionDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(999, UserId);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTransactionBelongsToAnotherUser()
    {
        var borrowTransaction = CreateBorrowTransaction(
            1,
            OtherUserId,
            DateTime.UtcNow,
            1);

        _context.BorrowTransactions.Add(borrowTransaction);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(1, UserId);

        Assert.That(result, Is.Null);
    }
}
