class Addition
{
    int a, b, c;
    void value()
    {
        try
        {
            Console.WriteLine("Enter the first value :-");
            a = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Enter the seconde value :-");
            b = Convert.ToInt32(Console.ReadLine());
        }
        catch (Exception e)
        {
            Console.WriteLine("Error :" + e);
        }


    }
    void add()
    {
        Console.WriteLine(c = a + b);
    }
    //public static void Main(string[] args)
    //{
    //    Addition addition = new Addition();
    //    addition.value();
    //    addition.add();
    //}
}