using System;
using System.IO;
using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using UnityEngine;

namespace AppGuard.Security {

    public class AppGuardSecureStream : Stream, IDisposable {

#if UNITY_ANDROID && !UNITY_EDITOR && APP_GUARD
        [DllImport("libcompatible.so")]
        public static extern int IiIiiIiIii(byte[] bytes, int in_bytes_size);
#endif

#if UNITY_IPHONE && !UNITY_EDITOR && APP_GUARD
        [DllImport("__Internal")]
        public static extern int IiIiiIiIii(byte[] bytes,int in_bytes_size);
#endif

        private byte[] _buffer;
        private bool _readable;
        private long _length;
        private long _position;
        private int _byte_array_position;
        
        public AppGuardSecureStream(Stream stream) {
            
            if ( !ReadBytesFromStream(stream) ) {
                throw new ArgumentNullException("argument is null");
            }

            _length = _buffer.Length;
            _position = 0;
            _byte_array_position = RestoreBytes(_buffer, _length, false);
        }

        public AppGuardSecureStream(byte[] buffer) {
            
            if (buffer == null) throw new ArgumentNullException("argument is null");
            
            _buffer = buffer;
            _length = _buffer.Length;
            _position = 0;
            _byte_array_position = RestoreBytes(buffer, _length, true);
        }

        public override bool CanRead {
            [Pure]
            get { return _readable; }
        }
        
        public override bool CanSeek {
            [Pure]
            get { return true; }
        }
        
        public override bool CanWrite {
            [Pure]
            get { return false; }
        }

        public override long Length {
            get { return _length; }
        }

        public override long Position {
            get { return _position; }
            set { throw new NotSupportedException("position settings is not supported"); }
        }

        public override long Seek(long offset, SeekOrigin origin) {
            if (!CanRead) 
                throw new NotSupportedException("seek is not available");

            switch(origin) {
                case SeekOrigin.Begin: {
                    if (offset < 0 || _length < offset) {
                        throw new IOException("offset is invalid");
                    }
                    _position = offset;
                    break;
                }
                case SeekOrigin.Current: {
                    if (_position + offset < 0 || _length < _position + offset) {
                        throw new IOException("offset is invalid");
                    }
                    _position += offset;
                    break;
                }
                case SeekOrigin.End: {
                    if (0 < offset || _length + offset < 0) {
                        throw new IOException("offset is invalid");
                    }
                    _length += offset;
                    break;
                }
            }
            return _position;
        }

        public override void SetLength(long value) {
            throw new NotSupportedException("length settings is not supported");
        }

        public override void Write(byte[] buffer, int offset, int count) {
            throw new NotSupportedException("write is not supported");           
        }

        public override int Read([In, Out] byte[] buffer, int offset, int count) {
            if (!CanRead) 
                throw new NotSupportedException("read is not available");
            if (offset < 0) 
                throw new ArgumentOutOfRangeException("offset out of range");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count out of range");
            if (buffer.Length < offset + count)
                throw new ArgumentException("arguments is invalid");

            long remains = _length - _position;
            if ((int)remains < count) count = (int)remains;

            if (count <= 0) return 0;

            Buffer.BlockCopy(_buffer, (int)_position, buffer, offset, count);
            _position += count;
            return count;
        }

        public override void Flush() {
            return;
        }

        protected override void Dispose(bool disposing) {
            _buffer = null;
            _length = 0;
            _position = 0;
            _byte_array_position = 0;
            _readable = false;
            base.Dispose(disposing);
        }

        private bool ReadBytesFromStream(Stream stream) {
            bool readable = false;

            if (stream == null) return readable;

            if (stream is MemoryStream) {
                _buffer = ((MemoryStream)stream).ToArray();
                readable = true;
            } else {
                if (stream.CanRead){
                    var bytes_read_size = 0;
                    int stream_length = (int)stream.Length;
                    _buffer = new byte[stream_length];
                    do {
                        bytes_read_size = stream.Read(_buffer, 0, stream_length);
                    } while (bytes_read_size > 0);
                    readable = true;
                } else {
                    throw new NotSupportedException("unable to read stream");
                }
            }

            return readable;
        }

        private int RestoreBytes(byte[] bytes, long length, bool alloc) {
            var result = -1;
            
            if (alloc) {
                _buffer = new byte[length];
                Buffer.BlockCopy(bytes, 0, _buffer, 0, (int)length);
            }
            
#if !UNITY_EDITOR && APP_GUARD
            result = IiIiiIiIii(_buffer, (int)length);
            if (result < 0) {
                _readable = false;
                throw new UnauthorizedAccessException("error occurred : " + result);
            }
#endif
            _readable = true;
            return result;
        }
    }
}