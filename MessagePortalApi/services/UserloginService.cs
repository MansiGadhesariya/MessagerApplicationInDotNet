using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Webapipractice2.data;
using Webapipractice2.interfaces;
using Webapipractice2.Models;
using System.Security.Cryptography;

namespace Webapipractice2.services
{
    public class UserloginService: ILoginInterface
    {
        private readonly Appdbcontext appdbcontext;
        public UserloginService(Appdbcontext appdbcontext)
        {
            this.appdbcontext = appdbcontext;
        }

        public async Task<bool> Ckeakuserforlogin(LoginData logindata) 
            
        {
                string hashedpassword = HashPassword(logindata.password ?? "");
                logindata.password= hashedpassword;
                var sql = "EXEC zSP_Ckeakuserforlogin @emailormobile, @password";
            var sqlParams = new List<SqlParameter>
    {
        new SqlParameter("@emailormobile", logindata.emailorphone ?? (object)DBNull.Value),
        new SqlParameter("@password", logindata.password ?? (object)DBNull.Value)
    };


            var result = appdbcontext.Set<LoginResult>()
                .FromSqlRaw(sql, sqlParams.ToArray())
                .AsNoTracking()
                .AsEnumerable()
                .FirstOrDefault();

            return result?.userexists == 1;
        }
    

        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2")); // hex format
                }
                return builder.ToString();
            }
        }

    }
}
