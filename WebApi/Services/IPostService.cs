using Microsoft.AspNetCore.Mvc;
using Refit;
using WebApi.Models;

namespace WebApi.Services
{
    public interface IPostService
    {
        [Get("/posts")]
        Task<PostResponse?> GetAllPosts(int limit = 10, int skip = 0);

        [Post("/posts/add")]
        Task<Post> AddPost([FromBody] Post post);
    }
}
