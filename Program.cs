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

        #region Question 2
        // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it
        // compile? Why?
        {
            var book = new Book();
            Console.WriteLine($"book.copiesInStock = {book.copiesInStock} (internal, same assembly, compiles)");
        }
        #endregion

        #region Question 3
        // Add a public string Title; field to Book. Set it and print it from Main.
        {
            var book = new Book();
            book.Title = "Clean Code";
            Console.WriteLine($"book.Title = {book.Title}");
        }
        #endregion

        #region Question 4
        // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
        // assign it Genre.Science, and print it.
        {
            var book = new Book();
            book.Genre = Genre.Science;
            Console.WriteLine($"book.Genre = {book.Genre}");
        }
        #endregion

        #region Question 5
        // Using the Genre enum above, print the underlying int value of Genre.Fiction,
        // Genre.NonFiction, and Genre.Science by casting each to int.
        {
            Console.WriteLine($"Fiction    = {(int)Genre.Fiction}");
            Console.WriteLine($"NonFiction = {(int)Genre.NonFiction}");
            Console.WriteLine($"Science    = {(int)Genre.Science}");
        }
        #endregion

        #region Question 6
        // Given int genreNumber = 1;, cast it into a Genre value and print the result.
        {
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine($"{genreNumber} -> {genre}");
        }
        #endregion

        #region Question 7
        // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print
        // it.
        {
            Genre genre = Genre.Fiction;
            Console.WriteLine($"genre.ToString() = {genre}");
        }
        #endregion

        #region Question 8
        // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
        // print the result.
        {
            string genreText = "Science";
            Genre genre = Enum.Parse<Genre>(genreText);
            Console.WriteLine($"\"{genreText}\" -> {genre}");
        }
        #endregion

        #region Question 9
        // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
        // attempt the conversion. Print "Unknown genre" if it fails.
        {
            string genreText = "Mystery";
            if (Enum.TryParse<Genre>(genreText, out Genre genre))
                Console.WriteLine($"\"{genreText}\" -> {genre}");
            else
                Console.WriteLine("Unknown genre");
        }
        #endregion



    }
}
