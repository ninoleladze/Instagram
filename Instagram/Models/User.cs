namespace Instagram.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        // Navigation property
        public ICollection<Post> Posts { get; set; } = new List<Post>();

        public override string ToString()
        {
            return $"ID: {Id}, Username: {Username}, Email: {Email}";
        }
    }
}
