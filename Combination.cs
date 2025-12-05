using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace crack_code
{
    public class Combination
    {
        private List<string> combination = new List<string>();
        private int? code = 0;
        private int dial = 50;
        private string filePath;
        public Combination(string filePath) 
        {
            this.filePath = filePath;
        }

        public void SetDial(int dialNumber)
        {
            this.dial = dialNumber;
        }

        public void ResetCode()
        {
            this.code = 0;
        }
        public void GetCombinationFile()
        {
            try
            {
                using (StreamReader reader = new StreamReader(filePath))
                {
                    string? combo;
                    while ((combo = reader.ReadLine()) != null)
                    {
                        combination.Add(combo);
                    }
                }
                Console.WriteLine("Combination successfully imported.");
            }
            catch (IOException ioEx)
            {
                Console.WriteLine($"An error occured while reading the file: {ioEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occured importing the combinations: {ex:Message}");
            }
        }

        public int? ExecuteCombinationLandOnZero()
        {
            if (combination == null) 
            {
                Console.WriteLine("No combinations provided");
                return null;
            }
            combination.ForEach(combo => 
            {
                try
                {
                    string direction = combo.Substring(0,1);
                    int clicks = int.Parse(combo.Substring(1));

                    switch (direction)
                    {
                        case "L":
                            dial -= clicks;
                            break;
                        case "R":
                            dial += clicks;
                            break;
                        default:
                            Console.WriteLine("Invalid direction in combination.");
                            break;
                    }

                    if (dial % 100 == 0)
                    {
                        if (code is null)
                        {
                            code = 0;
                        }

                        code++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not process combination on combo {combo}, {ex.Message}");
                }
            });

            return code;
        }

        public int? ExecuteCombinationPassZero()
        {
            if (combination == null) 
            {
                Console.WriteLine("No combinations provided");
                return null;
            }
            combination.ForEach(combo => 
            {
                try
                {
                    string direction = combo.Substring(0,1);
                    int clicks = int.Parse(combo.Substring(1));
                    int initialDial = dial;

                    switch (direction)
                    {
                        case "L":
                            dial -= clicks;
                            break;
                        case "R":
                            dial += clicks;
                            break;
                        default:
                            Console.WriteLine("Invalid direction in combination.");
                            break;
                    }

                    // Check to see if the dial flipped signs
                    if (initialDial >= 0 && dial < 0)
                    {
                        if (code is null)
                        {
                            code = 0;
                        }
                        code ++;

                        if(initialDial >= 0 && dial > -100 && dial < 0)
                        {
                            dial = 100 + dial;
                        }
                    }

                    // Check to see how many times 100 goes into dial  
                    if (dial >= 100)
                    {
                        double division = dial / 100;
                        code += (int)Math.Floor(division);

                        dial = dial % 100;
                    }

                    if (dial <= -100)
                    {
                        double division = dial / 100.0;
                        code += (int)Math.Ceiling(Math.Abs(division));

                        int clicksToSubtractFrom100 = dial % 100;
                        dial = 100 + clicksToSubtractFrom100;
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not process combination on combo {combo}, {ex.Message}");
                }
            });

            return code;
        }


        void SubtractClicks(int clicks)
        {
            int absClicks = Math.Abs(clicks);

            while (absClicks > 0)
            {
                dial--;
                absClicks--;
                if (dial == 0)
                {
                    code++;
                }
                if (dial < 0)
                {
                    dial = 99;
                }
            }
        }

        void AddClicks(int clicks)
        {
            int tempClicks = clicks;
            while (tempClicks > 0)
            {
                dial++;
                tempClicks--;
                if (dial == 100)
                {
                    code++;
                    dial = 0;
                }
            }
        }
        public int? ExecuteCombinationPassZeroV2()
        {
            if (combination == null) 
            {
                Console.WriteLine("No combinations provided");
                return null;
            }
            combination.ForEach(combo => 
            {
                try
                {
                    string direction = combo.Substring(0,1);
                    int clicks = int.Parse(combo.Substring(1));

                    switch (direction)
                    {
                        case "L":
                            SubtractClicks(clicks);
                            break;
                        case "R":
                            AddClicks(clicks);
                            break;
                        default:
                            Console.WriteLine("Invalid direction in combination.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not process combination on combo {combo}, {ex.Message}");
                }
            });

            return code;
        }
    }
}
