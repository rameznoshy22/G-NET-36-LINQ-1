using L1.Helpers;

namespace L1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products =Source.ProductList;
            #region A1
            //var SeafoodProducts=products.Where(p=>p.Category == "Seafood")
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.UnitPrice
            //    });
            //    foreach (var product in SeafoodProducts)
            //    {
            //        Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            //    }
            #endregion
            #region A2
            //var productsNames = products.Select(p=>p.ProductName).ToList();
            //foreach (var name in productsNames)
            //{
            //    Console.WriteLine($"Product Name: {name}");
            //}
            #endregion
            #region A3
            //var SeafoodProducts = products
            //    .OrderBy(p => p.UnitPrice)
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.UnitPrice
            //    });
            //foreach (var product in SeafoodProducts)
            //{
            //    Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            //}
            #endregion
            #region A4
            //var rangeProducts=products
            //    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30)
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.UnitPrice
            //    });
            //foreach (var product in rangeProducts)
            //    {
            //    Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            //    }
            #endregion
            #region A5
            //var stockAndCategoryProducts=products
            //    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments")
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.Category,
            //        p.UnitsInStock
            //    });
            //foreach (var product in stockAndCategoryProducts)
            //    {
            //    Console.WriteLine($"Product Name: {product.ProductName}, Category: {product.Category}, Units In Stock: {product.UnitsInStock}");
            //}
            #endregion
            #region A6
            //var result = products
            //.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Name: {item.Name}, Price: {item.Price}, Status: {item.StockStatus}");
            //}
            #endregion
            #region A7
            //var result = products
            //.Select((p, index) => new
            //{
            //    Position = index + 1,
            //    Name = p.ProductName
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position}. {item.Name}");
            //}
            #endregion
            #region A8
            //var muliSortedProducts = products
            //    .OrderBy(p => p.ProductName, new StringCaseInsensitiveComparer())
            //    .ThenBy(p => p.UnitPrice)
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.UnitPrice
            //    });
            //foreach (var product in muliSortedProducts)
            //    {
            //    Console.WriteLine($"Product Name: {product.ProductName}, Unit Price: {product.UnitPrice}");
            //}
            #endregion
            #region A9
            //var muliSortedProducts = products
            //    .Where(p => p.Category == "Beverages")
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.Category,
            //        p.UnitsInStock
            //    });
            //foreach (var product in muliSortedProducts)
            //{
            //    Console.WriteLine($"Product Name: {product.ProductName}, Product Category: {product.Category}, Units In Stock: {product.UnitsInStock}");
            //}
            #endregion
            #region A10
            //var CustomerList = Source.CustomerList;
            //var result =
            //from c in CustomerList
            //from o in c.Orders
            //where o.OrderDate.Year >= 1997
            //select new
            //{
            //    c.CustomerID,
            //    o.OrderDate
            //};

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.CustomerID} - {item.OrderDate}");
            //}
            #endregion
            #region A11
            //var result = products
            //.Select((p, index) => new
            //{
            //    Position = index + 1,
            //    ProductName = p.ProductName
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position}. {item.ProductName}");
            //}
            #endregion
            #region ِA12
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr
            //.OrderBy(w => w.Length)
            //.ThenBy(w => w, new StringCaseInsensitiveComparer());

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            #endregion
            #region A13
            string[] digits =
                {
                    "zero", "one", "two", "three", "four",
                    "five", "six", "seven", "eight", "nine"
                };
            var result = digits
                .Where(d=> d[1] == 'i')
                .Reverse();

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
