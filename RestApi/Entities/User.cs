using Microsoft.AspNetCore.Identity;
using RestApi.Entities.Enums;

namespace RestApi.Entities;

public class User : IdentityUser<int>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public UserRole Role { get; set; } = UserRole.User;

    // Navigation property
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    public User() { }

    public User(string firstName, string lastName, DateTime birthDate, UserRole role = UserRole.User)
    {
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Role = role;
    }
}