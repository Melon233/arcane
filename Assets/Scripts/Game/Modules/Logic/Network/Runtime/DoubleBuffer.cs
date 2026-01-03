using System;
using Cysharp.Threading.Tasks;

namespace Xuan.Network
{
    public class DoubleBuffer
    {
        private byte[] buffer1;
        private byte[] buffer2;
        private byte[] curBuffer;
        private int head;
        private int tail;
        private bool toShift;
        private int cap = 8 * 1024;
        public DoubleBuffer()
        {
            buffer1 = new byte[cap];
            buffer2 = new byte[cap];
            curBuffer = buffer1;
        }
        public Memory<byte> GetWriteMemory()
        {
            //return curBuffer.AsMemory(head, tail-head);

            return curBuffer.AsMemory(new Range(tail, curBuffer.Length - 1));
        }
        public void MoveTail(int offset)
        {
            if (tail + offset >= curBuffer.Length - 200)
            {
                toShift = true;
            }
            tail += offset;
        }

        public ReadOnlySpan<byte> OfferBytes()
        {
            return new ReadOnlySpan<byte>(curBuffer, head, tail - head);
        }
        public void MoveHead(int offset)
        {
            if (toShift)
            {
                if (curBuffer == buffer1)
                {
                    curBuffer = buffer2;
                }
                else
                {
                    curBuffer = buffer1;
                }
                head = 0;
                tail = 0;
                toShift = false;
            }
            else
            {
                head += offset;
            }
        }
    }
}
// public void Write(byte[] bytes, int n)
// {
//     Array.Copy(bytes, 0, buffer, tail, n);
//     if ((tail += n) > cap)
//     {
//         tail &= cap;
//     }
// }
