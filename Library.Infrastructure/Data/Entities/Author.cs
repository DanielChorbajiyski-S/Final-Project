using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Library.Infrastructure.Data.DbConstants.EntityConstants.UniversalContraints;
using static Library.Infrastructure.Data.DbConstants.EntityConstants.AuthorContraints;
using System.Text;

namespace Library.Infrastructure.Data.Entities
{
    public class Author
    {
        public Author()
        {
            this.Id = Guid.NewGuid().ToString();
        }
        [Key]
        public string Id { get; set; }

        [MaxLength(maxNameLength, ErrorMessage = "Name too long")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(maxDescriptionLength, ErrorMessage ="Description too long")]
        public string Description { get; set; } = string.Empty;
    }
}
