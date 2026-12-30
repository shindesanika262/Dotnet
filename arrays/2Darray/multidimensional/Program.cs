using System;

class Program
{
    static void Main()
    {
        // 2D Array: 2 Rows and 3 Columns

        Product[,] products = new Product[2, 3]
        {
            {
                new Product(101, "Mouse", 500),
                new Product(102, "Keyboard", 800),
                new Product(103, "Monitor", 7000)
            },
            {
                new Product(104, "Laptop", 55000),
                new Product(105, "Pen Drive", 700),
                new Product(106, "Printer", 12000)
            }
        };

        // Display Products

        for (int i = 0; i < products.GetLength(0); i++)
        {
            for (int j = 0; j < products.GetLength(1); j++)
            {
                Console.WriteLine("Product ID: " + products[i, j].Id);
                Console.WriteLine("Product Name: " + products[i, j].Name);
                Console.WriteLine("Product Price: " + products[i, j].Price);

                Console.WriteLine("--------------------");
            }
        }
    }
}