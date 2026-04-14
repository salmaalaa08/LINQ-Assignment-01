using static LINQ.DataSources.Source;
namespace LINQ
{
    class Program
    {
        static void Main()
        {
            #region Q1
            // var result = ProductList.Where(p => p.Category == "Seafood")
            //                         .Select(p => new{Name = p.ProductName, Price = p.UnitPrice});
            #endregion

            #region Q2
            // var result = ProductList.Select(p => p.ProductName);
            #endregion

            #region Q3
            // var result = ProductList.OrderBy(p => p.UnitPrice)
            //                         .Select(p => new{Name = p.ProductName, Price = p.UnitPrice});
            #endregion

            #region Q4
            // var result = ProductList.Where(p => p.UnitPrice > 10 && p.UnitPrice < 30);
            #endregion

            #region Q5
            // var result = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            #endregion

            #region Q6
            // var result = ProductList.Select(p => new{Name = p.ProductName, Price = p.UnitPrice, StockStatus = p.UnitsInStock > 0? "Available" : "Out of Stock"});
            #endregion

            #region Q7
            // var result = ProductList.Select((p, index) => new {Position = index + 1, Name = p.ProductName});
            // foreach (var item in result)
            //     Console.WriteLine($"{item.Position}. {item.Name}");
            #endregion

            #region Q8
            // var result = ProductList.OrderBy(p => p.Category)
            //                         .ThenByDescending(p => p.UnitPrice);
            #endregion

            #region Q9
            // var result = ProductList.Where(p => p.Category == "Beverages")
            //                         .OrderByDescending(p => p.UnitsInStock)
            //                         .Select(p => new{Name = p.ProductName, Stock = p.UnitsInStock});
            #endregion

            #region Q10
            // var result = from c in CustomerList
            //              from o in c.Orders
            //              where o.OrderDate.Year >= 1997
            //              select new {c.CustomerID, o.OrderDate};
            #endregion

            #region Q11
            // var result = ProductList.Select((p, index) => new {Position = index + 1, Name = p.ProductName});
            // foreach (var item in result)
            //     Console.WriteLine($"{item.Position}. {item.Name}");            
            #endregion

            #region Q12
            // String [] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
            // var result = Arr.OrderBy(a => a.Length)
            //                 .ThenBy(a => a, StringComparer.OrdinalIgnoreCase);
            #endregion

            #region Q13
            // string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            // var result = arr
            //     .Where(a => a[1] == 'i' && a.Length >= 2 )
            //     .Reverse();
            #endregion


            #region Result Print
            // foreach (var item in result)
            //     Console.WriteLine(item);
            #endregion
        }
    }
}