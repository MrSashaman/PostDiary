using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services;

public class PostsModel : PageModel
    {
        private readonly PostService _postService;

        public List<Post> Posts { get; set; }

        public PostsModel(PostService postService)
        {
            _postService = postService;
        }

        public void OnGet()
        {
            Posts = _postService.GetAll();
        }
    }

