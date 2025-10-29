using Webapipractice2.Models;

namespace Webapipractice2.interfaces
{
    public interface Iotpnterface
    {
        Task<string> SendOtp(OtpgenInput otpgen);
    }
}
