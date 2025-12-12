using Microsoft.AspNetCore.Http.HttpResults;
using Refit;
using System.Net.Http;
using WebApi.Models;

namespace WebApi.Services
{
    public class UserService(HttpClient httpClient) : IUserService
    {
       private readonly HttpClient _httpClient = httpClient;

        public async Task<List<User>?> GetAllUsers()
        {
            var response = await _httpClient.GetAsync("users");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            var result = response.Content.ReadFromJsonAsync<UserResponse>().Result;
            return result?.Users;
        }
    }

    public interface IUserService
    {
        public Task<List<User>?> GetAllUsers();
    }

}
