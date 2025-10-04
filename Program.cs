using System.Text;
using System.Threading.Channels;

namespace firstt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Write a program that
            //reads two numbers from the user and prints their sum, difference, product, and quotient (Arithmetic Operators).

            //int num1;
            //int num2;

            //Console.WriteLine("pls enter the first number: ");
            //num1 = int.Parse(Console.ReadLine());
            //Console.WriteLine("pls enter the second number: ");
            //num2 = int.Parse(Console.ReadLine());
            //int sum = num1 + num2;
            //Console.WriteLine($"the sum is:{sum}");
            //Console.WriteLine($"the multiply is:{num1*num2}");
            //Console.WriteLine($"the diff is : {num1-num2}");
            //Console.WriteLine($"the is {num1%num2}");

            //2. Create a program that compares two numbers
            //and prints whether they are equal or not (Relational Operators).
            //int num1=int.Parse(Console.ReadLine());
            //int num2=int.Parse(Console.ReadLine());
            //if (num1 == num2)
            //{
            //    Console.WriteLine("the twonumbers are equal");
            //}
            //else { Console.WriteLine("the two nums are not equal"); }

            //3. Write code using Logical Operators to
            //check if the user’s age is greater than 18 and salary is greater than 5000.
            //Console.WriteLine("pls enter your salary");
            //int salary=int.Parse(Console.ReadLine());
            //Console.WriteLine("pls enter your age");       
            //int age=int.Parse(Console.ReadLine());       
            //if (salary > 5000 && age > 18)       
            //{       
            //    Console.WriteLine("the condtion is true");
            //}
            //else { Console.WriteLine("the condation is false"); }
            //4. Demonstrate the difference between
            //`x = y;` and `x += y;` with examples (Assignment Operators).

            //int x = 5;
            //int y = 7;
            //x = y;
            //Console.WriteLine(x);
            //x += y;
            //Console.WriteLine(x);

            //5. Write a program that demonstrates
            //the use of Unary Operators (++ and --) on a variable.

            //int x = 15;
            //x++;
            //Console.WriteLine(x);
            //++x;
            //Console.WriteLine(x);
            //--x;
            //Console.WriteLine(x);
            //x--;
            //Console.WriteLine(x);
            //6. Use the Ternary Operator to check if a number is even or odd.

            //int num1=int.Parse(Console.ReadLine());

            //string terult = (num1 % 2 == 0) ? "even" : "odd";
            //Console.WriteLine(terult);

            //Demonstrate the Null-Coalescing Operator
            //(`??` and `??=`) on a nullable string variable.

            //string name =null;
            //string nn = name ?? "wow";
            //Console.WriteLine(nn);
            //string wow=null;
            //wow ??= "wow wow";
            //Console.WriteLine(wow);

            //8. Write a program that shows the
            //difference between string concatenation using `+` and string interpolation.
            //  int num = 5;
            //Console.WriteLine("this is number"+num);
            //Console.WriteLine($"fuck this shit {num}");

            //9. Write a program that prints
            //the current date in the format `dd/MM/yyyy` using string formatting.
            //DateTime time = DateTime.Now;
            //Console.WriteLine($"today :{time:dd/MM/yyyy}");

            //10. Show an example proving that strings are immutable
            //(use `Replace` and check whether the reference changes or not).

            //string name = "abdo";
            //name.Replace("abdo", "omar");
            //Console.WriteLine(name);

            //11. Write code using StringBuilder
            //to add 3 different sentences and then remove one of them.

            //StringBuilder managa= new StringBuilder();
            //managa.Append("wow  ");
            //managa.Append("shit  ");
            //managa.Append("fuck");
            //Console.WriteLine(managa);
            //managa.Remove(0, 3);
            //Console.WriteLine(managa);

            //te a program that reads a
            //student’s grade and prints 'Pass' if >= 50, otherwise 'Fail'.
            //Console.WriteLine("pls enter your grade");
            //int grade =int.Parse(Console.ReadLine());
            //string result = (grade >=50) ? "pass" : "fail";
            //Console.WriteLine(result);

            //13. Create a switch statement
            //that checks a number from 1 to 3 and prints 'One', 'Two', or 'Three'.
            //Console.WriteLine("pls enter a number between 1 to 3");
            //int num = int.Parse(Console.ReadLine());
            //switch (num) {
            //    case 1:
            //        Console.WriteLine("one")
            //            ; break;
            //    case 2:
            //        Console.WriteLine("two")
            //            ; break;
            //    case 3:
            //        Console.WriteLine("three")
            //            ; break;
            //    default:
            //        Console.WriteLine(" pls enter a number between 1 to 3 !!!!!!!!")
            //            ; break;
            //}
            //Console.WriteLine("pls enter a number between 1 to 3");
            //int num = int.Parse(Console.ReadLine());
            //string result = num switch
            //{
            //    1 => "one",
            //    2 => "two",
            //    3 => "three",
            //    _ => "pls enter "

            //};
            //Console.WriteLine(result);
            //Write a for loop that prints numbers from 1 to 10.
            //for (int i = 0; i <=10; i++)
            //{
            //    Console.WriteLine(i);
            //}
            //Write a foreach loop that prints the names of 5 students stored in an array.
            //string[] student
            //    = { "ahmed", "abdo", "nnnn", "shahde", "hannen" };
            //foreach (var item in student)
            //{
            //    Console.WriteLine(item);
            //}
            //17. Write a while loop that keeps
            //asking the user to enter numbers and sums them until the user enters 0.
            //int total = 0;
            //int num;

            //Console.Write("Enter a number (0 to stop): ");
            //num = Convert.ToInt32(Console.ReadLine());

            //while (num != 0)
            //{
            //    total += num;
            //    Console.Write("Enter a number (0 to stop): ");
            //    num = Convert.ToInt32(Console.ReadLine());
            //}

            //Console.WriteLine("The sum is: " + total);

            //18. Write a do-while loop that asks
            //the user to enter a password and repeats until the user enters '1234'.
            //string num;
            //do
            //{
            //    Console.WriteLine("pls enter the password");
            //     num= Console.ReadLine();
            //}
            //while (num != "1234");

            //Create a 2D array (3x3), fill it with numbers 1–9, and print it.
            int[,] num = new int[3, 3] { {1,1,1 },{2,2,2 },{3,3,3 } };
            Console.WriteLine(num[0,2]);

            //Write a program that demonstrates the
            //difference between shallow copy and deep copy on an integer array.

        }
    }
}
