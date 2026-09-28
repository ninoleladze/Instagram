namespace Instagram.Models
{
    internal class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        // New property
        public int Likes { get; set; } = 0;

        // Foreign key to User
        public int UserId { get; set; }
        public User User { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Title: {Title}, Description: {Description}, Likes: {Likes}, UserId: {UserId}";
        }
    }
}