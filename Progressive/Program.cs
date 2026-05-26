using System;

class Program
{
    static void Main()
    {
        Console.Write("請輸入年收入: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal income) && income >= 0)
        {
            // 使用 switch 表達式進行級距比對
            decimal tax = income switch
            {
                <= 540000m => income * 0.05m,
                <= 1210000m => income * 0.12m - 37800m,
                <= 2420000m => income * 0.20m - 134600m,
                <= 4530000m => income * 0.30m - 376600m,
                <= 10310000m => income * 0.40m - 829600m,
                _ => income * 0.50m - 1860600m // 超過 10,310,000
            };

            Console.WriteLine($"\n年收入: {income:N0} 元");
            Console.WriteLine($"應繳納稅額: {Math.Round(tax):N0} 元");
        }
        else
        {
            Console.WriteLine("請輸入正確的正整數金額。");
        }
    }
}