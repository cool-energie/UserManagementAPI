using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
// Add logging middleware
app.UseRequestResponseLogging();
// Add global exception handler
app.UseGlobalExceptionHandler();
// Add token validation middleware
app.UseTokenValidation();

var users = new Dictionary<int, User>();
var nextId = 1;

// CREATE
app.MapPost("/api/users", (User user) =>
{
    try
    {
        user.Id = nextId++;
        users[user.Id] = user;
        return Results.Created($"/api/users/{user.Id}", user);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error creating user: {ex.Message}");
    }
});

// READ ALL (with pagination)
app.MapGet("/api/users", (int? page, int? pageSize) =>
{
    try
    {
        var p = page ?? 1;
        var ps = pageSize ?? 20;
        var pagedUsers = users.Values
                              .Skip((p - 1) * ps)
                              .Take(ps)
                              .ToList();
        return Results.Ok(pagedUsers);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error retrieving users: {ex.Message}");
    }
});

// READ BY ID
app.MapGet("/api/users/{id}", (int id) =>
{
    try
    {
        return users.TryGetValue(id, out var user)
            ? Results.Ok(user)
            : Results.NotFound();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error retrieving user: {ex.Message}");
    }
});

// UPDATE
app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    try
    {
        if (!users.ContainsKey(id)) return Results.NotFound();

        var user = users[id];
        user.Username = updatedUser.Username;
        user.Email = updatedUser.Email;
        user.PasswordHash = updatedUser.PasswordHash;
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error updating user: {ex.Message}");
    }
});

// DELETE
app.MapDelete("/api/users/{id}", (int id) =>
{
    try
    {
        return users.Remove(id)
            ? Results.NoContent()
            : Results.NotFound();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error deleting user: {ex.Message}");
    }
});

// Example error endpoint
app.MapGet("/api/test-error", () =>
{
    throw new Exception("Something went wrong!"); // This will be caught
});

// Example protected endpoint
app.MapGet("/api/secure-data", () => Results.Ok("This is protected data"));

app.Run();

// User model
public class User
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}


/* ACTIVITY 1
    prompt: "please help me to generate crud api endpoints for a user managment system in c# .net core 10"   
    prompt: Generate the routes in the Program.cs file.


ACTIVITY 2
prompt 1: "help me to identify issues:
Missing validation for user input fields (e.g., empty names or invalid emails).

Lack of error handling for failed database lookups.

Performance bottlenecks in the GET /users endpoint."   

prompt 2: "can you Implement try-catch blocks to handle unhandled exceptions ?"

prompt 3: "can you Optimize queries or logic to improve performance ?"

ACTIVITY 3: 
prompt 1: "please create middleware that:

Catches unhandled exceptions.

Return consistent error responses in JSON format (e.g., { "error": "Internal server error." })"

prompt 2: "please write middleware that:

Validates tokens from incoming requests.

Allows access only to users with valid tokens.

Returns a 401 Unauthorized response for invalid tokens."
*/

