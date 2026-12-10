using UnityEngine;

namespace FourthWallUnity
{
    public class InfoWindow
    {
        // Details DialoguePanel
        private string message;
        private string title;
    
        // Actions
        public InfoWindow()
        {
            Debug.LogWarning("Using standart constructor");
            this.title = "StandartTitle";
            this.message = "StandartMessage";
        }
    
        public InfoWindow(string title, string message)
        {
            this.title = title;
            this.message = message;
        }

        public InfoWindow(InfoWindow window)
        {
            this.title = window.title;
            this.message = window.message;
        }
    
        public DialogResult Show()
        {
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
            return WindowsAPI.MessageBox(
                WindowsAPI.GetActiveWindow(),
                message,
                title,
                WindowsAPI.MB_OK | WindowsAPI.MB_ICONQUESTION | WindowsAPI.MB_TOPMOST
            ); 
#else
        Debug.LogError("[FourthWall-Unity] InfoWindow: Platform not Supported!")
#endif
        }

        void SetTitle(string title)
        {
            this.title = title;
        }

        void SetMessage(string message)
        {
            this.message = message;
        }
    }
}
