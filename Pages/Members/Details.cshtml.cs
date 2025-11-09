using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pilanciu_Cecilia_Maria_Lab2.Data;
using Pilanciu_Cecilia_Maria_Lab2.Models;

namespace Pilanciu_Cecilia_Maria_Lab2.Pages.Members
{
    public class DetailsModel : PageModel
    {
        private readonly Pilanciu_Cecilia_Maria_Lab2.Data.Pilanciu_Cecilia_Maria_Lab2Context _context;

        public DetailsModel(Pilanciu_Cecilia_Maria_Lab2.Data.Pilanciu_Cecilia_Maria_Lab2Context context)
        {
            _context = context;
        }

        public Member Member { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Member.FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }
            else
            {
                Member = member;
            }
            return Page();
        }
    }
}
