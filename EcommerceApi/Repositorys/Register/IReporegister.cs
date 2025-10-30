using EcommerceApi.DTO;

namespace EcommerceApi.Repositorys.Register
{
    public interface IReporegister
    {
        Task Register(registerdto dto);
        Task<bool> ActivateUserAsync(string code);
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task<List<getregisterdto>> getallmembers();


    }
}
