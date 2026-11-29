using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitor
{
    public static class Sorter
    {
        /// <summary>
        /// Sorts the list using bubble sort with an IComparable
        /// </summary>
        public static void BubbleSort<T>(List<T> items) where T : IComparable<T>
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            int n = items.Count;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - 1 - i; j++) 
                {
                    if (items[j].CompareTo(items[j+1]) > 0)
                    {
                        T temp = items[j];
                        items[j] = items[j + 1];
                        items[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break;
                }
            }
        }
        /// <summary>
        /// Uses an insertion sort with the comparison that you pass in
        /// </summary>
        public static void InsertionSort<T>(List<T> items, Comparison<T> compare)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }
            if (compare == null)
            {
                throw new ArgumentNullException(nameof(compare));
            }

            for (int i = 1; i < items.Count; i++)
            {
                T current = items[i];
                int j = i - 1;

                while (j >= 0 && compare(items[j], current)> 0)
                {
                    items[j + 1] = items[j];
                    j--;
                }

                items[j + 1] = current;
            }
        }
    }
}
