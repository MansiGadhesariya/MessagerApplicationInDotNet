using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Webapipractice2.data;
using Webapipractice2.interfaces;
using Webapipractice2.Models;


namespace Webapipractice2.services
{
    public class OtpgenService: Iotpnterface
    {
        private readonly Appdbcontext _appdbcontext;
        private readonly IConfiguration _config;


        public OtpgenService(Appdbcontext appdbcontext, IConfiguration config)
        {
            this._appdbcontext = appdbcontext;
            this._config = config;
        }
        
        public Task<string> SendOtp(OtpgenInput otpgen)
        {

            string otp = GenerateOtp();


            string accountSid = _config["Twilio:AccountSid"];
            string authToken = _config["Twilio:AuthToken"];
            TwilioClient.Init(accountSid, authToken);


            var message = MessageResource.Create(
                body: $"Your OTP is: {otp}. It expires in 5 minutes.",
                from: new Twilio.Types.PhoneNumber(_config["Twilio:FromPhone"]),
                to: new Twilio.Types.PhoneNumber(otpgen.emailorphonenumber)
            );
            var emailorphone = otpgen.emailorphonenumber;




            saveotptodb(otp, emailorphone);
            return Task.FromResult(otp);
        }

        public static string GenerateOtp(int length = 6)
        {
            var bytes = new byte[length];
            RandomNumberGenerator.Fill(bytes);

            var result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = (char)('0' + (bytes[i] % 10)); // Only digits
            }

            return new string(result);
        }

        public async Task<bool> saveotptodb(string otp,string emailorphone)
        {

            var result = await _appdbcontext.Database.ExecuteSqlRawAsync(
                "EXEC ZSp_saveotp @otp @emailorphone",
                new Microsoft.Data.SqlClient.SqlParameter("@otp", otp),
                new Microsoft.Data.SqlClient.SqlParameter("@emailorphone", emailorphone));

            return result > 0;

        }
    }
}
