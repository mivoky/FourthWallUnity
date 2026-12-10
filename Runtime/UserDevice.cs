using System;
using UnityEngine;

namespace FourthWallUnity
{
    public static class UserDevice
    {
        public static void Shutdown()
        {
#if UNITY_EDITOR
            Debug.Log("[FourthWall-Unity] UserDevice: Shutdown()");
#elif UNITY_STANDALONE_WIN
            var psi = new ProcessStartInfo("shutdown","/s /t 0");
            psi.CreateNoWindow = true;
            psi.UseShellExecute = false;
            Process.Start(psi);
#endif //UNITY_EDITOR
        }

        public static void Test()
        {
            #if UNITY_EDITOR
            Debug.Log("[FourthWall-Unity] UserDevice: Test()");
            new InfoWindow("InfoWindow", "InfoWindowWork").Show();
            new DialogueWindow("DialogueWindow", "DialogueWindowWork").Show();
            UserDevice.Shutdown();
            #endif
        }
    }
}