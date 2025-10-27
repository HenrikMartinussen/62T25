using System;
using System.Collections.Generic;

namespace AnimalMatchingGame.Extensions;

public static class ListExtensions
{
    private static readonly Random random = new Random();

    /// <summary>
    /// Shuffles the elements of a list in place. 
    /// Uses the Fisher-Yates shuffle algorithm.
    /// </summary>
    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]); // tuple swap
        }
    }
}