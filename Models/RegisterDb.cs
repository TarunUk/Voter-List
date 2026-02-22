using Microsoft.EntityFrameworkCore;

namespace VoterList.Models
{
    public class RegisterDb : DbContext
    {
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseMySql("Server=database-1.cw74oa6eki14.us-east-1.rds.amazonaws.com;Database=ProjectDB;port=3306;User=admin;Password=ABCD12345",
                    ServerVersion.AutoDetect("Server = database-1.cw74oa6eki14.us-east-1.rds.amazonaws.com; Database = projectDB; User = admin;port=3306; Password = ABCD12345")
                    );


            //optionsBuilder.UseMySql("Server=localhost;Database=ProjectDB;User=root;Password=Tarun@1233",
            //       ServerVersion.AutoDetect("Server = localhost; Database = projectDB; User = root; Password = Tarun@1233")
            //       );

        }
            public DbSet<RegisterModel> RegisterTable { get; set; }

        public DbSet<ChangeRequest> ChangeRequests { get; set; }







    }
}

