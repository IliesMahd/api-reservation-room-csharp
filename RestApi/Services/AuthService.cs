using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestApi.Entities;
using RestApi.Entities.dto;
using RestApi.Entities.Enums;

namespace RestApi.Services;

public interface IAuthService
{
    Task<(string accessToken, string refreshToken, User user)> RegisterAsync(RegisterDto registerDto);
    Task<(string accessToken, string refreshToken, User user)> LoginAsync(LoginDto loginDto);
    Task<(string accessToken, string refreshToken)> RefreshTokenAsync(string refreshToken);
    Task RevokeTokenAsync(string refreshToken);
}

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AuthService(
        ApplicationDbContext context,
        IJwtService jwtService,
        IConfiguration configuration,
        UserManager<User> userManager,
        SignInManager<User> signInManager)
    {
        _context = context;
        _jwtService = jwtService;
        _configuration = configuration;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<(string accessToken, string refreshToken, User user)> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
        if (existingUser != null)
        {
            throw new Exception("Un utilisateur avec cet email existe déjà.");
        }

        if (registerDto.Password != registerDto.ConfirmPassword)
        {
            throw new Exception("Le mot de passe et la confirmation ne correspondent pas.");
        }

        var user = new User
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            BirthDate = DateTime.Now.AddYears(-18),
            Role = UserRole.User
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Erreur lors de la création de l'utilisateur : {errors}");
        }

        var accessToken = await _jwtService.GenerateAccessTokenAsync(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.Now.AddDays(7),
            CreatedAt = DateTime.Now,
            IsRevoked = false
        };

        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();

        return (accessToken, refreshToken, user);
    }

    public async Task<(string accessToken, string refreshToken, User user)> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            throw new Exception("Email ou mot de passe incorrect.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
            {
                throw new Exception("Compte verrouillé en raison de tentatives de connexion échouées.");
            }
            throw new Exception("Email ou mot de passe incorrect.");
        }

        var accessToken = await _jwtService.GenerateAccessTokenAsync(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            ExpiresAt = DateTime.Now.AddDays(7),
            CreatedAt = DateTime.Now,
            IsRevoked = false
        };

        _context.RefreshTokens.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();

        return (accessToken, refreshToken, user);
    }

    public async Task<(string accessToken, string refreshToken)> RefreshTokenAsync(string refreshToken)
    {
        var storedToken = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

        if (storedToken == null)
        {
            throw new Exception("Refresh token invalide.");
        }

        if (!storedToken.IsActive)
        {
            throw new Exception("Refresh token expiré ou révoqué.");
        }

        // Révoquer l'ancien refresh token
        storedToken.IsRevoked = true;

        // Générer de nouveaux tokens
        var accessToken = await _jwtService.GenerateAccessTokenAsync(storedToken.User);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        // Créer un nouveau refresh token
        var newRefreshTokenEntity = new RefreshToken
        {
            Token = newRefreshToken,
            UserId = storedToken.UserId,
            ExpiresAt = DateTime.Now.AddDays(7),
            CreatedAt = DateTime.Now,
            IsRevoked = false
        };

        _context.RefreshTokens.Add(newRefreshTokenEntity);
        await _context.SaveChangesAsync();

        return (accessToken, newRefreshToken);
    }

    public async Task RevokeTokenAsync(string refreshToken)
    {
        var storedToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

        if (storedToken == null)
        {
            throw new Exception("Refresh token invalide.");
        }

        storedToken.IsRevoked = true;
        await _context.SaveChangesAsync();
    }
}
