using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RestApi.Entities;
using RestApi.Entities.Enums;

namespace RestApi.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager)
    {
        if (await context.Users.AnyAsync())
        {
            Console.WriteLine("La base de données contient déjà des données. Seeding ignoré.");
            return;
        }

        Console.WriteLine("Début du seeding de la base de données...");

        // 1. Créer les rôles
        if (!await roleManager.RoleExistsAsync(Roles.User))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(Roles.User));
        }

        if (!await roleManager.RoleExistsAsync(Roles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(Roles.Admin));
        }

        Console.WriteLine("✓ Rôles créés");

        // 2. Seeder les utilisateurs avec UserManager et assigner les rôles
        var usersData = new[]
        {
            new { FirstName = "Alice", LastName = "Martin", Email = "alice@example.com", BirthDate = new DateTime(1990, 5, 15), Role = UserRole.Admin },
            new { FirstName = "Bob", LastName = "Dupont", Email = "bob@example.com", BirthDate = new DateTime(1985, 8, 22), Role = UserRole.User },
            new { FirstName = "Charlie", LastName = "Bernard", Email = "charlie@example.com", BirthDate = new DateTime(1995, 3, 10), Role = UserRole.User }
        };

        var users = new List<User>();
        foreach (var userData in usersData)
        {
            var user = new User
            {
                UserName = userData.Email,
                Email = userData.Email,
                FirstName = userData.FirstName,
                LastName = userData.LastName,
                BirthDate = userData.BirthDate,
                Role = userData.Role,
                EmailConfirmed = true // Confirmer l'email pour le seeding
            };

            // UserManager gère le hashing du mot de passe automatiquement
            var result = await userManager.CreateAsync(user, "Password123!");

            if (result.Succeeded)
            {
                // Assigner le rôle ASP.NET Identity pour compatibilité
                var roleName = userData.Role == UserRole.Admin ? Roles.Admin : Roles.User;
                await userManager.AddToRoleAsync(user, roleName);
                users.Add(user);
            }
            else
            {
                Console.WriteLine($"Erreur lors de la création de l'utilisateur {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        Console.WriteLine($"✓ {users.Count} utilisateurs créés avec rôles assignés");

        // 3. Seeder les salles de réunion
        var rooms = new List<Room>
        {
            new Room { Name = "Salle Atlantique", Capacity = 10 },
            new Room { Name = "Salle Pacifique", Capacity = 20 },
            new Room { Name = "Salle Méditerranée", Capacity = 8 },
            new Room { Name = "Salle Caraïbes", Capacity = 15 },
            new Room { Name = "Salle Baltique", Capacity = 6 }
        };

        await context.Rooms.AddRangeAsync(rooms);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ {rooms.Count} salles de réunion créées");

        // 4. Seeder les réservations
        var reservations = new List<Reservation>();
        var random = new Random();

        // Créer des réservations pour les utilisateurs non-admin
        var regularUsers = users.Where(u => u.Role == UserRole.User).ToList();

        foreach (var user in regularUsers)
        {
            // Créer 2-4 réservations par utilisateur
            var reservationCount = random.Next(2, 5);
            for (int i = 0; i < reservationCount; i++)
            {
                var room = rooms[random.Next(rooms.Count)];
                var startDate = DateTime.Now.AddDays(random.Next(1, 30));
                var duration = random.Next(1, 5); // Durée entre 1 et 4 heures
                var endDate = startDate.AddHours(duration);

                var reservation = new Reservation
                {
                    UserId = user.Id,
                    RoomId = room.Id,
                    StartDate = startDate,
                    EndDate = endDate
                };
                reservations.Add(reservation);
            }
        }

        await context.Reservations.AddRangeAsync(reservations);
        await context.SaveChangesAsync();
        Console.WriteLine($"✓ {reservations.Count} réservations créées");

        Console.WriteLine("✅ Seeding terminé avec succès !");
    }
}
