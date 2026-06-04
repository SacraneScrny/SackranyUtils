using System.Collections.Generic;

using UnityEngine;

namespace Sackrany.Utils.SackranyUtils.Pool
{
    public class PoolManager : AManager<PoolManager>
    {
        private readonly Dictionary<uint, Pool> pools = new Dictionary<uint, Pool>();

        public static Pool GetOrCreatePool(GameObject go, uint hash)
        {
            if (Instance.pools.TryGetValue(hash, out var pool))
                return pool;
            var createdPool = new Pool();
            if (go == null) go = Instantiate(go);
            createdPool.Initialize(new PoolItem(go));
            Instance.pools.Add(hash, createdPool);
            return createdPool;
        }
    }
}