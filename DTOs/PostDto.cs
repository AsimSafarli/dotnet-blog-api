record CreatePostDto(string Title, string Content);

record PostResponseDto(int Id, string Title, string Content, string Username, DateTime CreatedAt);