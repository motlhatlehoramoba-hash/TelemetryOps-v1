/* Display Console output
Console.WriteLine("Hello, World!");
Console.WriteLine("Hello" + " " + "World!");
Console.Write("Hello");
Console.Write(" ");
Console.Write("world!");

// Accept user input
Console.Write("What is your favorite color? ");
string favoriteColor = Console.ReadLine();
Console.WriteLine("Oh, I love " + favoriteColor + " too!");

// Data types
string age = Console.ReadLine();
Console.WriteLine(age + 1);

// Manipulate strings
string first = "Hello";
string last = "world";
string message = first + ", " + last + "!";
Console.WriteLine(message);

string name = "Alex";
Console.WriteLine($"Hello, {name}!");

string name = Console.ReadLine();
Console.WriteLine($"Hello, {name}! Nice to meet you.");

string name = "Alex";
Console.WriteLine(name.Length);

Console.Write("What's your name? ");
string name = Console.ReadLine();
string greeting = $"Welcome, {name.ToUpper()}!";
Console.WriteLine(greeting);

// Create a personalised greeting
// Display a welcome message
Console.WriteLine("Welcome to the greeting program!");
// Ask for the user's name
Console.Write("What is your name? ");
string name = Console.ReadLine();
// Display a personalized greeting
Console.WriteLine($"Hello, {name}! It's great to meet you.");
*/
// Create a program with user interaction
// Ask for the user's name
Console.Write("What is your name? ");
string name = Console.ReadLine();
// Ask for the user's age
Console.Write("How old are you? ");
string age = Console.ReadLine();
// Display a personalized message that includes both pieces of information
Console.WriteLine($"Hello, {name}! You are {age} years old.");