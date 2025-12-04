using System;
using System.Collections.Frozen;
using System.Data.Common;
using System.Security.Claims;
using MasterNet.Domain;
using MasterNet.Persistence.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MasterNet.Persistence;

public static class SeedDatabase
{

    public static async Task SeedRolesAndUsersAsync(
        DbContext context,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        try
        {
            var userManager = context.GetService<UserManager<AppUser>>();
            var roleManager = context.GetService<RoleManager<IdentityRole>>();
           
            
            if(userManager.Users.Any()) return;

            var adminId = "21768de2-d1f4-48fb-8b77-13e132addcb2";
            var clientId = "68b7633e-41c9-4e73-accb-0f5e7b56342f";

            var roleAdmin = new IdentityRole
            {
                Id = adminId,
                Name = CustomRoles.ADMIN,
                NormalizedName = CustomRoles.ADMIN.ToUpperInvariant()
            };
            var roleClient = new IdentityRole
            {
                Id = clientId,
                Name = CustomRoles.CLIENT,
                NormalizedName = CustomRoles.CLIENT.ToUpperInvariant()
            };
            if(!await roleManager.RoleExistsAsync(CustomRoles.ADMIN))
            {
                await roleManager.CreateAsync(roleAdmin);
            }
            if(!await roleManager.RoleExistsAsync(CustomRoles.CLIENT))
            {
                await roleManager.CreateAsync(roleClient);
            }
            var adminUser = new AppUser
            {
                Id = adminId,
                nombreCompleto = "Omar Diaz",
                UserName = "diazr98",
                Email = "admin@example.com"

            };

            await userManager.CreateAsync(adminUser, "Admin123$");
            var clientUser = new AppUser
            {
                Id = clientId,
                nombreCompleto = "Cliente Demo",
                UserName = "cliente1",
                Email = "cliente1@example.com"
            };

            await userManager.CreateAsync(clientUser, "Client123$");    

            await userManager.AddToRoleAsync(adminUser, CustomRoles.ADMIN);
            await userManager.AddToRoleAsync(clientUser, CustomRoles.CLIENT);

         
            await roleManager.AddClaimAsync(
                roleAdmin, 
                new Claim(CustomClaims.POLICIES,PolicyMaster.CURSO_READ)
                );

            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.CURSO_WRITE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,  
                new Claim(CustomClaims.POLICIES,PolicyMaster.CURSO_UPDATE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.CURSO_DELETE)
                );

            await roleManager.AddClaimAsync(
                roleAdmin, 
                new Claim(CustomClaims.POLICIES,PolicyMaster.INSTRUCTOR_READ)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.INSTRUCTOR_WRITE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.INSTRUCTOR_UPDATE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.INSTRUCTOR_DELETE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin, 
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_READ)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_WRITE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_UPDATE)
                );
            await roleManager.AddClaimAsync(
                roleAdmin,
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_DELETE)
                );
            await roleManager.AddClaimAsync(
                roleClient, 
                new Claim(CustomClaims.POLICIES,PolicyMaster.CURSO_READ)
                );
            await roleManager.AddClaimAsync(
                roleClient,
                new Claim(CustomClaims.POLICIES,PolicyMaster.INSTRUCTOR_READ)
                );
            await roleManager.AddClaimAsync(
                roleClient,
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_READ)
                );
            await roleManager.AddClaimAsync(
                roleClient,
                new Claim(CustomClaims.POLICIES,PolicyMaster.COMENTARIO_WRITE)
                );

        }
        catch(Exception ex)
        {
            logger?.LogWarning(ex,"Fallo al crear la base de datos");
        }
    }   
    public static async Task SeedPreciosAsync(MasteNetDbContext context, ILogger logger, CancellationToken cancellationToken)
    {

        try
        {
            if(context.Precios is null || context.Precios.Any()) return;
            var jsonString = GetJsonFile("precios.json");

            if(jsonString is null) return;

            var precios = JsonConvert.DeserializeObject<List<Precio>>(jsonString);

            if(precios is null || precios?.Any() == false) return; 

            context.Precios!.AddRange(precios!);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch(Exception ex)
        {
            logger?.LogWarning(ex,"Fallo al crear la base de datos");
        }
        
    }

      public static async Task SeedInstructoresAsync(MasteNetDbContext context, ILogger logger, CancellationToken cancellationToken)
    {

        try
        {
            if(context.Instructores is null || context.Instructores.Any()) return;
            var jsonString = GetJsonFile("instructores.json");

            if(jsonString is null) return;
            var instructors = JsonConvert.DeserializeObject<List<Instructor>>(jsonString);

            if(instructors is null || instructors?.Any() == false) return; 
            context.Instructores!.AddRange(instructors!);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch(Exception ex)
        {
            logger?.LogWarning(ex,"Fallo al crear la base de datos");
        }
        
    }
  public static async Task SeedCalificacionesAsync(MasteNetDbContext context, ILogger logger, CancellationToken cancellationToken)

    {

        try
        {
            if(context.Calificaciones is null || context.Calificaciones.Any()) return;
            var jsonString = GetJsonFile("calificaciones.json");
            if(jsonString is null) return;
            var calificaciones = JsonConvert.DeserializeObject<List<Calificacion>>(jsonString);

            if(calificaciones is null || calificaciones?.Any() == false) return; 

            foreach(var ca in calificaciones!)
            {
               ca.Curso = null;
            }
            context.Calificaciones.AddRange(calificaciones!);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch(Exception ex)
        {
            logger?.LogWarning(ex,"Fallo al crear la base de datos");
        }
        
    }

      public static async Task SeedCursosAsync(MasteNetDbContext context, ILogger logger, CancellationToken cancellationToken)
    {

        try
        {
            if(context.Cursos is null || context.Cursos.Any()) return;
            var jsonString = GetJsonFile("cursos.json");
            if(jsonString is null) return;
            var instructores = context.Instructores!.ToFrozenDictionary(p => p.Id, p => p);
            var precios = context.Precios!.ToFrozenDictionary(p => p.Id, p => p);

            var arraycursos = JArray.Parse(jsonString);
            var cursosDb = new List<Curso>();
            foreach (var item in arraycursos!)
            {
                
                var idString = item!["Id"]?.ToString();
                if (!Guid.TryParse(idString, out var cursoId))
                {
                    cursoId = Guid.NewGuid();
                }
                    var titulo = item!["Titulo"]?.ToString() ;
                   var descripcion = item!["Descripcion"]?.ToString();
                   DateTime? fechaPublicacion = null;
                   var fechaPublicacionString = item!["FechaPublicacion"]?.ToString();
                   if(!string.IsNullOrWhiteSpace(fechaPublicacionString) && DateTime.TryParse(fechaPublicacionString, out var fechaParsed))
                   {
                    fechaPublicacion = fechaParsed;
                   }

                   var curso = new Curso
                   {
                    Id = cursoId,
                    Titulo = titulo!,
                    Descripcion = descripcion!,
                    Calificaciones = new List<Calificacion>(),
                    Precios = new List<Precio>(),
                    Instructores = new List<Instructor>(),
                    CursoInstructores = new List<CursoInstructor>(),
                    CursoPrecios = new List<CursoPrecio>(),
                    Photos = new List<Photo>(),
                    FechaPublicacion = fechaPublicacion
                   };

                   if(item["Precios"] is JArray preciosArray)
                    {
                        foreach(var pid in preciosArray)
                        {
                           var idt = new Guid(pid.ToString()!);
                           if(precios.TryGetValue(idt, out var precio))
                            {
                                
                                curso.Precios.Add(precio);
                            }
                        }
                    }

                      if(item["Instructores"] is JArray instructoresArray)
                    {
                        foreach(var pid in instructoresArray)
                        {
                           var idt = new Guid(pid.ToString()!);
                           if(instructores.TryGetValue(idt, out var instructor))
                            {
                                
                                curso.Instructores.Add(instructor);
                            }
                        }
                    }


                    cursosDb.Add(curso);
                
            }

            await context.Cursos!.AddRangeAsync(cursosDb);
            await context.SaveChangesAsync(cancellationToken);
            
        }
        catch(Exception ex)
        {
            logger?.LogWarning(ex,"Fallo al crear la base de datos");
        }
        
    }
    private static string GetJsonFile(String fileName)
    {
        var forma1 = Path.Combine(Directory.GetCurrentDirectory(),"src/MasterNet.Persistence/SeedData", fileName);
        var forma2 = Path.Combine(Directory.GetCurrentDirectory(),"SeedData", fileName);
        var forma3 = Path.Combine(AppContext.BaseDirectory,"SeedData", fileName);
        if (File.Exists(forma1))
        {
            return File.ReadAllText(forma1);
        }
        else if (File.Exists(forma2))
        {
            return File.ReadAllText(forma2);
        }
        else if (File.Exists(forma3))
        {
            return File.ReadAllText(forma3);
        }
        else
        {
            throw new FileNotFoundException("No se encontró el archivo JSON de seed data.", fileName);
        }
    }

}
