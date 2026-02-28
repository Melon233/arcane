using System.Collections.Generic;
using Xuan.Infra;
using Xuan.Input;

namespace XuanSync
{
    public interface ISyncModule
    {
        void CompareWorld(byte[] bytes, int tick);
    }

    public interface ISyncDataProvider
    {
        byte[] GetSyncData();
        void SetSyncData(byte[] bytes);
    }

    public struct World
    {
        public int tick;
        public byte[] worldBytes;
        public int hash;
    }
    public class SyncModule : IModule, ISyncModule
    {
        public ISyncDataProvider playerModule;
        public ISyncDataProvider itemModule;
        public IInputModule inputModule;

        private int curTick;
        private List<World> worlds;

        public void CompareWorld(byte[] bytes, int tick)
        {
            if (worlds[tick].hash != bytes.GetHashCode() && curTick != tick)
            {
                playerModule.SetSyncData(worlds[tick].worldBytes);
                foreach (var action in inputModule.GetActions(tick))
                {
                    //TODO: apply action to player and item
                }
            }
        }

        public void ConstructWorld()
        {
            var playerBytes = playerModule.GetSyncData();
            var itemBytes = itemModule.GetSyncData();
            var world = new World()
            {
                tick = ++curTick,
                worldBytes = new byte[playerBytes.Length + itemBytes.Length],
                hash = this.GetHashCode(),
            };
            System.Buffer.BlockCopy(playerBytes, 0, world.worldBytes, 0, playerBytes.Length);
            System.Buffer.BlockCopy(itemBytes, 0, world.worldBytes, playerBytes.Length, itemBytes.Length);
            worlds.Add(world);
        }

        public void EnqueueWorld(World world)
        {
            throw new System.NotImplementedException();
        }

        public void OnCreate()
        {
            throw new System.NotImplementedException();
        }

        public void OnFixedUpdate()
        {
            throw new System.NotImplementedException();
        }

        public void OnDelete()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate(float dt)
        {

        }

        public void OnStart()
        {
            throw new System.NotImplementedException();
        }

        public void OnUpdate()
        {
            throw new System.NotImplementedException();
        }
    }
}