namespace Week3_LINQ2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region BookList
            List<Book> BookList = [
                 new Book { BookId = 1,  Title = "Dune", Genre = "Sci-Fi", Price = 14.99m, CopiesInStock = 12 },
             new Book { BookId = 2,  Title = "Neuromancer", Genre = "Sci-Fi", Price = 11.50m, CopiesInStock = 0 },
             new Book { BookId = 3,  Title = "Foundation", Genre = "Sci-Fi", Price = 13.25m, CopiesInStock = 7 },
             new Book { BookId = 4,  Title = "The Hobbit", Genre = "Fantasy", Price = 70.99m, CopiesInStock = 20 },
             new Book { BookId = 5,  Title = "The Name of the Wind", Genre = "Fantasy", Price = 15.75m, CopiesInStock = 5 },
             new Book { BookId = 6,  Title = "Mistborn: The Final Empire", Genre = "Fantasy", Price = 14.00m, CopiesInStock = 0 },
             new Book { BookId = 7,  Title = "The Girl with the Dragon Tattoo", Genre = "Mystery", Price = 10.99m, CopiesInStock = 9 },
             new Book { BookId = 8,  Title = "Gone Girl", Genre = "Mystery", Price = 50.99m, CopiesInStock = 14 },
             new Book { BookId = 9,  Title = "And Then There Were None", Genre = "Mystery", Price = 9.50m, CopiesInStock = 3 },
             new Book { BookId = 10, Title = "Sapiens: A Brief History of Humankind", Genre = "Non-Fiction", Price = 18.99m, CopiesInStock = 16 },
             new Book { BookId = 11, Title = "Atomic Habits", Genre = "Non-Fiction", Price = 16.50m, CopiesInStock = 0 },
             new Book { BookId = 12, Title = "Educated", Genre = "Non-Fiction", Price = 14.49m, CopiesInStock = 8 },
             new Book { BookId = 13, Title = "The Shining", Genre = "Horror", Price = 60.25m, CopiesInStock = 6 },
             new Book { BookId = 14, Title = "Dracula", Genre = "Horror", Price = 8.99m, CopiesInStock = 11 },
             new Book { BookId = 15, Title = "It", Genre = "Horror", Price = 17.99m, CopiesInStock = 0 },
             new Book { BookId = 16, Title = "Pride and Prejudice", Genre = "Classic", Price = 9.99m, CopiesInStock = 15 }
                 ];
            #endregion

            #region Part 1: Ordering
            #region 1. Order the books by price, lowest to highest.
            //var result = BookList.OrderBy(b=>b.Price);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 2. Order the books by CopiesInStock descending; on ties, order by price ascending.
            //var result = BookList.OrderByDescending(b => b.CopiesInStock).ThenBy(b => b.Price);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #region 3. Order the books by Genre, then by Title.
            //var result = BookList.OrderBy(b => b.Genre).ThenBy(b => b.Title);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion
            #endregion


            #region Part 2: Element Operators
            #region 4. Get the first book priced above 50.
            //var result = BookList.Where(b=>b.Price>50).FirstOrDefault();
            //    Console.WriteLine(result);
            #endregion
            #region 5. Get the last book with CopiesInStock = 0, and handle the not-found case without throwing an exception.
            //var result = BookList.Where(b=>b.CopiesInStock==0).LastOrDefault();
            //    Console.WriteLine(result);
            #endregion
            #region 6. Try Single() with a condition that matches more than one book. Explain in a comment why the exception occurs, then fix the code so it works.
            ////It throws exception because there is more than one element that matches the condition and there must be only one element
            ////that meets the condition so it can work properly 
            ////var result = BookList.Where(b => b.CopiesInStock == 0).SingleOrDefault();
            ////fix
            //var result = BookList.Where(b => b.CopiesInStock == 0).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion
            #region 7. Try First() on an empty List<Book>, then fix it with FirstOrDefault().
            ////throws error
            ////var result = BookList.Where(b => b.CopiesInStock == 1000).First();
            ////return null
            //var result = BookList.Where(b => b.CopiesInStock == 1000).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion

            #endregion

            #region Part 3: Casting

            #region 8. Convert the out-of-stock books to a Dictionary<long, string> (Key = BookId, Value = Title).
            //var result = BookList.Where(b => b.CopiesInStock ==0).ToDictionary(b=>b.BookId,b=>b.Title);
            //foreach(var item in result)
            //    Console.WriteLine(item);

            #endregion
            #region 9. Convert the distinct Genre names to a HashSet<string>.
            //var result = BookList.Select(b=>b.Genre).ToHashSet();
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion


            #endregion

            #region Part 4: Aggregate
            #region 10. Count the books whose CopiesInStock is less than 5.
            //var result = BookList.Where(b => b.CopiesInStock < 5).Count();
            //Console.WriteLine(result);
            #endregion
            #region 11. Find the most and least expensive book (use MaxBy and MinBy).
            //var resultMax = BookList.MaxBy(b => b.Price);
            //var resultMin = BookList.MinBy(b => b.Price);
            //Console.WriteLine($"Max Price:{resultMax}");
            //Console.WriteLine($"Min Price:{resultMin}");
            #endregion
            #region 12. Find the average book price for each Genre.
            //var result = BookList.GroupBy(b => b.Genre).Select(g=> new {Genere=g.Key, AvgPrice = g.Average(b=>b.Price) });
            //foreach (var item in result)
            //    Console.WriteLine($"Genere:{item.Genere}, AvgPrice:{item.AvgPrice}");
            #endregion
            #region 13. Compute the total value of the whole inventory (Price * CopiesInStock).
            //var result = BookList.Select(b => new { inventoryPerBook = b.Price * b.CopiesInStock }).Sum(b => b.inventoryPerBook);
            //Console.WriteLine($"the whole inventory:{result}");
            #endregion
            #region 14. Using Aggregate, join the titles of the first 3 books into one string: Title1 | Title2 | Title3.
            //var result = BookList.Select(b => b.Title).Take(3).Aggregate((c, n) => $"{c} | {n}");
            //Console.WriteLine(result);
            #endregion

            #endregion

            #region Part 5: Generation
            #region 15. Using Enumerable.Range, generate the numbers 1 to 100 and print only the even numbers divisible by 5.
            //var result = Enumerable.Range(1, 100);
            //foreach (var i in result)
            //    if (i%2==0 && i%5==0)
            //    Console.WriteLine(i);

            #endregion
            #region 16. Using Enumerable.Repeat, create an array containing the word "LINQ" repeated 5 times.
            //var result = Enumerable.Repeat("LINQ", 5);
            //foreach (var i in result)
            //        Console.WriteLine(i);

            #endregion

            #endregion

            #region Part 6: Set Operators

            #region 17. Given the sequences below, print Union, Intersect, Except and Concat, and write a comment explaining the difference between Union and Concat.
            //var seq1 = Enumerable.Range(0, 20);
            //var seq2 = Enumerable.Range(10, 20);
            //var unionResult = seq1.Union(seq2);
            //var intersectResult = seq1.Intersect(seq2);
            //var exceptResult = seq1.Except(seq2);
            //var concatResult = seq1.Concat(seq2);

            //Console.WriteLine("unionResult");
            //foreach (var item in unionResult)
            //    Console.Write($"{item} ");

            //Console.WriteLine("\nintersectResult");
            //foreach (var item in intersectResult)
            //    Console.Write($"{item} ");

            //Console.WriteLine("\nexceptResult");
            //foreach (var item in exceptResult)
            //    Console.Write($"{item} ");

            //Console.WriteLine("\nconcatResult");
            //foreach (var item in concatResult)
            //    Console.Write($"{item} ");
            ////union gets all the elements in the two sequence without repeating any 
            ////concat do the same thing but if an element exists in the two sequece it will keep both which means it will be repeated

            #endregion

            #region 18. Create two book lists that contain books identical in every property. Try a plain Intersect, explain why the result is empty, then fix it with a custom IEqualityComparer<Book>.
            List<Book> BookList1 = [new Book { BookId = 1,  Title = "Dune", Genre = "Sci-Fi", Price = 14.99m, CopiesInStock = 12 },
             new Book { BookId = 2,  Title = "Neuromancer", Genre = "Sci-Fi", Price = 11.50m, CopiesInStock = 0 },
             new Book { BookId = 3,  Title = "Foundation", Genre = "Sci-Fi", Price = 13.25m, CopiesInStock = 7 },
             ];
            List<Book> BookList2 = [new Book { BookId = 1,  Title = "Dune", Genre = "Sci-Fi", Price = 14.99m, CopiesInStock = 12 },
             new Book { BookId = 2,  Title = "Neuromancer", Genre = "Sci-Fi", Price = 11.50m, CopiesInStock = 0 },
             new Book { BookId = 3,  Title = "Foundation", Genre = "Sci-Fi", Price = 13.25m, CopiesInStock = 7 },
            ];

            //var booksIntersect = BookList1.Intersect(BookList2);

            //foreach (var item in booksIntersect)
            //    Console.Write($"{item} ");
            //the result is empty because it is a list of objects and that means it deals with its address in memory , not with its direct value
            //not solved yet
            #endregion
            #region 19. Solve the same problem using IntersectBy on BookId.
            //not solved yet

            #endregion

            #endregion

            #region Part 7: Quantifiers & Zip

            #region 20. Is there any book with price 0? Are all books priced above 0?

            //var priceZero = BookList.Where(b => b.Price == 0m).Count()==0? "No,there is no book with price 0" : "yes there are books with price 0";
            //Console.WriteLine(priceZero);

            #endregion


            #endregion
        }
    }
}
