Console.WriteLine("Please enter price");
double price = Convert.ToDouble(Console.ReadLine());
double FinalPrice = 0;
if (price >= 500)
{
    FinalPrice = price - (price * 0.2);
}
else if (price < 500 && price > 300)
{
    FinalPrice = price - (price * 0.1);
}
else
{
    FinalPrice = price;
}

Console.WriteLine($"Final price : {FinalPrice}");