//Week 6 Strings and Arrays:

Console.WriteLine("Enter your first name: ");
string userName = Console.ReadLine().Trim();

Console.WriteLine(userName.Length);
Console.WriteLine($"The first letter of your name is {userName[0]}");
Console.WriteLine($"The last letter of your name is {userName[userName.Length - 1]}");

int counter = 0;

for(int i = 0; i < userName.Length; i++)
{
    if(char.ToLower(userName[i]) == 'a')
    {
        counter++;
    }
}

Console.WriteLine($"Your name has {counter} a-letters.");

string updatedUsername = userName.Replace('a', '4').Replace('A', '4');
Console.WriteLine(updatedUsername);