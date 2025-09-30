using csharp_11.Models;

var repo = new RepositoryUser();

repo.add(new User { Name = "Sergio" });
repo.add(new User { Name = "Deivis" });
repo.add(new User { Name = "Karlos" });
repo.add(new User { Name = "Andres" });

foreach (var user in repo.getAll())
{
    Console.WriteLine("Nombre: " + user.Name);
}