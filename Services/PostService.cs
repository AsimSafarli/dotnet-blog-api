using Microsoft.EntityFrameworkCore;
class PostService : IPostService
{
    private readonly AppDbContext _db;

    public PostService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Post> Create(int userId, CreatePostDto dto)
    {
        var post = new Post
        {
            Title = dto.Title,
            Content = dto.Content,
            UserId = userId
        };
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        return post;
    }

    public async Task<List<PostResponseDto>> GetAll()
    {
        return await _db.Posts
            .Include(p => p.User)                    
            .OrderBy(p => p.User.Username)          
            .Select(p => new PostResponseDto(
                p.Id, p.Title, p.Content,
                p.User.Username, p.CreatedAt))
            .ToListAsync();
    }

    public async Task<List<PostResponseDto>> GetByUsername(string username)
    {
        return await _db.Posts
            .Include(p => p.User)
            .Where(p => p.User.Username == username) 
            .OrderByDescending(p => p.CreatedAt)     
            .Select(p => new PostResponseDto(
                p.Id, p.Title, p.Content,
                p.User.Username, p.CreatedAt))
            .ToListAsync();
    }

    public async Task<bool> Delete(int postId, int userId)
    {
        var post = await _db.Posts.FindAsync(postId);
        if (post == null || post.UserId != userId) return false;

        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
        return true;
    }
}