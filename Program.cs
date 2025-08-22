using System.Linq;
using System.Threading;
using static LinQ.ListGenerator;
namespace LinQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Get first Product out of Stock 
            //var result = ProductList.Where(p => p.UnitsInStock == 0).Take(1).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question 2
            //Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var result = ProductList.Where(p => p.UnitPrice > 1000).Take(1).ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question 3
            //Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(n => n > 5).Skip(1).Take(1);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            //LINQ ordering Operator
            #region Question 1
            //1. Sort a list of products by name
            //var result = ProductList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question 2
            //Uses a custom comparer to do a case-insensitive sort of the words in an array.
            String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result = Arr.Select(x => x).OrderBy(x => x , StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }

            #endregion

            #region Question 3
            //3. Sort a list of products by units in stock from highest to lowest.
            //var result = ProductList.OrderBy(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item); 
            //}

            #endregion

            #region Question 4
            //Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var result = Arr.OrderBy(x => x.Length).ThenBy(x=>x);
            //foreach (var item in result)
            //{
            //     Console.WriteLine(item);
            //}

            #endregion

            #region Question 5
            //Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(p => p.Length).ThenBy(p => p, StringComparer.OrdinalIgnoreCase);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 6
            //Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Question 7
            //Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(x => x.Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in result)
            //{
            //      Console.WriteLine(item);
            //}

            #endregion

            #region Question 8 
            // Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //List<string> reversedString = new List<string>();

            //for (int i = 0; i < Arr.Length; i++)
            //{
            //    reversedString.Add(new String(Arr[i].Reverse().ToArray()));
            //}

            //var result = reversedString.Where(x => x[1] == 'i');

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion

            // Transformation operators
            #region Question 1
            //Return a sequence of just the names of a list of products
            //var result = ProductList.Select(x => x.ProductName);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item); 
            //}
            #endregion

            #region Question 2
            //Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(x => new { upperCaseWords = x.ToUpper() , lowerCaseWords = x.ToLower() });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 3
            //Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var results = ProductList.Select(p => new {p.ProductID,productName = p.ProductName , price = p.UnitPrice });
            //foreach (var item in results)
            //{
            //    Console.WriteLine(item); 
            //}

            #endregion

            #region Question 4
            //Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((x,i) => new {number = x ,inPlace = x == i });

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 5
            //Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };


            #endregion

            #region Question 6
            //Select all orders where the order total is less than 500.
            //var result = from c in CustomerList
            //             from o in c.Orders
            //             where o.Total < 500
            //             select o;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Question 7
            //Select all orders where the order was made in 1998 or later.
            //var result = from c in CustomerList
            //             from o in c.Orders
            //             where o.OrderDate > new DateTime(1997,12,31)
            //             select o;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
        }
    }
}
