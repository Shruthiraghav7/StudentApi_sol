namespace StudentApi.Models
{
    public class User
    {
        public int id { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswardSalt { get; set; }
        public string Role {  get; set; }
        public string RefreshToken { get;set;  }
        public DateTime RefreshTokenExpiryTime { get; set;  }


    }
}
