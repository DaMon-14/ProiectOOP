using System.CodeDom;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BigNumberCalculator
{
    internal abstract class BigNumber<T> where T : BigNumber<T>, new()
    {
        protected List<int> digits;
        protected bool isNegative;

        public abstract bool parse(string number);
        public abstract string ToString();

        public static bool operator<(BigNumber<T> a, BigNumber<T> b)
        {
            return a.CompareTo((T)b) < 0;
        }
        public static bool operator >(BigNumber<T> a, BigNumber<T> b)
        {
            return a.CompareTo((T)b) >0 ;
        }
        protected abstract int CompareTo(T b);

        public static T operator+(BigNumber<T> a, BigNumber<T> b)
        {
            if(a.isNegative != b.isNegative)
            {
                return a.Subtract((T)b);
            }
            return a.Add((T)b);
        }
        protected abstract T Add(T b);

        public static T operator-(BigNumber<T> a, BigNumber<T> b)
        {
            if (a.isNegative != b.isNegative)
            {
                return a.Add((T)b);
            }
            return a.Subtract((T)b);
        }
        protected abstract T Subtract(T b);

    }
}
