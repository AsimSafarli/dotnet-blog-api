interface IPostService
{
    Task<Post> Create(int userId, CreatePostDto dto);
    Task<List<PostResponseDto>> GetAll();                   
    Task<List<PostResponseDto>> GetByUsername(string username);
    Task<bool> Delete(int postId, int userId);
}