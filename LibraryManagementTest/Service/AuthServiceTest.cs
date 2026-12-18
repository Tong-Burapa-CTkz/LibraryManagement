
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LibraryManagementService.dtos;
using LibraryManagementService.models;
using LibraryManagementService.services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace LibraryManagementTest.Services;

[TestFixture]
public class AuthServiceTests
{
    private Mock<UserManager<AppUser>> _userManagerMock = null!;
    private AuthService _authService = null!;
    private JwtService _jwtService = null!;

    private const string Email = "test@example.com";
    private const string Password = "Password123!";
    private const string UserId = "user-001";

    [SetUp]
    public void SetUp()
    {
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

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "this-is-a-test-secret-key-at-least-32-characters",
                ["Jwt:Issuer"] = "LibraryManagement",
                ["Jwt:Audience"] = "LibraryManagementUsers"
            })
            .Build();

        _jwtService = new JwtService(
            configuration,
            _userManagerMock.Object
        );

        _authService = new AuthService(
            _userManagerMock.Object,
            Mock.Of<ILogger<AuthService>>(),
            _jwtService
        );
    }

    private static AppUser CreateUser()
    {
        return new AppUser
        {
            Id = UserId,
            UserName = Email,
            Email = Email,
            FullName = "Test User"
        };
    }

    // Register

    [Test]
    public async Task Register_ShouldReturnSuccess_WhenRegistrationIsSuccessful()
    {
        AppUser? createdUser = null;

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync((AppUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<AppUser>(),
                Password))
            .Callback<AppUser, string>((user, password) =>
            {
                createdUser = user;
            })
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                It.IsAny<AppUser>(),
                "EndUser"))
            .ReturnsAsync(IdentityResult.Success);

        var request = new AuthenDto.RegisterRequest(
            "Test User",
            Email,
            Password
        );

        var result = await _authService.Register(request);

        Assert.Multiple(() =>
        {
            Assert.That(result.Succeeded, Is.True);
            Assert.That(createdUser, Is.Not.Null);
            Assert.That(createdUser!.Email, Is.EqualTo(Email));
            Assert.That(createdUser.UserName, Is.EqualTo(Email));
            Assert.That(createdUser.FullName, Is.EqualTo("Test User"));
        });

        _userManagerMock.Verify(
            x => x.AddToRoleAsync(
                It.IsAny<AppUser>(),
                "EndUser"),
            Times.Once
        );
    }

    [Test]
    public async Task Register_ShouldReturnFailure_WhenEmailAlreadyExists()
    {
        var existingUser = CreateUser();

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync(existingUser);

        var request = new AuthenDto.RegisterRequest(
            "Test User",
            Email,
            Password
        );

        var result = await _authService.Register(request);

        Assert.That(result.Succeeded, Is.False);
        Assert.That(
            result.Errors.First().Code,
            Is.EqualTo("DuplicateEmail")
        );

        _userManagerMock.Verify(
            x => x.CreateAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>()),
            Times.Never
        );
    }

    [Test]
    public async Task Register_ShouldReturnFailure_WhenPasswordIsInvalid()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync((AppUser?)null);

        var identityError = new IdentityError
        {
            Code = "PasswordTooShort",
            Description = "Password is too short."
        };

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<AppUser>(),
                Password))
            .ReturnsAsync(IdentityResult.Failed(identityError));

        var request = new AuthenDto.RegisterRequest(
            "Test User",
            Email,
            Password
        );

        var result = await _authService.Register(request);

        Assert.That(result.Succeeded, Is.False);
        Assert.That(
            result.Errors.First().Code,
            Is.EqualTo("PasswordTooShort")
        );

        _userManagerMock.Verify(
            x => x.AddToRoleAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>()),
            Times.Never
        );
    }

    [Test]
    public async Task Register_ShouldDeleteUser_WhenRoleAssignmentFails()
    {
        var roleError = new IdentityError
        {
            Code = "RoleAssignmentFailed",
            Description = "Unable to assign role."
        };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync((AppUser?)null);

        _userManagerMock
            .Setup(x => x.CreateAsync(
                It.IsAny<AppUser>(),
                Password))
            .ReturnsAsync(IdentityResult.Success);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(
                It.IsAny<AppUser>(),
                "EndUser"))
            .ReturnsAsync(IdentityResult.Failed(roleError));

        _userManagerMock
            .Setup(x => x.DeleteAsync(It.IsAny<AppUser>()))
            .ReturnsAsync(IdentityResult.Success);

        var request = new AuthenDto.RegisterRequest(
            "Test User",
            Email,
            Password
        );

        var result = await _authService.Register(request);

        Assert.That(result.Succeeded, Is.False);
        Assert.That(
            result.Errors.First().Code,
            Is.EqualTo("RoleAssignmentFailed")
        );

        _userManagerMock.Verify(
            x => x.DeleteAsync(It.IsAny<AppUser>()),
            Times.Once
        );
    }

    // Login

    [Test]
    public async Task Login_ShouldReturnToken_WhenCredentialsAreValid()
    {
        var user = CreateUser();

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(user, Password))
            .ReturnsAsync(true);

        _userManagerMock
            .Setup(x => x.IsLockedOutAsync(user))
            .ReturnsAsync(false);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "EndUser" });

        var request = new AuthenDto.LoginRequest(
            Email,
            Password
        );

        var result = await _authService.Login(request);

        Assert.That(result, Is.Not.Null);

        Assert.Multiple(() =>
        {
            Assert.That(result!.Token, Is.Not.Empty);
            Assert.That(result.Email, Is.EqualTo(Email));
            Assert.That(result.ExpiresAt, Is.GreaterThan(DateTime.UtcNow));
            Assert.That(result.Roles, Does.Contain("EndUser"));
        });

        // Verify JWT claims
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(result!.Token);

        Assert.Multiple(() =>
        {
            Assert.That(
                jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value,
                Is.EqualTo(UserId)
            );

            Assert.That(
                jwt.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value,
                Is.EqualTo(Email)
            );

            Assert.That(
                jwt.Claims.Any(c =>
                    c.Type == ClaimTypes.Role &&
                    c.Value == "EndUser"),
                Is.True
            );

            Assert.That(jwt.Issuer, Is.EqualTo("LibraryManagement"));
        });
    }

    [Test]
    public async Task Login_ShouldReturnNull_WhenUserDoesNotExist()
    {
        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync((AppUser?)null);

        var request = new AuthenDto.LoginRequest(
            Email,
            Password
        );

        var result = await _authService.Login(request);

        Assert.That(result, Is.Null);

        _userManagerMock.Verify(
            x => x.CheckPasswordAsync(
                It.IsAny<AppUser>(),
                It.IsAny<string>()),
            Times.Never
        );
    }

    [Test]
    public async Task Login_ShouldReturnNull_WhenPasswordIsIncorrect()
    {
        var user = CreateUser();

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(user, Password))
            .ReturnsAsync(false);

        var request = new AuthenDto.LoginRequest(
            Email,
            Password
        );

        var result = await _authService.Login(request);

        Assert.That(result, Is.Null);

        _userManagerMock.Verify(
            x => x.IsLockedOutAsync(It.IsAny<AppUser>()),
            Times.Never
        );

        _userManagerMock.Verify(
            x => x.GetRolesAsync(It.IsAny<AppUser>()),
            Times.Never
        );
    }

    [Test]
    public async Task Login_ShouldReturnNull_WhenAccountIsLocked()
    {
        var user = CreateUser();

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(Email))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.CheckPasswordAsync(user, Password))
            .ReturnsAsync(true);

        _userManagerMock
            .Setup(x => x.IsLockedOutAsync(user))
            .ReturnsAsync(true);

        var request = new AuthenDto.LoginRequest(
            Email,
            Password
        );

        var result = await _authService.Login(request);

        Assert.That(result, Is.Null);

        _userManagerMock.Verify(
            x => x.GetRolesAsync(It.IsAny<AppUser>()),
            Times.Never
        );
    }
}
