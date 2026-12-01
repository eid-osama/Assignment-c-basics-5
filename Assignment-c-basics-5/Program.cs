namespace Assignment_c_basics_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 1
            // Console.WriteLine(book.password);
            // Error: inaccessible, because passeord is private ehic can not be accessed outside of book class
            #endregion

            #region Question 2
            //Console.WriteLine(book.copiesInStock);
            // it compiles , because copiesInStock is internal meaning it can be accessed within the same project
            #endregion

            #region Question 3
            //book.Title = "Clean Code";
            //Console.WriteLine(book.Title);
            #endregion

            #region Question 4
            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion

            #region Question 5
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 6
            //int genreNumber = 1;
            //Genre convertedGenre = (Genre)genreNumber;
            //Console.WriteLine(convertedGenre);
            #endregion

            #region Question 7
            //Genre genre = Genre.Fiction;
            //string genreString = genre.ToString();
            //Console.WriteLine(genreString);
            #endregion

            #region Question 8
            //string genreText = "Science";
            //Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(parsedGenre);
            #endregion

            #region Question 9
            //string invalidGenreText = "Mystery";

            //if (Enum.TryParse(invalidGenreText, out Genre result))
            //{
            //    Console.WriteLine(result);
            //}
            //else
            //{
            //    Console.WriteLine("Unknown genre");
            //}
            #endregion

            #region Task

            //const string Separator = "------------------------------------";

            //Member member = new Member();

            //int id;
            //do
            //{
            //    Console.ForegroundColor = ConsoleColor.Cyan;
            //    Console.Write("Enter Id");
            //    Console.ResetColor();
            //    Console.Write(": ");
            //} while (!(int.TryParse(Console.ReadLine(), out id) && id > 0));
            //member.Id = id;
            //Console.WriteLine(Separator);

            //string? name;
            //do
            //{
            //    Console.ForegroundColor = ConsoleColor.Cyan;
            //    Console.Write("Enter Name");
            //    Console.ResetColor();
            //    Console.Write(": ");
            //    name = Console.ReadLine()?.Trim();
            //} while (string.IsNullOrWhiteSpace(name));
            //member.Name = name;
            //Console.WriteLine(Separator);

            //int age;
            //do
            //{
            //    Console.ForegroundColor = ConsoleColor.Cyan;
            //    Console.Write("Enter Age");
            //    Console.ResetColor();
            //    Console.Write(": ");
            //} while (!int.TryParse(Console.ReadLine(), out age));
            //member.Age = age;
            //Console.WriteLine(Separator);

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine("Choose Gender:");
            //Console.ResetColor();
            //Console.WriteLine("1. Male");
            //Console.WriteLine("2. Female");
            //int genderChoice;
            //do
            //{
            //    Console.ForegroundColor = ConsoleColor.Cyan;
            //    Console.Write("Choice");
            //    Console.ResetColor();
            //    Console.Write(": ");
            //} while (!(int.TryParse(Console.ReadLine(), out genderChoice) && Enum.IsDefined(typeof(Gender), genderChoice)));
            //member.Gender = (Gender)genderChoice;
            //Console.WriteLine(Separator);

            //Console.ForegroundColor = ConsoleColor.Yellow;
            //Console.WriteLine("Choose Membership Type:");
            //Console.ResetColor();
            //Console.WriteLine("1. Standard");
            //Console.WriteLine("2. Premium");
            //int membershipChoice;
            //do
            //{
            //    Console.ForegroundColor = ConsoleColor.Cyan;
            //    Console.Write("Choice");
            //    Console.ResetColor();
            //    Console.Write(": ");
            //} while (!(int.TryParse(Console.ReadLine(), out membershipChoice) && Enum.IsDefined(typeof(MembershipType), membershipChoice)));
            //member.Membership = (MembershipType)membershipChoice;
            //Console.WriteLine(Separator);

            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.WriteLine("====== Member Data ======");
            //Console.ResetColor();

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Id");
            //Console.ResetColor();
            //Console.WriteLine($": {member.Id}");

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Name");
            //Console.ResetColor();
            //Console.WriteLine($": {member.Name}");

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Age");
            //Console.ResetColor();
            //Console.WriteLine($": {member.Age}");

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Gender");
            //Console.ResetColor();
            //Console.WriteLine($": {member.Gender.ToString().ToLower()}");

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Membership");
            //Console.ResetColor();
            //Console.WriteLine($": {member.Membership}");

            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.Write("Membership Price");
            //Console.ResetColor();
            //Console.Write(": ");
            //Console.ForegroundColor = ConsoleColor.Green;
            //Console.WriteLine(member.Price);
            //Console.ResetColor();

            //Console.ReadKey();

        }

            #endregion
    }
    }

