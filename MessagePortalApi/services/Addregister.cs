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
    public class Addregister: IRegisterinterface
    {

        private readonly Appdbcontext appdbcontext;
        public Addregister(Appdbcontext appdbcontext)
        {
            this.appdbcontext = appdbcontext;
        }

        public async Task<bool> addregisterdata(Inputregisterdata registerdata, string identitykey)
        {
            string hashedpassword = HashPassword(registerdata.hashedpasword ?? "");
            registerdata.hashedpasword = hashedpassword;
            var result = await appdbcontext.Database.ExecuteSqlRawAsync(
                "EXEC zSp_addregisterdata @fullname, @age, @email, @mobile, @fulladdress, @hashedpassword, @identitykey",
                new Microsoft.Data.SqlClient.SqlParameter("@fullname", registerdata.fullname ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@age", registerdata.age ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@email", registerdata.email ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@mobile", registerdata.mobile ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@fulladdress", registerdata.fulladdress ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@hashedpassword", registerdata.hashedpasword ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@identitykey", identitykey ?? (object)DBNull.Value)

            );

            return result > 0;
        }

        //public async Task<bool> ckeakuser(Registerdata registerdata) {
        //    using (var conn = appdbcontext.Database.GetDbConnection())
        //    {
        //        await conn.OpenAsync();

        //        using (var cmd = conn.CreateCommand())
        //        {
        //            cmd.CommandText = "Zsp_CheckEmailExists";
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add(new SqlParameter("@email", registerdata.email));

        //            var result = await cmd.ExecuteScalarAsync(); // <-- gets 1 or 0
        //            return Convert.ToInt32(result) == 1;
        //        }
        //    }
        //}


        public async Task<bool> CheckUseremailAsync(Inputregisterdata registerdata)
        {
            var sql = "EXEC Zsp_CheckEmailExists @Email";
            var sqlParams = new List<SqlParameter>
    {
        new SqlParameter("@Email", registerdata.email ?? (object)DBNull.Value)
    };

            
            var result = appdbcontext.Set<EmailCheckResult>()
                .FromSqlRaw(sql, sqlParams.ToArray())
                .AsNoTracking()
                .AsEnumerable()
                .FirstOrDefault();

            return result?.EmailExists == 1;
        }

        public async Task<bool> CheckUsermobilenumAsync(Inputregisterdata registerdata)
        {
            var sql = "EXEC Zsp_CheckphonenumberExists @mobile";
            var sqlParams = new List<SqlParameter>
    {
        new SqlParameter("@mobile", registerdata.mobile ?? (object)DBNull.Value)
    };


            var result = appdbcontext.Set<Mobilenumcheakres>()
                .FromSqlRaw(sql, sqlParams.ToArray())
                .AsNoTracking()
                .AsEnumerable()
                .FirstOrDefault();

            return result?.mobileexists == 1;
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

