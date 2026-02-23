using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using OnlineTechStore.Services;

namespace OnlineTechStore.Tests.Services
{
    public class TokenServiceTests
    {
        private IConfiguration GetConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string>
            {
                { "Jwt:Key", "THIS_IS_SUPER_SECRET_KEY_123456789" },
                { "Jwt:Issuer", "TestIssuer" },
                { "Jwt:Audience", "TestAudience" }
            };
            return new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
        }

        [Fact]
        public void CreateToken_ShouldCreateValidToken_WithClaims()
        {
            var config = GetConfiguration();
            var service = new TokenService(config);
            var user = new IdentityUser
            {
                Id = "user123",
                Email = "test@test.com"
            };
            var roles = new List<string> { "Admin" };
            var tokenString = service.CreateToken(user, roles);
            Assert.False(string.IsNullOrEmpty(tokenString));
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(tokenString);
            var userIdClaim = token.Claims.First(c => c.Type == ClaimTypes.NameIdentifier);
            var emailClaim = token.Claims.First(c => c.Type == ClaimTypes.Email);
            var roleClaim = token.Claims.First(c => c.Type == ClaimTypes.Role);
            Assert.Equal("user123", userIdClaim.Value);
            Assert.Equal("test@test.com", emailClaim.Value);
            Assert.Equal("Admin", roleClaim.Value);
        }
    }
}
