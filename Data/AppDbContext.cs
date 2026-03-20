using System;
using DatingApp_be.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatingApp_be.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
}
