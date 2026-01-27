namespace SecurityApp.API.Models
{
    public class UserDetail
    {
        public int Id { get; set; }
        public string Address { get; set; }

        public Guid AppUserId { get; set; }

        public AppUser AppUser { get; set; }
    }
}
