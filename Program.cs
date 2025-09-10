using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LetterToNumberCLI
{
    class Program
    {
        private static readonly Dictionary<char, int> LetterToNumber = new Dictionary<char, int>
        {
            {'A', 0},
            {'B', 1}, {'C', 1}, {'D', 1},
            {'E', 2},
            {'F', 3}, {'G', 3}, {'H', 3},
            {'I', 4},
            {'J', 5}, {'K', 5}, {'L', 5}, {'M', 5}, {'N', 5},
            {'O', 6},
            {'P', 7}, {'Q', 7}, {'R', 7}, {'S', 7}, {'T', 7},
            {'U', 8},
            {'V', 9}, {'W', 9}, {'X', 9}, {'Y', 9}, {'Z', 9},
            
            {'a', 9},
            {'b', 8}, {'c', 8}, {'d', 8},
            {'e', 7},
            {'f', 6}, {'g', 6}, {'h', 6},
            {'i', 5},
            {'j', 4}, {'k', 4}, {'l', 4}, {'m', 4}, {'n', 4},
            {'o', 3},
            {'p', 2}, {'q', 2}, {'r', 2}, {'s', 2}, {'t', 2},
            {'u', 1},
            {'v', 0}, {'w', 0}, {'x', 0}, {'y', 0}, {'z', 0},
            
            {' ', 0}
        };

        private static readonly Dictionary<int, char> NumberToLetter = new Dictionary<int, char>
        {
            {0, 'A'}, {1, 'B'}, {2, 'E'}, {3, 'F'}, {4, 'I'},
            {5, 'J'}, {6, 'O'}, {7, 'P'}, {8, 'U'}, {9, 'V'}
        };

        static void Main(string[] args)
        {
            ShowWelcome();
            
            while (true)
            {
                ShowMainMenu();
                var choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        ProcessText();
                        break;
                    case "2":
                        ShowDictionaries();
                        break;
                    case "3":
                        ShowAbout();
                        break;
                    case "4":
                        Console.WriteLine("\nThank you for using Letter to Number CLI!");
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        break;
                }
                
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static void ShowWelcome()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================================================================");
            Console.WriteLine("                    LETTER TO NUMBER CLI                       ");
            Console.WriteLine("                     C# Enhanced Version                       ");
            Console.WriteLine("================================================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("MAIN MENU:");
            Console.ResetColor();
            Console.WriteLine("1. Process Text to Numbers");
            Console.WriteLine("2. View Dictionary Mapping");
            Console.WriteLine("3. About Program");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
            Console.Write("Choose option (1-4): ");
        }

        private static void ProcessText()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("PROCESS TEXT TO NUMBERS");
            Console.WriteLine("=======================");
            Console.ResetColor();
            Console.WriteLine();
            
            Console.Write("Enter sentence: ");
            string input = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty!");
                return;
            }
            
            Console.WriteLine($"\nInput: {input}");
            Console.WriteLine("\nProcess:");
            
            var numbers = TextToNumbers(input);
            Console.WriteLine($"Step 1: {string.Join(" ", numbers)}");
            
            var (expression, result) = AlternateSumWithSteps(numbers);
            Console.WriteLine($"Step 2: {expression} = {result}");
            
            var letters = NumberToLetters(result);
            Console.WriteLine($"Step 3: {string.Join(" ", letters)}");
            
            var refined = RefineSequence(letters);
            Console.WriteLine($"Step 4: {string.Join(" ", refined)}");
            
            var finalNumbers = LettersToFinalNumbers(refined);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Step 5: {finalNumbers}");
            Console.ResetColor();
        }

        private static void ShowDictionaries()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("DICTIONARY MAPPING");
            Console.WriteLine("==================");
            Console.ResetColor();
            Console.WriteLine();
            
            Console.WriteLine("1. Letter to Number Mapping");
            Console.WriteLine("2. Number to Letter Mapping");
            Console.WriteLine("3. Back to Main Menu");
            Console.WriteLine();
            Console.Write("Choose option (1-3): ");
            
            var choice = Console.ReadLine();
            Console.WriteLine();
            
            switch (choice)
            {
                case "1":
                    ShowLetterToNumberMapping();
                    break;
                case "2":
                    ShowNumberToLetterMapping();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }

        private static void ShowLetterToNumberMapping()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("LETTER TO NUMBER MAPPING:");
            Console.ResetColor();
            Console.WriteLine();
            
            Console.WriteLine("Uppercase Letters:");
            var upperCaseLetters = LetterToNumber.Where(kvp => char.IsUpper(kvp.Key) && kvp.Key != ' ')
                                                 .OrderBy(kvp => kvp.Key);
            
            foreach (var group in upperCaseLetters.GroupBy(kvp => kvp.Value))
            {
                var letters = string.Join(", ", group.Select(kvp => kvp.Key));
                Console.WriteLine($"  {letters} -> {group.Key}");
            }
            
            Console.WriteLine("\nLowercase Letters:");
            var lowerCaseLetters = LetterToNumber.Where(kvp => char.IsLower(kvp.Key))
                                                 .OrderBy(kvp => kvp.Key);
            
            foreach (var group in lowerCaseLetters.GroupBy(kvp => kvp.Value))
            {
                var letters = string.Join(", ", group.Select(kvp => kvp.Key));
                Console.WriteLine($"  {letters} -> {group.Key}");
            }
            
            Console.WriteLine("\nSpecial Characters:");
            Console.WriteLine("  [space] -> 0");
        }

        private static void ShowNumberToLetterMapping()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("NUMBER TO LETTER MAPPING:");
            Console.ResetColor();
            Console.WriteLine();
            
            foreach (var kvp in NumberToLetter.OrderBy(kvp => kvp.Key))
            {
                Console.WriteLine($"  {kvp.Key} -> {kvp.Value}");
            }
        }

        private static void ShowAbout()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("ABOUT PROGRAM");
            Console.WriteLine("=============");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("This program converts text to numbers through 5 steps:");
            Console.WriteLine("1. Convert letters to numbers using mapping");
            Console.WriteLine("2. Alternating addition and subtraction");
            Console.WriteLine("3. Convert result to letter sequence");
            Console.WriteLine("4. Refinement by replacing last 2 letters");
            Console.WriteLine("5. Final conversion with even+1 rule");
            Console.WriteLine();
            Console.WriteLine("Features:");
            Console.WriteLine("• Optimized algorithm for performance");
            Console.WriteLine("• Attractive CLI interface");
            Console.WriteLine("• Dictionary mapping viewer");
            Console.WriteLine("• Input validation and error handling");
        }
        
        private static List<int> TextToNumbers(string text)
        {
            return text.Select(ch => LetterToNumber.GetValueOrDefault(ch, 0)).ToList();
        }

        private static (string expression, int result) AlternateSumWithSteps(List<int> numbers)
        {
            if (numbers.Count == 0) return ("", 0);
            
            var expression = new StringBuilder(numbers[0].ToString());
            int result = numbers[0];
            
            for (int i = 1; i < numbers.Count; i++)
            {
                if (i % 2 == 1)
                {
                    expression.Append($" + {numbers[i]}");
                    result += numbers[i];
                }
                else
                {
                    expression.Append($" - {numbers[i]}");
                    result -= numbers[i];
                }
            }
            
            return (expression.ToString(), result);
        }

        private static List<int> BuildSequenceForSum(int target)
        {
            target = Math.Abs(target);
            if (target == 0) return new List<int> { 0 };
            
            var sequence = new List<int>();
            int sum = 0;
            int digit = 0;
            
            while (sum < target)
            {
                if (sum + digit <= target)
                {
                    sequence.Add(digit);
                    sum += digit;
                }
                digit = (digit + 1) % 10;
            }
            
            return sequence;
        }

        private static List<char> NumberToLetters(int number)
        {
            var sequenceNumbers = BuildSequenceForSum(number);
            return sequenceNumbers.Select(n => NumberToLetter[n]).ToList();
        }

        private static List<char> RefineSequence(List<char> sequenceLetters)
        {
            var numbers = sequenceLetters.Select(ch => LetterToNumber.GetValueOrDefault(ch, 0)).ToList();
            var (_, result) = AlternateSumWithSteps(numbers);
            var newSequence = NumberToLetters(result);
            
            var replacement = newSequence.Skip(1).Take(2).ToList();
            
            var refined = new List<char>(sequenceLetters);
            if (refined.Count >= 2)
            {
                refined.RemoveRange(refined.Count - 2, 2);
                refined.AddRange(replacement);
            }
            
            return refined;
        }

        private static string LettersToFinalNumbers(List<char> sequenceLetters)
        {
            return string.Join(" ", sequenceLetters.Select(ch =>
            {
                int n = LetterToNumber.GetValueOrDefault(ch, 0);
                return n % 2 == 0 ? n + 1 : n;
            }));
        }
    }
}
