using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Xuan.Infra;

namespace Xuan
{
    public interface IAssetModule : IModule
    {
        object LoadAsset(string abName, string assetName, Type type = null);
        void LoadAssetAsync(string abName, string assetName, Action<object> callback);
    }
    public class Asset : IAssetModule
    {
        public string abUrl = Application.streamingAssetsPath;
        public string mainAbName = "IOS";
        public AssetBundle mainAb;
        public AssetBundleManifest manifest;
        private Dictionary<string, AssetBundle> abDic = new();

        public void LoadAb(string abName)
        {
            if (mainAb == null)
            {
                mainAb = AssetBundle.LoadFromFile(abUrl + "/" + mainAbName);
                manifest = mainAb.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            }

            var deps = manifest.GetAllDependencies(abName);
            foreach (var dep in deps)
            {
                if (abDic.ContainsKey(dep)) continue;
                var ab = AssetBundle.LoadFromFile(abUrl + "/" + dep);
                abDic.Add(dep, ab);
            }
            if (!abDic.ContainsKey(abName))
            {
                var ab = AssetBundle.LoadFromFile(abUrl + "/" + abName);
                abDic.Add(abName, ab);
            }
        }

        public object LoadAsset(string abName, string assetName, Type type)
        {
            LoadAb(abName);
            var obj = abDic[abName].LoadAsset(assetName, type);
            if (obj is GameObject)
                return (object)GameObject.Instantiate(abDic[abName].LoadAsset(assetName, type));
            else
                return obj;
        }

        public async void LoadAssetAsync(string abName, string assetName, Action<object> callback)
        {
            LoadAb(abName);
            AssetBundleRequest abr = abDic[abName].LoadAssetAsync(assetName);
            await abr;
            if (abr.asset is GameObject)
                callback((object)GameObject.Instantiate(abr.asset));
            else
                callback(abr.asset);
        }

        public void UnloadAB(string abName)
        {
            if (!abDic.ContainsKey(abName)) return;
            abDic[abName].Unload(false);
            abDic.Remove(abName);
        }

        public void ClearAB()
        {
            AssetBundle.UnloadAllAssetBundles(false);
            abDic.Clear();
            mainAb = null;
            manifest = null;
        }

        public void OnStart()
        {
            throw new NotImplementedException();
        }

        public void OnUpdate()
        {
            throw new NotImplementedException();
        }

        public void OnDelete()
        {
            throw new NotImplementedException();
        }
    }
}