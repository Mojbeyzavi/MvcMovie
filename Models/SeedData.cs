using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace MvcMovie.Models
{
    // This class will add sample movies to the database if it is empty.
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MvcMovieContext(
                serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>()))
            {
                // If there are already movies in the database, skip seeding.
                if (context.Movies.Any())
                {
                    return;
                }

                context.Movies.AddRange(
                    new Movie
                    {
                        Title = "Joker",
                        Genre = "Drama",
                        ReleaseDate = new DateTime(2019, 10, 4),
                        Rating = 9,
                        Price = 10.00m
                    },
                    new Movie
                    {
                        Title = "Gladiator",
                        Genre = "Action",
                        ReleaseDate = new DateTime(2000, 5, 5),
                        Rating = 8,
                        Price = 9.50m
                    },
                    new Movie
                    {
                        Title = "Avengers: Endgame",
                        Genre = "Superhero",
                        ReleaseDate = new DateTime(2019, 4, 26),
                        Rating = 9,
                        Price = 12.00m
                    },
                    new Movie
                    {
                        Title = "Ghostbusters",
                        Genre = "Comedy",
                        ReleaseDate = new DateTime(1984, 3, 13),
                        Rating = 9,
                        Price = 8.99m
                    },
                    new Movie
                    {
                        Title = "Life Is Beautiful",
                        Genre = "Drama",
                        ReleaseDate = new DateTime(1977, 10, 22),
                        Rating = 7,
                        Price = 7.50m
                    },
                    new Movie
                    {
                        Title = "A Separation",
                        Genre = "Drama",
                        ReleaseDate = new DateTime(2011, 3, 16),
                        Rating = 9,
                        Price = 6.00m
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        Genre = "Comedy",
                        ReleaseDate = new DateTime(1986, 2, 23),
                        Rating = 8,
                        Price = 9.99m
                    }
                );

                context.SaveChanges();
            }
        }
    }
}
