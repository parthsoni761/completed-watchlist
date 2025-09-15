using ListWatch.DTOs;
using ListWatch.Models;
namespace ListWatch.Services { public interface ITokenService { Task<AuthResponseDto> BuildAuthResponseAsync(User user); } }