using Instagram.Models;
using System;
using System.Linq;

namespace Instagram.Services
{
    internal class PostService
    {
        private static Baza baza = new Baza();
        private static UserService userService = new UserService();

        private void SaveChangesSafe()
        {
            try
            {
                baza.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while saving changes:");
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                throw;
            }
        }

        public void createPost()
        {
            var currentUser = userService.GetLoggedInUser();
            if (currentUser == null) throw new Exception("You must be logged in to create a post.");

            Console.WriteLine("Enter post title:");
            string title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title)) throw new Exception("Title cannot be empty.");

            Console.WriteLine("Enter post description:");
            string description = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(description)) throw new Exception("Description cannot be empty.");

            Post newPost = new Post
            {
                Title = title,
                Description = description,
                UserId = currentUser.Id
            };

            baza.Posts.Add(newPost);
            SaveChangesSafe();
            Console.WriteLine($"Post created successfully by {currentUser.Username}!");
        }

        public void deletePost()
        {
            Console.WriteLine("Enter post ID to delete:");
            if (!int.TryParse(Console.ReadLine(), out int postId)) throw new Exception("Invalid post ID.");

            var post = baza.Posts.FirstOrDefault(p => p.Id == postId);
            if (post == null) throw new Exception("Post not found.");

            baza.Posts.Remove(post);
            SaveChangesSafe();
            Console.WriteLine("Post deleted successfully!");
        }

        public void updatePost()
        {
            Console.WriteLine("Enter post ID to update:");
            if (!int.TryParse(Console.ReadLine(), out int postId)) throw new Exception("Invalid post ID.");

            var post = baza.Posts.FirstOrDefault(p => p.Id == postId);
            if (post == null) throw new Exception("Post not found.");

            Console.WriteLine("Enter new title (leave blank to keep current):");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTitle)) post.Title = newTitle;

            Console.WriteLine("Enter new description (leave blank to keep current):");
            string newDescription = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newDescription)) post.Description = newDescription;

            SaveChangesSafe();
            Console.WriteLine("Post updated successfully!");
        }

        public void viewPosts()
        {
            var posts = baza.Posts.ToList();
            if (posts.Count == 0)
            {
                Console.WriteLine("No posts available.");
                return;
            }

            foreach (var post in posts) Console.WriteLine(post);
        }

        public void viewMyPosts()
        {
            var currentUser = userService.GetLoggedInUser();
            var posts = baza.Posts.Where(p => p.UserId == currentUser.Id).ToList();

            if (posts.Count == 0) Console.WriteLine("You have no posts yet.");
            else foreach (var post in posts) Console.WriteLine(post);
        }

        public void getPostById(int id)
        {
            var post = baza.Posts.FirstOrDefault(p => p.Id == id);
            if (post == null) throw new Exception("Post not found.");
            Console.WriteLine(post);
        }

        public void searchPosts()
        {
            Console.WriteLine("Enter search term (title or description):");
            var input = Console.ReadLine();

            var search = baza.Posts
                .Where(p => p.Title.Contains(input) || p.Description.Contains(input))
                .ToList();

            if (search.Count == 0) Console.WriteLine("No posts found.");
            else foreach (var post in search) Console.WriteLine(post);
        }

        public void likePost()
        {
            Console.WriteLine("Enter post ID to like:");
            if (!int.TryParse(Console.ReadLine(), out int postId)) throw new Exception("Invalid post ID.");

            var post = baza.Posts.FirstOrDefault(p => p.Id == postId);
            if (post == null) throw new Exception("Post not found.");

            post.Likes++;
            SaveChangesSafe();

            Console.WriteLine($"Post '{post.Title}' liked successfully! Total likes: {post.Likes}");
        }
    }
}