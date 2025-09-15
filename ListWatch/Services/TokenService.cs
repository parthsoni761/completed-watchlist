using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ListWatch.Data;
using ListWatch.DTOs;
using ListWatch.Models;
using Microsoft.IdentityModel.Tokens;

namespace ListWatch.Services
{
    public class TokenService : ITokenService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public TokenService(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<AuthResponseDto> BuildAuthResponseAsync(User user)
        {
            var accessToken = CreateAccessToken(user, out var accessExp);
            var refreshToken = CreateRefreshToken(out var refreshExp);

            refreshToken.UserId = user.Id;
            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                AccessTokenExpiresAtUtc = accessExp,
                RefreshTokenExpiresAtUtc = refreshExp
            };
        }

        private string CreateAccessToken(User user, out DateTime expiresAtUtc)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var minutes = int.Parse(_config["Jwt:AccessTokenMinutes"] ?? "15");

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.GivenName,user.FName)
            };

            expiresAtUtc = DateTime.UtcNow.AddMinutes(minutes);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private RefreshToken CreateRefreshToken(out DateTime expiresAtUtc)
        {
            var days = int.Parse(_config["Jwt:RefreshTokenDays"] ?? "7");
            expiresAtUtc = DateTime.UtcNow.AddDays(days);

            var tokenBytes = RandomNumberGenerator.GetBytes(64);
            return new RefreshToken
            {
                Token = Convert.ToBase64String(tokenBytes),
                Expires = expiresAtUtc,
                Created = DateTime.UtcNow
            };
        }
    }
}