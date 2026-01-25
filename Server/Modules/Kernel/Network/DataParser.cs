using System;
using System.Runtime.InteropServices;
using GameplayPb;
using Google.Protobuf;
using UnityEngine;
using Xuan.Server.Spec;
using Xuan.Spec;

namespace Xuan.Server.Network
{
    public class DataParser
    {
        public byte[] Encode(Packet packet)
        {
            byte[] bodyBytes = packet.body.ToByteArray();
            packet.head.bodyLen = bodyBytes.Length;
            byte[] packetBytes = new byte[Const.headLen + bodyBytes.Length];
            MemoryMarshal.Write(packetBytes.AsSpan(0, Const.headLen), ref packet.head);
            Array.Copy(bodyBytes, 0, packetBytes, Const.headLen, bodyBytes.Length);
            return packetBytes;
        }
        // public Memory<byte> Encode(Packet packet)
        // {
        //     byte[] bodyBytes = packet.body.ToByteArray();
        //     packet.head.bodyLen = bodyBytes.Length;
        //     byte[] packetBytes = new byte[Const.headLen + bodyBytes.Length];
        //     MemoryMarshal.Write(packetBytes.AsSpan(0, Const.headLen), ref packet.head);
        //     Array.Copy(bodyBytes, 0, packetBytes, Const.headLen, bodyBytes.Length);
        //     MemoryMarshal.Read(packet)
        //     return packetBytes;
        // }
        public int Decode(ReadOnlySpan<byte> data, out Packet packet)
        {
            if (data.Length < Const.headLen)
            {
                packet = null;
                return 0;
            }
            var head = MemoryMarshal.Read<PacketHead>(data.Slice(0, Const.headLen));
            var packetLen = Const.headLen + head.bodyLen;
            if (data.Length < packetLen)
            {
                packet = null;
                return 0;
            }
            packet = new()
            {
                head = head
            };
            if (head.type == 1)
            {
                packet.body = UpdateTransformReq.Parser.ParseFrom(data.Slice(Const.headLen, head.bodyLen));
            }
            Debug.Log($"server get data at tick {head.tick} {(packet.body as UpdateTransformReq).Transform.Pos.ToGameVector3()}");
            return Const.headLen + head.bodyLen;
        }

        public bool Decode(byte[] data, ref int tail, out Packet packet)
        {
            // Packet packet = new();
            if (tail < Const.headLen)
            {
                packet = null;
                return false;
            }
            var head = MemoryMarshal.Read<PacketHead>(data.AsSpan(0, Const.headLen));
            var packetLen = Const.headLen + head.bodyLen;
            if (tail < packetLen)
            {
                packet = null;
                return false;
            }
            packet = new()
            {
                head = head
            };
            if (head.type == 1)
            {
                packet.body = UpdateTransformReq.Parser.ParseFrom(data, Const.headLen, head.bodyLen);
            }
            data.AsSpan(packetLen).CopyTo(data);
            tail -= packetLen;

            Debug.Log($"server get data {head.tick} {(packet.body as UpdateTransformReq).Transform.Pos.ToGameVector3()}");
            return true;
        }
    }
}