using StringAnalyzerApp;

var analyzer = new StringAnalyzer();

Console.Write("Enter a string: ");
string input = Console.ReadLine();

int result1 = analyzer.MaxUnequalConsecutiveChars(input);
Console.WriteLine($"Max number of unequal consecutive chars: {result1}");

int result2 = analyzer.MaxConsecutiveIdenticalLetters(input);
Console.WriteLine($"Max number of consecutive identical letters: {result2}");

int result3 = analyzer.MaxConsecutiveIdenticalDigits(input);
Console.WriteLine($"Max number of consecutive identical digits: {result3}");