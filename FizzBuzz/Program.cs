using System;

Console.Write("請輸入一個比90大的整數");
string input = Console.ReadLine();

//將輸入轉換為整數並檢查是否為數字
if (int.TryParse(input, out int max))
{
    //是否滿足大於90的條件
    if (max <= 90)
    {
        Console.WriteLine("輸入的數字必須大於90!!");
        return;
    }

    Console.WriteLine($"\n開始列印 1 到 {max} 的結果：\n-------------------");

    //執行迴圈
    for (int i = 1; i <= max; i++)
    {
        //被3、5整除
        if (i % 3 == 0 && i % 5 == 0)
        {
            Console.WriteLine("Dann");
        }
        //被3整除
        else if (i % 3 == 0)
        {
            Console.WriteLine("Build");
        }
        //被5整除
        else if (i % 5 == 0)
        {
            Console.WriteLine("School");
        }
        //都不符合
        else
        {
            Console.WriteLine(i);
        }
    }
}
else
{
    Console.WriteLine("錯誤：請輸入正確的整數數字！");
}