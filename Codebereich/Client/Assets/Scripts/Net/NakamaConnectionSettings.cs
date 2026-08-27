using System;
using UnityEngine;

namespace GustavosGame.Client
{
    [CreateAssetMenu(menuName = "GustavosGame/Nakama connection")]
    public sealed class NakamaConnectionSettings : ScriptableObject
    {
        public string Scheme = "http";
        public string Host = "127.0.0.1";
        public int Port = 7350;
        [Tooltip("Nakama public client/server key, never an admin or console credential.")]
        public string ServerKey = "defaultkey";

        public Uri Endpoint()
        {
            if ((Scheme != "http" && Scheme != "https") || string.IsNullOrWhiteSpace(Host) || Port < 1 || Port > 65535)
                throw new InvalidOperationException("Nakama-Endpunkt prüfen (http/https, Host und Port).");
            if (!Application.isEditor && !Debug.isDebugBuild && Scheme != "https")
                throw new InvalidOperationException("Veröffentlichte Builds benötigen einen HTTPS-Endpunkt.");
            return new UriBuilder(Scheme, Host, Port).Uri;
        }
    }
}
