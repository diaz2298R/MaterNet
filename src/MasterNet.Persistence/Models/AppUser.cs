using System;
using Microsoft.AspNetCore.Identity;

namespace MasterNet.Persistence.Models;

public class AppUser : IdentityUser
{
    public string? nombreCompleto { get; set; }
    public string? Carrera { get; set; }


}
