Console.WriteLine("Please enter price");
double BillAmount = Convert.ToDouble(Console.ReadLine());
double FinalPrice = 0;
if(BillAmount <=0)
{
    Console.WriteLine("Invalid number");
}
else if (BillAmount >= 500)
{
    FinalPrice = BillAmount - (BillAmount * 0.2);
    Console.WriteLine($"Final price : {FinalPrice}");
}
else if (BillAmount < 500 && BillAmount > 300)
{
    FinalPrice = BillAmount - (BillAmount * 0.1);
    Console.WriteLine($"Final price : {FinalPrice}");
}
else
{
    FinalPrice = BillAmount;
    Console.WriteLine($"Final price : {FinalPrice}");
}

