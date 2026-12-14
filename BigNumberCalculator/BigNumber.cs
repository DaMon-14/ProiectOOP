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

        public static T operator*(BigNumber<T> a, BigNumber<T> b)
        {
            return a.Multiply((T)b);
        }
        public T Multiply(BigNumber<T> b)
        {
            T result = this.MultiplyOperation((T)b);
            result.isNegative = this.isNegative ^ b.isNegative;
            return result;
        }
        protected abstract T MultiplyOperation(T b);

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
            return a.Add(b);
        }
        public T Add(BigNumber<T> b)
        {
            if(this.isNegative && b.isNegative)
            {
                T res = this.AddOperation((T)b);
                res.isNegative = true;
                return res;
            }else if(!this.isNegative && b.isNegative)
            {
                return this.SubtractOperation((T)b);
            }else if(this.isNegative && !b.isNegative)
            {
                return b.SubtractOperation((T)this);
            }
            return this.AddOperation((T)b);
        }
        protected abstract T AddOperation(T b);

        public static T operator-(BigNumber<T> a, BigNumber<T> b)
        {
            return a.Subtract((T)b);
        }
        public T Subtract(T b)
        {
            if (b.isNegative)
            {
                return this.Add(b.abs());
            }
            else if (this.isNegative && !b.isNegative)
            {
                T res = this.AddOperation((T)b);
                res.isNegative = true;
                return res;
            }
            return this.SubtractOperation((T)b);
        }
        protected abstract T SubtractOperation(T b);

        protected T abs()
        {
            T res = new T();
            res.digits = new List<int>(this.digits);
            res.isNegative = false;
            return res;
        }
    }
}
