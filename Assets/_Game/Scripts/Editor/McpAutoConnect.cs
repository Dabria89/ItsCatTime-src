#if UNITY_EDITOR
using System.Threading.Tasks;
using MCPForUnity.Editor.Services;
using MCPForUnity.Editor.Services.Transport;
using UnityEditor;
using UnityEngine;

namespace ItsCatTime.EditorTools
{
    [InitializeOnLoad]
    static class McpAutoConnect
    {
        const string AutoStartKey = "MCPForUnity.AutoStartOnLoad";
        const string LaunchConfirmedKey = "MCPForUnity.HttpServerLaunchConfirmed";
        const string SessionKey = "ItsCatTime.McpAutoConnectAttempted";

        static McpAutoConnect()
        {
            if (Application.isBatchMode) return;
            EditorPrefs.SetBool(AutoStartKey, true);
            EditorPrefs.SetBool(LaunchConfirmedKey, true);
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += () => _ = ConnectAsync();
        }

        static async Task ConnectAsync()
        {
            try
            {
                var server = MCPServiceLocator.Server;
                if (!server.IsLocalHttpServerReachable() && !server.StartLocalHttpServer(quiet: true)) return;
                for (int i = 0; i < 60 && !server.IsLocalHttpServerReachable(); i++) await Task.Delay(500);
                if (!MCPServiceLocator.TransportManager.IsRunning(TransportMode.Http))
                    await MCPServiceLocator.TransportManager.StartAsync(TransportMode.Http);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[It's CAT Time] MCP auto-connect failed: {ex.Message}");
            }
        }
    }
}
#endif