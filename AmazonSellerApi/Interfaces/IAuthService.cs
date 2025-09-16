using AmazonSellerApi.Models;

namespace AmazonSellerApi.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}