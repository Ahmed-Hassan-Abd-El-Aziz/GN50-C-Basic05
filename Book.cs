namespace GN50_C_Basic05_C_Basic05;

public enum Genre { Fiction, NonFiction, Science }

public class Book
{
    // Q1: private - visible only inside this class.
    private string password = "secret";

    // Q2: internal - visible anywhere in this assembly, so Main can read it.
    internal int copiesInStock = 5;

    // Q3: public field.
    public string Title = string.Empty;

    public Genre Genre { get; set; } = Genre.Fiction;

    /// <summary>Public read-only view of the private field, the proper way in.</summary>
    public string PasswordLengthHint => $"password length is {password.Length}";
}
