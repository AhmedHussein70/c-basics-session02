namespace AssignmentTwo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            object bookObject = new Book();

            ((Book)bookObject).Title = "The Great Gatsby";
            ((Book)bookObject).Pages = 180;

            Console.WriteLine($"Name : {((Book)bookObject).Title}");
            Console.WriteLine($"Pages : {((Book)bookObject).Pages}");

            Console.WriteLine(((Book)bookObject).ToString());

            Console.WriteLine(bookObject.Equals(bookObject));

            Console.WriteLine(((Book)bookObject).GetHashCode());

            Console.WriteLine(((Book)bookObject).GetType());

            //------------------------------------------------------------


            //#region
            //int pages = 464;
            //#endregion

            //--------------------------------


            try
            {
                int x = 0;
                int result = 10 / x;
            }
            catch (Exception)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }

            //------------------------------------------------------------

            int pages = 300;
            double pagesInDouble = pages;

            //------------------------------------------------------------

            double price = 49.99;
            int priceInInt = (int)price;

            //------------------------------------------------------------

            string pagesText = "464";
            int pagesInInt = Convert.ToInt32(pagesText);


            //------------------------------------------------------------

            string yearText = "2023";
            int yearInInt = int.Parse(yearText);


            string badText = "abc";
            bool isValid = int.TryParse(badText, out int badValue);
            if (isValid)
                Console.WriteLine(badValue);
            else
                Console.WriteLine("Invalid number");

            //------------------------------------------------------------

            int pagess = 464;

            pagesText = pagess.ToString();

            Console.WriteLine(pagesText.GetType());

            //------------------------------------------------------------

            object copies = 100;

            int copiesInInt = (int)copies;

            Console.WriteLine(copies);
            Console.WriteLine(copiesInInt);

            //------------------------------------------------------------

            int? year = null;

            Console.WriteLine(year.HasValue);

            year = 2023;

            Console.WriteLine(year);

            //------------------------------------------------------------

            string? reviewer = null;

            Console.WriteLine(string.IsNullOrEmpty(reviewer));

            //------------------------------------------------------------

            Book? book = null;

            Console.WriteLine(book?.Title);
            Console.WriteLine(book?.Pages);

            //------------------------------------------------------------

            Console.WriteLine(book?.Title ?? "Untitled");

            string? title = null;
            Console.WriteLine(title ?? "Untitled");
            title ??= "Untitled";

            //------------------------------------------------------------

            string? name = "Ahmed";

            string confirmedName = name!;
        }
    }
}
