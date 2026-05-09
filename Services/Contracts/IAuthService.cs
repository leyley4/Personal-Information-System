using System.Threading.Tasks;

namespace PIS.Services.Contracts
{
    public interface IAuthService
    {//sýfreye gore gýrýs
        Task<bool> PasswordSignInAsync(string userName, string password, bool rememberMe);
        Task SignOutAsync();//cýkýs
        Task<(bool Succeeded, string[] Errors)> CreateUserAsync(string userName, string password, string role);//dogru true doncek
        Task<bool> DeleteUserAsync(string userId);
        Task<string[]> GetRolesAsync(string userId);//kullanýcýn sahýp old rollerý getýr
        Task<bool> IsInRoleAsync(string userId, string role);//kullanýcýnýn role sahip olup olmadýgýný kontrol et
    }
}
