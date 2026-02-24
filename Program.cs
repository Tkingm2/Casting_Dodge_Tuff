namespace Casting_Dodge_Tuff
{
    class Program
    {

        static void Main(string[] args)
        {
            Console.WriteLine(" What is your Favorite Number"); // asks the user what here Favorite Number is
            int favorite = Convert.ToInt32(Console.ReadLine());// the user reponses with there number
            Console.WriteLine($" Nice choice, {favorite} is a lovly choice, but i must ask is it your favorite number True or False ?"); // tells the there number is nice but then asks the user if it True or False 
            bool isTrue = Convert.ToBoolean(Console.ReadLine()); // the user reponses with True or False  
            Console.WriteLine($"{isTrue} thank you for being honest :) "); // Thanks the user for being honest 
        } 
    }
}