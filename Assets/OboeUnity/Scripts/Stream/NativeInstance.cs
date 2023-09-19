using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oboe.Stream
{ 
    public abstract class NativeInstance : IDisposable
    {
        public IntPtr NativePointer { get; private set; } = IntPtr.Zero;
        private Action<IntPtr> nativeDelete = null;
        protected bool disposed = false;

        //Initialize with native ctor/dtor function
        protected NativeInstance(Func<IntPtr> nativeNew, Action<IntPtr> nativeDelete)
        {
            NativePointer = nativeNew();
            this.nativeDelete = nativeDelete;
        }

        //Initialize with initialized native instance
        protected NativeInstance(IntPtr instance, Action<IntPtr> nativeDelete)
        {
            NativePointer = instance;
            this.nativeDelete = nativeDelete;
        }

        //Free native side
        public virtual void Dispose()
        {
            if (disposed)
                return;
            nativeDelete?.Invoke(NativePointer);
            disposed = true;
        }
    } 
}
