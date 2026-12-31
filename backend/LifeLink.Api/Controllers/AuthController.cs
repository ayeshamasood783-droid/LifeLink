
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LifeLink.Api.Data;
using LifeLink.Api.DTOs;
using LifeLink.Api.Entities;
using LifeLink.Api.Interfaces;
using LifeLink.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LifeLink.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LifeLinkDbContext _db;
    private readonly PasswordService _passwords;
    private readonly IDonorService _donors;
    private readonly IConfiguration _config;

    public AuthController(
        LifeLinkDbContext db,
        PasswordService passwords,
        IDonorService donors,
        IConfiguration config)
    {
        _db = db;
        _passwords = passwords;
        _donors = donors;
        _config = config;
    }

    // POST: api/auth/register/donor
    [HttpPost("register/donor")]
    public async Task<IActionResult> RegisterDonor(
        DonorRegistrationRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new
            {
                message = "Email already registered."
            });

        if (!Enum.IsDefined(request.BloodGroup))
            return BadRequest("Invalid blood group.");

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        try
        {
            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = email,
                Role = UserRole.Donor,
                IsActive = true
            };

            user.PasswordHash =
                _passwords.Hash(user, request.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            await _donors.CreateProfileAsync(user.Id, request);

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Donor registered successfully.",
                user.Id,
                user.FullName,
                user.Email,
                user.Role
            });
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();

            return Conflict(new
            {
                message = "Registration could not be completed. Check whether this email is already registered."
            });
        }
        catch (InvalidOperationException ex)
        {
            await transaction.RollbackAsync();

            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .SingleOrDefaultAsync(u =>
                u.Email == email && u.IsActive);

        if (user == null ||
            !_passwords.Verify(user, request.Password))
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var secret = _config["Jwt:Secret"]
            ?? throw new InvalidOperationException(
                "JWT secret is not configured.");

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(ClaimTypes.Name, user.FullName),

            new Claim(ClaimTypes.Email, user.Email),

            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "LifeLink",
            audience: _config["Jwt:Audience"] ?? "LifeLink.Client",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler()
                .WriteToken(token),

            user = new
            {
                user.Id,
                user.FullName,
                user.Email,
                role = user.Role.ToString()
            }
        });
    }
}
