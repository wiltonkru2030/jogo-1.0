using System;
using PandinhaX.Core;
using UnityEngine;

namespace PandinhaX.Infrastructure
{
    // Adaptador de serialização: o núcleo não depende de UnityEngine.
    public sealed class UnityGameSaveCodec : IGameSaveCodec
    {
        public string Encode(GameSave save)
        {
            return JsonUtility.ToJson(save);
        }

        public GameSave Decode(string json)
        {
            try { return JsonUtility.FromJson<GameSave>(json); }
            catch (ArgumentException ex) { throw new SaveDataException("JSON de progresso inválido.", ex); }
        }

        public static LocalSaveStore CreateStore()
        {
            return new LocalSaveStore(Application.persistentDataPath, new UnityGameSaveCodec());
        }
    }
}
