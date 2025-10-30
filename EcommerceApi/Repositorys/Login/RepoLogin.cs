using EcommerceApi.DTO;
using EcommerceApi.JWT;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.WSIdentity;
using System.Security.Cryptography;
using System.Text;

namespace EcommerceApi.Repositorys.Login
{
    public class RepoLogin : IRepologin
    {
        private readonly AppDbContext _context;
        private readonly jwt _jwt;

        public RepoLogin(AppDbContext appDbContext,jwt jwts)
        {
            _context = appDbContext;
            _jwt = jwts;
        }



        public async Task<string> Login(LoginDto dto)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (member == null || !BCrypt.Net.BCrypt.Verify(dto.Password, member.PasswordHash))
                throw new Exception("Invalid email or password");

            if (!member.IsActive)
                throw new Exception("Account is not activated");

            var token = _jwt.GenerateToken(member.Email, "Member");
            return token;
        }
    }
}
