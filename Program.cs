namespace Assignment_5
{
    
        enum Genre
        {
            Fiction,
            NonFiction,
            Science
        }

        class Book
        {
            private string password = "secret";
            internal int copiesInStock = 5;
            public string Title;
            public Genre Genre { get; set; }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Book book = new Book();

            // Q1: Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

            //Console.WriteLine(book.password);        compiler error


            // Q2: Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?

            Console.WriteLine("Copies In Stock: " + book.copiesInStock);


                // Q3: Add a public string Title; field to Book. Set it and print it from Main.

                book.Title = "C# Programming";
                Console.WriteLine("Book Title: " + book.Title);


                // Q4: Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.

                book.Genre = Genre.Science;
                Console.WriteLine("Book Genre: " + book.Genre);


                // Q5: Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

                Console.WriteLine("Fiction: " + (int)Genre.Fiction);
                Console.WriteLine("NonFiction: " + (int)Genre.NonFiction);
                Console.WriteLine("Science: " + (int)Genre.Science);


                // Q6: Given int genreNumber = 1;, cast it into a Genre value and print the result.

                int genreNumber = 1;
                Genre convertedGenre = (Genre)genreNumber;
                Console.WriteLine("Converted Genre: " + convertedGenre);


                // Q7: Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

                Genre genre = Genre.Fiction;
                string genreString = genre.ToString();
                Console.WriteLine("Genre String: " + genreString);


                // Q8: Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.

                string genreText = "Science";
                Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
                Console.WriteLine("Parsed Genre: " + parsedGenre);


                // Q9: Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion. Print "Unknown genre" if it fails.

                string invalidGenreText = "Mystery";

                if (Enum.TryParse<Genre>(invalidGenreText, out Genre result))
                {
                    Console.WriteLine("Genre: " + result);
                }
                else
                {
                    Console.WriteLine("Unknown genre");
                }
            }
        }
    }

