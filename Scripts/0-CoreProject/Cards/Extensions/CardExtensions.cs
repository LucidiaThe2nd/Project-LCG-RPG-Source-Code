using System.Collections.Generic;
using UnityEngine;

namespace LCGRPG
{
    public static class CardExtensions
    {
        public static void ShufflePile<T>(this List<T> values)
        {
            for (int i = 0; i < values.Count; i++)
            {
                T temp = values[i];
                int randomIndex = Random.Range(i, values.Count);
                values[i] = values[randomIndex];
                values[randomIndex] = temp;
            }
        }
    }
}