using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Infrastructure.Data.DbConstants
{
    public static class EntityConstants
    {
        public static class UniversalContraints
        {
            public const int maxDescriptionLength = 500;
        }
        public static class BookContraints
        {
            public const int maxTitleLength = 100;
        }
        public static class AuthorContraints
        {
            public const int maxNameLength = 40;
        }
    }
}
