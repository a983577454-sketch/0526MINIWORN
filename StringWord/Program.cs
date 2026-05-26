using System;
using System.Collections.Generic;

Console.WriteLine("請輸入一段英文敘述字串");
string input = Console.ReadLine();

string lowerInput = input.ToLower();

string[] words = lowerInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> wordCounts = new Dictionary<string, int>();

foreach (string word in words)
{
    string cleanWord = word.Trim(',', '.', '!', '?', ';', ':');

    if (string.IsNullOrEmpty(cleanWord)) continue;
    if (wordCounts.ContainsKey(cleanWord))
    {
        wordCounts[cleanWord]++;
    }
    else
    {
        wordCounts[cleanWord] = 1;
    }
}

Console.WriteLine("\n會得到以下結果：\n-------------------");

foreach (KeyValuePair<string, int> pair in wordCounts)
{
    Console.WriteLine($"· {pair.Key} : {pair.Value}");
}