using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;


namespace Library.Infrastructure.Data.Entities
{
    public class User : IdentityUser
    {
        public List<Book> Completed { get; set; } = null!;
    }
}
