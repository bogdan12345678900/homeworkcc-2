//                                     1

// Console.WriteLine("It's easy to win forgiveness for being wrong;");
// Console.WriteLine("being right is what gets you into real trouble.");
// Console.WriteLine("Bjarne Stroustrup");
// Console.WriteLine();


//                                             2
// int[] numbers = new int[5];
// Console.WriteLine("Enter 5 numbers:");
//
// for (int i = 0; i < 5; i++)
//     numbers[i] = int.Parse(Console.ReadLine());
//
// int sum = 0;
// int product = 1;
// int min = numbers[0];
// int max = numbers[0];
//
// foreach (int num in numbers)
// {
//     sum += num;
//     product *= num;
//     if (num < min) min = num;
//     if (num > max) max = num;
// }
//
// Console.WriteLine($"Sum: {sum}");
// Console.WriteLine($"Product: {product}");
// Console.WriteLine($"Minimum: {min}");
// Console.WriteLine($"Maximum: {max}");
// Console.WriteLine();



//                                                    3
// Console.Write("Enter a 6-digit number: ");
// string number = Console.ReadLine();
//
// if (number.Length != 6)
// {
//     Console.WriteLine("Error: number must contain exactly 6 digits");
// }
// else
// {
//     char[] arr = number.ToCharArray();
//     Array.Reverse(arr);
//     Console.WriteLine("Reversed number: " + new string(arr));
// }
// Console.WriteLine();



//                                                   4
// Console.Write("Enter start of range: ");
// int start = int.Parse(Console.ReadLine());
// Console.Write("Enter end of range: ");
// int end = int.Parse(Console.ReadLine());
//
// int a = 0, b = 1;
// Console.WriteLine("Fibonacci numbers in range:");
// while (a <= end)
// {
//     if (a >= start)
//         Console.Write(a + " ");
//     int temp = a + b;
//     a = b;
//     b = temp;
// }
// Console.WriteLine();
// Console.WriteLine();


//                                                       5

// Console.WriteLine("Enter A (start number): ");
// int A = int.Parse(Console.ReadLine());
// Console.WriteLine("Enter B (end number, B > A): ");
// int B = int.Parse(Console.ReadLine());
//
// if (A >= B)
// {
//     Console.WriteLine("Error: A must be less than B");
// }
// else
// {
//     for (int i = A; i <= B; i++)
//     {
//         for (int j = 0; j < i; j++)
//             Console.WriteLine(i + " ");
//         Console.WriteLine();
//     }
// }
//
// Console.WriteLine();



//                                                      6

// Console.Write("Enter line length: ");
// int length = int.Parse(Console.ReadLine());
//
// Console.Write("Enter line character: ");
// char symbol = Console.ReadLine()[0];
//
// Console.Write("Enter direction (H for horizontal, V for vertical): ");
// string dir = Console.ReadLine().ToUpper();
//
// if (dir == "H")
// {
//     for (int i = 0; i < length; i++)
//         Console.Write(symbol);
//     Console.WriteLine();
// }
// else if (dir == "V")
// {
//     for (int i = 0; i < length; i++)
//         Console.WriteLine(symbol);
// }
// else
// {
//     Console.WriteLine("Error: invalid direction");
// }
//
// Console.WriteLine();