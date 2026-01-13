using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MvcMovieContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<MvcMovieContext>>() ))
            {
                // Look for any movies.
                if (context.Movie.Any())
                {
                    return;   // DB has been seeded
                }

                context.Movie.AddRange(
                    // Tutorial movies
                    new Movie
                    {
                        Title = "When Harry Met Sally",
                        ReleaseDate = DateTime.Parse("1989-2-12"),
                        Genre = "Romantic Comedy",
                        Rating = "R",
                        Price = 7.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1989-6-16"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Rio Bravo",
                        ReleaseDate = DateTime.Parse("1959-4-15"),
                        Genre = "Western",
                        Rating = "NR",
                        Price = 3.99M
                    },

                    // ⭐ Student-added favorite movies
                    new Movie
                    {
                        Title = "Star Wars: A New Hope",
                        ReleaseDate = DateTime.Parse("1977-5-25"),
                        Genre = "SciFi",
                        Rating = "PG",
                        Price = 12.99M
                    },
                    new Movie
                    {
                        Title = "Harry Potter and the Sorcerer's Stone",
                        ReleaseDate = DateTime.Parse("2001-11-16"),
                        Genre = "Fantasy",
                        Rating = "PG",
                        Price = 11.99M
                    },
                    new Movie
                    {
                        Title = "The Lion King",
                        ReleaseDate = DateTime.Parse("1994-6-15"),
                        Genre = "Animation",
                        Rating = "G",
                        Price = 10.99M
                    }
                );

                context.SaveChanges();
            }
        }
    }
}
