using Application.DTOs;
using Domain.Models;

namespace Application.Interfaces;

public interface IJwtTokenService
{
    Task<LoginResponse> GenerateToken(AppUser user);
}