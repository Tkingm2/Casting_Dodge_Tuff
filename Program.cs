namespace Casting_Dodge_Tuff
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine(" What is your Favorite Number");
            int favorite = Convert.ToInt32 (Console.ReadLine());
            Console.WriteLine($" Nice choice, {favorite} is a lovly choice, but i must ask is it your favorite number True or Flase ?");
            bool isTrue = Convert. ToBoolean (Console.ReadLine());
            Console.WriteLine($"thank you for being honest");
        }
    }
}