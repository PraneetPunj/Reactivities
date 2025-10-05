using System;

using Microsoft.EntityFrameworkCore;
using Domain;
namespace Persistence;

public class AppDbContext: DbContext
{
    public required DbSet<Activity> Activities { get; set; }
}

