using System.Security.Cryptography.X509Certificates;

public class Program
{
	static void Main()
	{
		Console.WriteLine("Enter a number to count down from.");
		int number = int.Parse(Console.ReadLine());
		Console.WriteLine();
		Countdown(number);
		void Countdown(int number)
		{
			if (number == 0)
			{
				Console.WriteLine(number);
				Console.WriteLine("Blast Off!");
			}
			else
			{
				Console.WriteLine(number);
				Countdown(number - 1);
			}
		}
	}
}