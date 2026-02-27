using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages;

public class AddModel : PageModel
{
    private readonly PostService _postService;

    public AddModel(PostService postService)
    {
        _postService = postService;
    }

    [BindProperty]
    public string Content { get; set; }
    
    [BindProperty]
    public string Author { get; set; }

    public IActionResult OnPost()
    {
        var post = new Post
        {
            Content = Content,
            Author = Author

        };

        _postService.Add(post);

        return RedirectToPage("Posts");
    }
}
