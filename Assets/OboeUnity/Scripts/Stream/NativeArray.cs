using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{
    public struct NativeArray<T> where T : struct
    {
        private readonly IntPtr arrayPtr;
        private readonly int sizeofT;

        public NativeArray(IntPtr ptr, int length)
        {
            arrayPtr = ptr;
            sizeofT = Marshal.SizeOf<T>();
            Length = length;
        }

        public int Length { get; }

        public T this[int index]
        {
            get
            { 
                return Marshal.PtrToStructure<T>(arrayPtr + index * sizeofT);
            }
            set
            {
                Marshal.StructureToPtr(value, arrayPtr + index * sizeofT, false);
            }
        }
    }
}
