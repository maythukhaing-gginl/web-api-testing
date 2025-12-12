using Microsoft.AspNetCore.Mvc;
using Refit;
using WebApi.Helpers;
using WebApi.Models;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

var basedAddess = builder.Configuration["DummyJsonUri"];
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add services for OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("DummyJson", nameClient =>
{
    nameClient.BaseAddress = new Uri(basedAddess!);
    nameClient.DefaultRequestHeaders.Add("Accept", "application/json");
}); //Register IHttpClientFactory(named) as Singleton


builder.Services.AddHttpClient<IUserService, UserService>(typeClient =>
{
    typeClient.BaseAddress = new Uri(basedAddess!);
    typeClient.DefaultRequestHeaders.Add("Accept", "application/json");
}); //Register IHttpClientFactory(typed) as transient lifetime

builder.Services.AddRefitClient<IPostService>()
.ConfigureHttpClient(client =>
{
    client.BaseAddress = new Uri(basedAddess!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
}); //Refit.HttpClientFactory

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#region constructor way

app.MapGet("/users", async () =>
{
    using var client = new HttpClient
    {
        BaseAddress = new Uri(basedAddess!)
    };

    var response = await client.GetAsync("users");
    if (!response.IsSuccessStatusCode)
    {
        return Results.Problem("Failed to fetch users.");
    }
    var result = await response.Content.ReadFromJsonAsync<UserResponse>();
    return result?.Users is not null
        ? Results.Ok(result.Users)
        : Results.NotFound("No users found");

})
.WithName("GetUsers")
.WithSummary("Retrieve All Users Using Simple Way.")
.Produces<List<User>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");

#endregion

#region Static Instance way

app.MapGet("/users-static", async () =>
{
    var response = await StaticHttpClient.staticClient.GetAsync("users");
    if (!response.IsSuccessStatusCode)
    {
        return Results.Problem("Failed to fetch users.");
    }
    var result = await response.Content.ReadFromJsonAsync<UserResponse>();
    return result?.Users is not null
        ? Results.Ok(result.Users)
        : Results.NotFound("No users found");
})
.WithName("Get-Users")
.WithSummary("Retrieve All Users Using Static HttpClient.")
.Produces<List<User>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");
#endregion

#region IHttpClientFactory way

app.MapGet("/users-factory", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient();
    client.BaseAddress = new Uri(basedAddess!);
    var response = await client.GetAsync("users");
    if (!response.IsSuccessStatusCode)
    {
        return Results.Problem("Failed to fetch users.");
    }
    var result = await response.Content.ReadFromJsonAsync<UserResponse>();
    return result?.Users is not null
        ? Results.Ok(result.Users)
        : Results.NotFound("No users found");
})
.WithName("Get-Users-WithFactory")
.WithSummary("Retrieve All Users Using IHttpClientFactory.")
.Produces<List<User>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");

#endregion

#region Named Client way

app.MapGet("/users-namedclient", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient(name: "DummyJson");
    var response = await client.GetAsync("users");
    if (!response.IsSuccessStatusCode)
    {
        return Results.Problem("Failed to fetch users.");
    }
    var result = await response.Content.ReadFromJsonAsync<UserResponse>();
    return result?.Users is not null
        ? Results.Ok(result.Users)
        : Results.NotFound("No users found");
})
.WithName("Get-Users-WithNamedClient")
.WithSummary("Retrieve All Users Using Named Client.")
.Produces<List<User>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");

#endregion

#region Typed Client way

app.MapGet("/users-typed", async ([FromServices] IUserService userApi) =>
{
    var users = await userApi.GetAllUsers();

    return users is not null
        ? Results.Ok(users)
        : Results.NotFound("No users found");
})
.WithName("Get-Users-Typed")
.WithSummary("Retrieve all users using Typed HttpClient")
.Produces<List<User>>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Users");

#endregion

#region Generated Clients

app.MapGet("/posts", async ([FromServices] IPostService postApi) =>
{
    var response = await postApi.GetAllPosts();

    return response is not null
        ? Results.Ok(response)
        : Results.NotFound("No posts found");
})
.WithName("Get-Posts-Refit")
.WithSummary("Retrieve all posts using Generated Client(Refit)")
.Produces<PostResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.WithTags("Posts");

app.MapPost("/posts/add", async (
    [FromBody] Post post,
    [FromServices] IPostService postApi) =>
{
    if (post == null)
        return Results.BadRequest("Invalid post data.");

    var response = await postApi.AddPost(post);

    if (response == null)
        return Results.BadRequest("Failed to create post.");

    return Results.Ok(response);
})
.WithName("Create-Post-Refit")
.WithSummary("Add post using Refit Client")
.Produces<Post>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.WithTags("Posts");


#endregion 

app.Run();
