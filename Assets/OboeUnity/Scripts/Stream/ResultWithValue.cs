using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{
    [StructLayout(LayoutKind.Sequential)]
    public struct ResultWithValue<T> where T : struct
    {
        public T Value { get; private set; }
        public Result Result { get; private set; }

        public ResultWithValue(Result error) : this(default, error)
        {

        }

        public ResultWithValue(T value) : this(value, Result.OK)
        {

        }

        public ResultWithValue(T value, Result result)
        {
            Value = value;
            Result = result;
        }

    }
}
