namespace GN50_C_Basic05_C_Basic05;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the question text from the sheet above it.
internal class Program
{
    static void Main(string[] args)
    {
        #region Question 1
        // Add a private string password = "secret"; field to a Book class. Try to print it from
        // Main (outside the class). What happens, and why?
        {
            var book = new Book();
            // Console.WriteLine(book.password); // CS0122: 'Book.password' is inaccessible due to its protection level
            Console.WriteLine("book.password from Main -> compile-time error CS0122 (private is class-only).");
            Console.WriteLine($"The class exposes a safe read-only view instead: {book.PasswordLengthHint}");
        }
        #endregion



    }
}
