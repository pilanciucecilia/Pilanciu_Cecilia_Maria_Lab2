using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Pilanciu_Cecilia_Maria_Lab2.Models;

namespace Pilanciu_Cecilia_Maria_Lab2.Data
{
    public class Pilanciu_Cecilia_Maria_Lab2Context : DbContext
    {
        public Pilanciu_Cecilia_Maria_Lab2Context (DbContextOptions<Pilanciu_Cecilia_Maria_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Pilanciu_Cecilia_Maria_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
