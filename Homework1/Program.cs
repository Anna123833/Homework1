// #1
//Console.WriteLine("Enter your name: ");
//string name = Console.ReadLine() ?? string.Empty;
//Console.WriteLine("Enter your Age: ");
//bool isParsed = int.TryParse(Console.ReadLine(), out int age);
//if (!isParsed)
//{
//    Console.WriteLine("Not in right format");
//}
//Console.WriteLine("Enter your favourite movie: ");
//string movie = Console.ReadLine() ?? string.Empty;
//Console.WriteLine("Enter your favourite show: ");
//string show = Console.ReadLine() ?? string.Empty;
//Console.WriteLine("Enter your dream job: ");
//string job = Console.ReadLine() ?? string.Empty;
//Console.WriteLine("----------------");
//Console.WriteLine(name);
//Console.WriteLine(age);
//Console.WriteLine(movie);
//Console.WriteLine(show);
//Console.WriteLine(job);


//#2
Console.WriteLine("Enter Starting amount: ");
bool isStarting = int.TryParse(Console.ReadLine(), out int starting);
if (!isStarting)
{
    Console.WriteLine("Not in the right format");
}

Console.WriteLine("Enter Depositing money: ");
bool isDepositing = int.TryParse(Console.ReadLine(), out int depositing);
if (!isDepositing)
{
    Console.WriteLine("Not in the right format");
}

Console.WriteLine("Enter Withdrawing money: ");
bool isWithdrawing = int.TryParse(Console.ReadLine(), out int withdrawing);
if (!isWithdrawing)
{
    Console.WriteLine("Not in the right format");
}
if (withdrawing > starting + depositing)
{
    Console.WriteLine("Not enough money in balance");
}

Console.WriteLine("Do you Want to see the balance?");
string balance = Console.ReadLine() ?? string.Empty;

Console.WriteLine("-------------------------");

Console.WriteLine(starting);
Console.Write("+");
Console.Write(depositing);
Console.WriteLine(" ");
Console.Write("-");
Console.WriteLine(withdrawing);

if (balance == "yes")
{
    if(withdrawing >= starting + depositing){
        Console.Write("Balance: ");
        Console.Write(starting + depositing);
    }
    if (withdrawing <= starting + depositing)
    {
        Console.Write("Balance: ");
        Console.Write(starting + depositing - withdrawing);
    }
}
else
{    
    Console.WriteLine("Not showing the balance");
}