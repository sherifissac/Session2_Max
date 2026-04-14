namespace Session2_Max
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter 1st number : ");
            double num1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Please Enter 2nd Number : ");
            double num2 = double.Parse(Console.ReadLine());

            if (num1 != num2)
            {
                if (num1 > num2)
                {
                    Console.WriteLine("Max is " + num1);
                }
                else
                {
                    Console.WriteLine("Max is " + num2);
                }
            }
            else
            {
                Console.WriteLine("Both Numbers are Equal");
            }
        }
    }
}
