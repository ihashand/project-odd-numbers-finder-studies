using System;

namespace Zad1
{
    public class OddNumber
    {
        static void Main(string[] args)
        {
        }

        public int FirstOddNumber(int minimum, int maximum)
        {
            if (minimum > maximum)
            {
                int tempNumber = minimum;
                minimum = maximum;
                maximum = tempNumber;
            }

            for (int i = minimum; i <= maximum; i++)
            {
                if (i % 2 != 0)
                {
                    return i;
                }
                else
                {
                    continue;
                }
            }

            return -1;
        }
    }
}
