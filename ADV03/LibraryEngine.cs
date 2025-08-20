using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV03
{
    public class LibraryEngine
    {
        // a. Create User Defined Delegate with the same signature of methods
        //existed in Bookfunctions class.

        public static void ProcessBooks(List<Book> blist, BookFunction fPtr)
        {
            foreach(Book B in blist)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        // b. Use the Proper build in delegate.

        public static void ProcessBooksFunc(List<Book> blist, Func<Book, string>fPtr)
        {
            foreach (Book B in blist)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
}
