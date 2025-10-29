using Webapipractice2.Models;
using Webapipractice2.services;

namespace Webapipractice2.interfaces
{
    public interface IRegisterinterface
    {
        Task<bool> addregisterdata(Inputregisterdata registerdata,string identitykey);
        Task<bool> CheckUseremailAsync(Inputregisterdata registerdata);
        Task<bool> CheckUsermobilenumAsync(Inputregisterdata registerdata);

    }
}
