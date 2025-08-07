using Microsoft.IdentityModel.Tokens;
using StorageManager.Contexts;
using StorageManager.Models;
using StorageManager.Models.Helpers;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;

namespace StorageManager.Services;

public class UacService : IUacService
{
    private readonly StorageDbContext _context;
    private readonly IConfiguration _config;

    public UacService(StorageDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    private static string GenerateJwtToken(Guid userId, string username, string role, string secret, string issuer, string audience)
    {
        JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
        byte[] key = Encoding.UTF8.GetBytes(secret);

        Claim[] claims =
            [
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim("userId", userId.ToString())
            ];

        SigningCredentials creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(1),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = creds
        };

        SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public Response Login(LoginRequest request)
    {
        User? user = _context.Users
            .FirstOrDefault(u => u.Username == request.Username);

        if (user == null)
            return new Response("Invalid credentials", HttpStatusCode.Unauthorized);

        bool validPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!validPassword)
            return new Response("Invalid credentials", HttpStatusCode.Unauthorized);

        string? secret = _config["Jwt:Secret"];
        string? issuer = _config["Jwt:Issuer"];
        string? audience = _config["Jwt:Audience"];

        if(string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
        {
            return new Response("JWT secret, issuer or audience is not configured!", HttpStatusCode.InternalServerError);
        }

        string token = GenerateJwtToken(user.Id, user.Username, user.Role, secret, issuer, audience);

        return new Response(new
        {
            Token = token,
            user.Username,
            user.Email,
            user.Role
        }, HttpStatusCode.OK);
    }

    public Response Register(RegisterRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) ||
            string.IsNullOrEmpty(request.Email) ||
            string.IsNullOrEmpty(request.Password))
        {
            return new Response("Missing fields", HttpStatusCode.BadRequest);
        }

        User? existingUser = _context.Users
            .FirstOrDefault(u => u.Username == request.Username || u.Email == request.Email);
        if (existingUser != null)
        {
            return new Response("User already exists", HttpStatusCode.BadRequest);
        }

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        User? user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            Role = "User"
        };

        try
        {
            _ = new MailAddress(request.Email);
            user.Email = request.Email;
        }
        catch
        {
            return new Response("The email address has wrong format!", HttpStatusCode.NotAcceptable);
        }

        _context.Users.Add(user);
         _context.SaveChanges();
        return new Response("User registered successfully", HttpStatusCode.OK);
    }

    public Response Update(Guid userId, UpdateRequest request)
    {
        User? user = _context.Users
            .FirstOrDefault(u => u.Id == userId);

        if (user == null)
        {
            return new Response("User not found", HttpStatusCode.NotFound);
        }

        User? existingUser = _context.Users
            .FirstOrDefault(u => u.Username == request.Username && u.Id != userId);
        if (existingUser != null)
        {
            return new Response("There is another user with completed username!", HttpStatusCode.BadRequest);
        }

        if (!string.IsNullOrWhiteSpace(request.NewEmail))
        {
            if (string.IsNullOrWhiteSpace(request.OldEmail))
            {
                return new Response("Old email is required to update the email", HttpStatusCode.BadRequest);
            }

            existingUser = _context.Users
            .FirstOrDefault(u => u.Username == request.NewEmail);
            if (existingUser != null)
            {
                return new Response("There is another user with completed email address!", HttpStatusCode.BadRequest);
            }
            try
            {
                _ = new MailAddress(request.NewEmail);
                user.Email = request.NewEmail;
            }
            catch
            {
                return new Response("The email address has wrong format!", HttpStatusCode.NotAcceptable);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            if (string.IsNullOrWhiteSpace(request.OldPassword))
            {
                return new Response("Old password is required to update the password", HttpStatusCode.BadRequest);
            }
            bool validPassword = BCrypt.Net.BCrypt.Verify(request.OldPassword, user.PasswordHash);
            if (!validPassword)
            {
                return new Response("Wrong Old Password", HttpStatusCode.Unauthorized);
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        }

        user.Username = request.Username;

        _context.Users.Update(user);
        _context.SaveChanges();

        return new Response("Details updated successfully", HttpStatusCode.OK);
    }
}
