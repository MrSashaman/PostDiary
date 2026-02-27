using WebApplication1.Models;

namespace WebApplication1.Services;

public class PostService
{
    private List<Post> _posts = new List<Post>();

    public void Add(Post post)
    {
        _posts.Add(post);
    }

    public List<Post> GetAll()
    {
        return _posts;
    }
}