using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Library.Infrastructure.Data.Entities
{
    public class BorrowRecord
    {
        public Book? Book { get; set; }
        [ForeignKey(nameof(Book))]
        public string? BookId { get; set; }

        public User? Borrower { get; set; }
        [ForeignKey(nameof(Borrower))]
        public string? UserId { get; set; }
    }
}
