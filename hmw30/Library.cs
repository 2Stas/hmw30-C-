using System;
using System.Collections.Generic;
using System.Text;

namespace hmw30
{
    public class Library
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Location { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
