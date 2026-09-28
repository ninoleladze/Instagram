# Instagram (Console)

A console app that imitates basic Instagram features, built with **C#, .NET 8 and EF Core (SQL Server)**. Users register and log in, then create, edit, delete and view posts.

## Structure

- Models/ — User, Post
- Services/ — UserService, PostService
- Menus/ — user menu (register / login / logout) and post menu (create / update / delete / view)
- Baza.cs — EF Core DbContext

## Run

```bash
dotnet ef database update --project Instagram
dotnet run --project Instagram
```
