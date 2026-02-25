static class PostEndpoints
{
    public static void MapPostEndpoints(this WebApplication app)
    {
        app.MapGet("/posts", async (IPostService posts) =>
            Results.Ok(await posts.GetAll()));

        app.MapGet("/posts/{username}", async (IPostService posts, string username) =>
            Results.Ok(await posts.GetByUsername(username)));

        app.MapPost("/posts", async (IPostService posts, CreatePostDto dto, HttpContext http) =>
   {
       var userIdClaim = http.User.FindFirst("userId")?.Value;
       if (userIdClaim == null) return Results.Unauthorized();

       int userId = int.Parse(userIdClaim);
       var post = await posts.Create(userId, dto);
       return Results.Created($"/posts/{post.Id}", post);
   }).RequireAuthorization();

        app.MapDelete("/posts/{id}", async (IPostService posts, int id, HttpContext http) =>
        {
            var userIdClaim = http.User.FindFirst("userId")?.Value;
            if (userIdClaim == null) return Results.Unauthorized();

            int userId = int.Parse(userIdClaim);
            var silindi = await posts.Delete(id, userId);
            return silindi ? Results.Ok("Silindi.") : Results.NotFound();
        }).RequireAuthorization();
    }
}