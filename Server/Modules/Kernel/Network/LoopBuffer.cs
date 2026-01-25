using System;

namespace Xuan.Server.Network
{
    public class LoopBuffer
    {
        private byte[] buffer;
        private int head;
        private int tail;
        private int cap = 8 * 1024;
        private bool toReset;
        public LoopBuffer()
        {
            buffer = new byte[cap];
        }
        public Memory<byte> GetWriteMemory()
        {
            return buffer.AsMemory(new Range(tail, buffer.Length - 1));
        }
        public void MoveTail(int offset)
        {
            if (tail + offset >= buffer.Length - 200)
            {
                toReset = true;
            }
            tail += offset;
        }

        public ReadOnlySpan<byte> OfferBytes()
        {
            return new ReadOnlySpan<byte>(buffer, head, tail - head);
        }
        public void MoveHead(int offset)
        {
            if (toReset)
            {
                head = 0;
                tail = 0;
                toReset = false;
            }
            else
            {
                head += offset;
            }
        }
    }
}