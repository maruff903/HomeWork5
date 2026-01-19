using Domain.Models;

namespace Infrasructure.Services;

public class PostService
{
    public List<Post> _post = new List<Post>();
    public List<Post> GetPost()
    {
        return _post;
    }
    public void CreatePost(Post post)
    {
        _post.Add(post);
    }

    public void AddPost(Post post)
    {
        _post.Add(post);
    }
    public void UpdatePost(Post post)
    {
        foreach (var item in _post)
        {
            if (item.Id == post.Id)
            {
                item.Title = post.Title;
                item.Description = post.Description;
                item.VoleAmount = post.VoleAmount;
                item.CreatedAl = post.CreatedAl;
            }
        }
    }
    public void DeletePost(int id)
    {
        foreach (var item in _post)
        {
            if (item.Id == id)
            {
                _post.Remove(item);
                break;
            }
        }
    }
}
