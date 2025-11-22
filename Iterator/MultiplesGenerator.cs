using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    internal class MultiplesGenerator
    {
        public IEnumerable<int> GetMultiplesOf(int baseNum, int count)
        {
            for (int i = 1; i < count; i++)

                yield return baseNum * i;

        }

        public IEnumerable<int> GetMultiplesOfSkipFive(int baseNum, int count)
        {
            for (int i = 1; i < count; i++)
            {

                int value = baseNum * i;
                if (value % 5 == 0) continue;
                else yield return value;

            }

        }
    }
}
    



