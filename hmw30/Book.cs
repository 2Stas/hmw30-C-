using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace hmw30
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public bool isAvailable { get; set; } = true;

        public int LibraryId { get; set; }

        public Library Library { get; set; }

    }
}
