using System.Reflection;

namespace crack_code
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Jingle Jangle Bitch! Can you crack the code?");

            string combinationFilePath = "live_combination.txt";
            // string combinationFilePath = "test_combination.txt";
            Combination combination = new Combination(combinationFilePath);
            combination.GetCombinationFile();
            int? code = combination.ExecuteCombinationLandOnZero();

            Console.WriteLine($"Times the dial landed on zero: {code}");

            // How many times dial passes 0  
            combination.ResetCode();
            combination.SetDial(50);
            int? passZeroCode = combination.ExecuteCombinationPassZero();
            Console.WriteLine($"Times the dial passed zero: {passZeroCode}");

                        // How many times dial passes 0  
            combination.ResetCode();
            combination.SetDial(50);
            int? passZeroCodeV2 = combination.ExecuteCombinationPassZeroV2();
            Console.WriteLine($"Times the dial passed zero: {passZeroCodeV2}");

        }
    }
}