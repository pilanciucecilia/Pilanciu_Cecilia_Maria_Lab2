using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pilanciu_Cecilia_Maria_Lab2.Data;
using Pilanciu_Cecilia_Maria_Lab2.Models;

namespace Pilanciu_Cecilia_Maria_Lab2.Pages.Borrowings
{
    public class CreateModel : PageModel
    {
        private readonly Pilanciu_Cecilia_Maria_Lab2.Data.Pilanciu_Cecilia_Maria_Lab2Context _context;

        public CreateModel(Pilanciu_Cecilia_Maria_Lab2.Data.Pilanciu_Cecilia_Maria_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var bookList = _context.Book
            .Include(b => b.Author)
            .Select(x => new
            {
                x.ID,
                BookFullName = x.Title + " - " + x.Author.LastName + " " + x.Author.FirstName
            });

            ViewData["BookID"] = new SelectList(_context.Book, "ID", "ID");
            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "ID");
            return Page();
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Borrowing.Add(Borrowing);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
