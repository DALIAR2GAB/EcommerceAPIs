using EcommerceApi.DTO;
using EcommerceApi.Models;

namespace EcommerceApi.Repositorys.Login
{
    public interface IRepologin
    {
        Task<string> Login(LoginDto dto);



    }
}
