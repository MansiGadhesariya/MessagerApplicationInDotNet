using Webapipractice2.Models;

namespace Webapipractice2.interfaces
{
    public interface ILoginInterface
    {
        Task<bool> Ckeakuserforlogin(LoginData Logindata);
    }
}
