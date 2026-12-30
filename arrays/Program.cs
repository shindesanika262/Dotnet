class Program
{
    static void Main()
    {
        // 1D Array of Products
        Product[] products = new Product[5]
        {
            new Product(101, "Mouse", 500),
            new Product(102, "Keyboard", 800),
            new Product(103, "Monitor", 7000),
            new Product(104, "Laptop", 55000),
            new Product(105, "Pen Drive", 700)
        };

        // Display Products
        for (int i = 0; i < products.Length; i++)
        {
            Console.WriteLine("Product ID: " + products[i].Id);
            Console.WriteLine("Product Name: " + products[i].Name);
            Console.WriteLine("Product Price: " + products[i].Price);
            Console.WriteLine("--------------------");
        }
    }
}
