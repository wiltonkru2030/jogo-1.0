using System;
using PandinhaX.Core;
using UnityEngine;

namespace PandinhaX.Infrastructure
{
    // Adicionar uma única vez ao objeto persistente da futura cena de bootstrap.
    public sealed class UnitySaveController : MonoBehaviour
    {
        public static UnitySaveController Instance { get; private set; }
        [SerializeField, Min(5f)] private float autosaveSeconds = 30f;
        public GameSession Session { get; private set; }
        public string LastError { get; private set; }
        private float elapsed;
        private bool paused;

        private static long Now() { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // A tela de loading chama TryInitialize após a splash.
        }

        public bool TryInitialize()
        {
            if (Session != null) return true;
            try
            {
                Session = new GameSession(UnityGameSaveCodec.CreateStore(), Now());
                LastError = null;
                return true;
            }
            catch (Exception ex)
            {
                // A futura tela de loading deve exibir o erro, oferecer nova tentativa
                // e nunca iniciar um save vazio por cima do anterior.
                LastError = "Não foi possível carregar o progresso. Seus arquivos foram preservados quando possível.";
                Debug.LogException(ex);
                return false;
            }
        }

        private void Update()
        {
            if (Session == null || paused) return;
            Session.Tick(Now());
            elapsed += Time.unscaledDeltaTime;
            if (elapsed >= Mathf.Max(5f, autosaveSeconds))
            {
                elapsed = 0f;
                TrySave();
            }
        }

        // Chamar também após ações importantes: compra, uso de item e troca de roupa.
        public bool TrySave()
        {
            if (Session == null) return false;
            try
            {
                Session.SaveNow(Now());
                LastError = null;
                return true;
            }
            catch (Exception ex)
            {
                LastError = "Não foi possível salvar agora. Tente novamente.";
                Debug.LogException(ex);
                return false;
            }
        }

        private void OnApplicationPause(bool value)
        {
            paused = value;
            if (value) TrySave();
            else if (Session != null) { Session.Tick(Now()); TrySave(); }
        }

        private void OnApplicationQuit() { TrySave(); }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
