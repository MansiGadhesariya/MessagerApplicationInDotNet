using Microsoft.EntityFrameworkCore;
using Webapipractice2.Models;

namespace Webapipractice2.data
{
    public class Appdbcontext:DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext> options):base(options) { }
        public virtual DbSet<Inputregisterdata> Registerdata { get; set; }
        public virtual DbSet<EmailCheckResult> EmailCheckResults { get; set; }
        public virtual DbSet<Mobilenumcheakres> mobileexists { get; set; }
        public virtual DbSet<LoginResult> Userexists { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inputregisterdata>().HasNoKey();
            modelBuilder.Entity<EmailCheckResult>().HasNoKey();
            modelBuilder.Entity<Mobilenumcheakres>().HasNoKey();
            modelBuilder.Entity<LoginResult>().HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }
}
