using Microsoft.AspNetCore.Http;

namespace LibraryManagementTest.Services;

using LibraryManagementService.models;
using LibraryManagementService.services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

[TestFixture]
public class BorrowBookServiceTests
{
    private Mock<IBorrowBookRepository> _borrowRepositoryMock = null!;
    private Mock<UserManager<AppUser>> _userManagerMock = null!;
    private BorrowBookService _borrowBookService = null!;
    private Mock<IHttpContextAccessor> _httpContextAccessorMock = null!;

    [SetUp]
    public void SetUp()
    {
        _borrowRepositoryMock = new Mock<IBorrowBookRepository>();

        var userStoreMock = new Mock<IUserStore<AppUser>>();

        _userManagerMock = new Mock<UserManager<AppUser>>(
            userStoreMock.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<AppUser>(),
            Array.Empty<IUserValidator<AppUser>>(),
            Array.Empty<IPasswordValidator<AppUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            Mock.Of<ILogger<UserManager<AppUser>>>()
        );

        _borrowBookService = new BorrowBookService(
            _borrowRepositoryMock.Object,
            _userManagerMock.Object,
            Mock.Of<ILogger<BorrowBookService>>(),
            _httpContextAccessorMock.Object
        );
    }

    private static AppUser CreateUser(
        string id = "user-001",
        int borrowingPeriodDays = 7)
    {
        return new AppUser
        {
            Id = id,
            UserName = "test@example.com",
            Email = "test@example.com",
            FullName = "Test User",
            BorrowingPeriodDays = borrowingPeriodDays
        };
    }

    private static Book CreateBook(
        int id = 1,
        string title = "Clean Code")
    {
        return new Book
        {
            Id = id,
            ISBN = $"ISBN{id:000}",
            Title = title,
            Author = "Robert Martin",
            Publisher = "Prentice Hall",
            PublicationYear = 2008,
            Category = "Programming",
            ShelfLocation = "A1",
            TotalCopies = 5,
            AvailableCopies = 3
        };
    }

    private static BorrowTransactions CreateTransaction(
        int transactionId = 1,
        string userId = "user-001")
    {
        var borrowedAt = DateTime.UtcNow;
        var book = CreateBook();

        var transaction = new BorrowTransactions
        {
            Id = transactionId,
            UserId = userId,
            User = CreateUser(userId),
            BorrowedAt = borrowedAt,
            DueDate = borrowedAt.AddDays(7),
            Status = "Borrowed"
        };

        transaction.BorrowDetails.Add(new BorrowDetails
        {
            Id = 1,
            BorrowTransactionId = transactionId,
            BorrowTransaction = transaction,
            BookId = book.Id,
            Book = book,
            Status = "Borrowed"
        });

        return transaction;
    }

    // =========================
    // BorrowBooksAsync
    // =========================

    [Test]
    public async Task BorrowBooksAsync_ShouldBorrowBooks_WhenRequestIsValid()
    {
        var user = CreateUser();
        var transaction = CreateTransaction();

        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-001"))
            .ReturnsAsync(user);

        _borrowRepositoryMock
            .Setup(x => x.BorrowBooksAsync(
                It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 1 })),
                "user-001",
                7))
            .ReturnsAsync(transaction);

        var result = await _borrowBookService.BorrowBooksAsync(
            new List<int> { 1 },
            "user-001");

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Message, Is.EqualTo("Books borrowed successfully."));
            Assert.That(result.TransactionId, Is.EqualTo(1));
            Assert.That(result.BookNames, Does.Contain("Clean Code"));
            Assert.That(result.DueDate, Is.EqualTo(transaction.DueDate));
        });

        _borrowRepositoryMock.Verify(
            x => x.BorrowBooksAsync(
                It.IsAny<List<int>>(),
                "user-001",
                7),
            Times.Once);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenBookIdsAreEmpty()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.BorrowBooksAsync(
                new List<int>(),
                "user-001"));

        _userManagerMock.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenBookIdIsZeroOrNegative()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.BorrowBooksAsync(
                new List<int> { 1, 0 },
                "user-001"));

        _userManagerMock.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenBookIdsAreDuplicated()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.BorrowBooksAsync(
                new List<int> { 1, 1 },
                "user-001"));

        _userManagerMock.Verify(
            x => x.FindByIdAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenUserDoesNotExist()
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync("unknown-user"))
            .ReturnsAsync((AppUser?)null);

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.BorrowBooksAsync(
                new List<int> { 1 },
                "unknown-user"));

        _borrowRepositoryMock.Verify(
            x => x.BorrowBooksAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Test]
    public async Task BorrowBooksAsync_ShouldReturnNull_WhenRepositoryReturnsNull()
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-001"))
            .ReturnsAsync(CreateUser());

        _borrowRepositoryMock
            .Setup(x => x.BorrowBooksAsync(
                It.IsAny<List<int>>(),
                "user-001",
                7))
            .ReturnsAsync((BorrowTransactions?)null);

        var result = await _borrowBookService.BorrowBooksAsync(
            new List<int> { 1 },
            "user-001");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void BorrowBooksAsync_ShouldThrow_WhenRepositoryFails()
    {
        _userManagerMock
            .Setup(x => x.FindByIdAsync("user-001"))
            .ReturnsAsync(CreateUser());

        _borrowRepositoryMock
            .Setup(x => x.BorrowBooksAsync(
                It.IsAny<List<int>>(),
                "user-001",
                7))
            .ThrowsAsync(new InvalidOperationException("Book unavailable."));

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.BorrowBooksAsync(
                new List<int> { 1 },
                "user-001"));
    }

    // =========================
    // ReturnBooksAsync
    // =========================

    [Test]
    public async Task ReturnBooksAsync_ShouldReturnBooks_WhenRequestIsValid()
    {
        var transaction = CreateTransaction();
        var detail = transaction.BorrowDetails.First();

        _borrowRepositoryMock
            .Setup(x => x.ReturnBooksAsync(
                It.Is<List<int>>(ids => ids.SequenceEqual(new[] { 1 })),
                "user-001"))
            .ReturnsAsync(new List<BorrowDetails> { detail });

        var result = await _borrowBookService.ReturnBooksAsync(
            new List<int> { 1 },
            "user-001");

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result![0].Message, Is.EqualTo("Book returned successfully."));
            Assert.That(result[0].TransactionId, Is.EqualTo(1));
            Assert.That(result[0].BookNames, Does.Contain("Clean Code"));
        });
    }

    [Test]
    public void ReturnBooksAsync_ShouldThrow_WhenDetailIdsAreEmpty()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.ReturnBooksAsync(
                new List<int>(),
                "user-001"));

        _borrowRepositoryMock.Verify(
            x => x.ReturnBooksAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public void ReturnBooksAsync_ShouldThrow_WhenDetailIdIsZeroOrNegative()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.ReturnBooksAsync(
                new List<int> { 1, 0 },
                "user-001"));

        _borrowRepositoryMock.Verify(
            x => x.ReturnBooksAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public void ReturnBooksAsync_ShouldThrow_WhenDetailIdsAreDuplicated()
    {
        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.ReturnBooksAsync(
                new List<int> { 1, 1 },
                "user-001"));

        _borrowRepositoryMock.Verify(
            x => x.ReturnBooksAsync(
                It.IsAny<List<int>>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Test]
    public async Task ReturnBooksAsync_ShouldReturnNull_WhenRepositoryReturnsNull()
    {
        _borrowRepositoryMock
            .Setup(x => x.ReturnBooksAsync(
                It.IsAny<List<int>>(),
                "user-001"))
            .ReturnsAsync((List<BorrowDetails>?)null);

        var result = await _borrowBookService.ReturnBooksAsync(
            new List<int> { 1 },
            "user-001");

        Assert.That(result, Is.Null);
    }

    [Test]
    public void ReturnBooksAsync_ShouldThrow_WhenRepositoryFails()
    {
        _borrowRepositoryMock
            .Setup(x => x.ReturnBooksAsync(
                It.IsAny<List<int>>(),
                "user-001"))
            .ThrowsAsync(new InvalidOperationException("Cannot return book."));

        Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _borrowBookService.ReturnBooksAsync(
                new List<int> { 1 },
                "user-001"));
    }

    // =========================
    // GetUserBorrowsAsync
    // =========================

    [Test]
    public async Task GetUserBorrowsAsync_ShouldReturnBorrowDetails()
    {
        var transaction = CreateTransaction();

        _borrowRepositoryMock
            .Setup(x => x.GetUserBorrowsAsync("user-001"))
            .ReturnsAsync(new List<BorrowTransactions>
            {
                transaction
            });

        var result = await _borrowBookService.GetUserBorrowsAsync("user-001");

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].TransactionId, Is.EqualTo(1));
            Assert.That(result[0].BorrowDetailId, Is.EqualTo(1));
            Assert.That(result[0].BookId, Is.EqualTo(1));
            Assert.That(result[0].BookTitle, Is.EqualTo("Clean Code"));
            Assert.That(result[0].UserId, Is.EqualTo("user-001"));
            Assert.That(result[0].UserName, Is.EqualTo("Test User"));
            Assert.That(result[0].Status, Is.EqualTo("Borrowed"));
        });
    }

    [Test]
    public async Task GetUserBorrowsAsync_ShouldReturnEmptyList_WhenUserHasNoBorrows()
    {
        _borrowRepositoryMock
            .Setup(x => x.GetUserBorrowsAsync("user-001"))
            .ReturnsAsync(new List<BorrowTransactions>());

        var result = await _borrowBookService.GetUserBorrowsAsync("user-001");

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetUserBorrowsAsync_ShouldReturnMultipleDetails_WhenTransactionHasMultipleBooks()
    {
        var transaction = CreateTransaction();

        var secondBook = CreateBook(2, "Clean Architecture");

        transaction.BorrowDetails.Add(new BorrowDetails
        {
            Id = 2,
            BorrowTransactionId = transaction.Id,
            BorrowTransaction = transaction,
            BookId = secondBook.Id,
            Book = secondBook,
            Status = "Borrowed"
        });

        _borrowRepositoryMock
            .Setup(x => x.GetUserBorrowsAsync("user-001"))
            .ReturnsAsync(new List<BorrowTransactions>
            {
                transaction
            });

        var result = await _borrowBookService.GetUserBorrowsAsync("user-001");

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(
                result.Select(x => x.BookTitle),
                Is.EquivalentTo(new[] { "Clean Code", "Clean Architecture" }));
        });
    }

    // =========================
    // GetByIdAsync
    // =========================

    [Test]
    public async Task GetByIdAsync_ShouldReturnTransaction_WhenTransactionExists()
    {
        var transaction = CreateTransaction();

        _borrowRepositoryMock
            .Setup(x => x.GetByIdAsync(1, "user-001"))
            .ReturnsAsync(transaction);

        var result = await _borrowBookService.GetByIdAsync(
            1,
            "user-001");

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result![0].TransactionId, Is.EqualTo(1));
            Assert.That(result[0].BookTitle, Is.EqualTo("Clean Code"));
            Assert.That(result[0].UserName, Is.EqualTo("Test User"));
        });
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTransactionDoesNotExist()
    {
        _borrowRepositoryMock
            .Setup(x => x.GetByIdAsync(999, "user-001"))
            .ReturnsAsync((BorrowTransactions?)null);

        var result = await _borrowBookService.GetByIdAsync(
            999,
            "user-001");

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetByIdAsync_ShouldReturnAllDetails_WhenTransactionHasMultipleBooks()
    {
        var transaction = CreateTransaction();

        var secondBook = CreateBook(2, "Clean Architecture");

        transaction.BorrowDetails.Add(new BorrowDetails
        {
            Id = 2,
            BorrowTransactionId = transaction.Id,
            BorrowTransaction = transaction,
            BookId = secondBook.Id,
            Book = secondBook,
            Status = "Borrowed"
        });

        _borrowRepositoryMock
            .Setup(x => x.GetByIdAsync(1, "user-001"))
            .ReturnsAsync(transaction);

        var result = await _borrowBookService.GetByIdAsync(
            1,
            "user-001");

        Assert.That(result, Has.Count.EqualTo(2));
    }
}
