//Week 6 Arrays:

string[] fruitBasket = { "apples", "bananas", "oranges" };
Console.WriteLine($"There are {fruitBasket.Length} fruit in your basket.");

for (int i = 0; i < fruitBasket.Length; i++)
{
    Console.WriteLine(fruitBasket[i]);
}

fruitBasket[0] = "pineapple";
fruitBasket[1] = "peaches";

Console.WriteLine("New fruit-basket: ");

for (int i = 0; i < fruitBasket.Length; i++)
{
    Console.WriteLine(fruitBasket[i]);
}