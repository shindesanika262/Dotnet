class Program
{
    static void Main()
    {
        // Jagged Array of Products

        Product[][] products = new Product[3][];

        // Row 0 - 2 Products
        products[0] = new Product[]
        {
            new Product(101, "Mouse", 500),
            new Product(102, "Keyboard", 800)
        };

        // Row 1 - 3 Products
        products[1] = new Product[]
        {
            new Product(103, "Monitor", 7000),
            new Product(104, "Laptop", 55000),
            new Product(105, "Pen Drive", 700)
        };

        // Row 2 - 1 Product
        products[2] = new Product[]
        {
            new Product(106, "Printer", 12000)
        };

        // Display Products
        for (int i = 0; i < products.Length; i++)
        {
            Console.WriteLine("Row: " + i);

            for (int j = 0; j < products[i].Length; j++)
            {
                Console.WriteLine("Product ID: " + products[i][j].Id);
                Console.WriteLine("Product Name: " + products[i][j].Name);
                Console.WriteLine("Product Price: " + products[i][j].Price);
                Console.WriteLine("--------------------");
            }
        }
    }
}