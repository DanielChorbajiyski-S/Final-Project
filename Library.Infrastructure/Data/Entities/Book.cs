using Library.Infrastructure.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Library.Infrastructure.Data.DbConstants.EntityConstants.UniversalContraints;
using static Library.Infrastructure.Data.DbConstants.EntityConstants.BookContraints;
using System.Text;

namespace Library.Infrastructure.Data.Entities
{
    public class Book
    {
        public Book()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; }

        [MaxLength(maxTitleLength, ErrorMessage = "Title too long")]
        public string Title { get; set; } = string.Empty;
        public GenreEnum Genre { get; set; }
        
        public Author? Author { get; set; }
        [ForeignKey(nameof(Author))]
        public string? AuthorId { get; set; }

        [MaxLength(maxDescriptionLength, ErrorMessage = "Description too long")]
        public string Description { get; set; } = string.Empty;
    }
}
