using Instagram.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instagram.Menus
{
    internal class PostMenu
    {
       private static PostService postService = new PostService();

        public static void Show()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("Post Menu:");
                    Console.WriteLine("1. Create Post");
                    Console.WriteLine("2. Update Post");
                    Console.WriteLine("3. Delete Post");
                    Console.WriteLine("4. View Post");
                    Console.WriteLine("x. Exit");
                    Console.Write("Select an option: ");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            postService.createPost();
                            break;
                        case "2":
                            postService.updatePost();
                            break;
                        case "3":
                            postService.deletePost();
                            break;
                            case "4":
                            postService.viewPosts();
                            break;
                        case "x":
                            return;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

    }
}
