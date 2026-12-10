
using System;
using System.Runtime.InteropServices;

namespace FourthWallUnity
{
    
    public enum DialogResult
    {
        Ok = 1,
        Cancel = 2,
        Abort = 3,
        Retry = 4,
        Ignore = 5,
        Yes = 6,
        No = 7
    }
    
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    public static class WindowsAPI
    {
        // Flags from WindowsAPI 
        public const uint MB_OK = 0x00000000;                // Одна кнопка «ОК»
        public const uint MB_YESNO = 0x00000004;             // Две кнопки: «Да» и «Нет»
        public const uint MB_ICONINFORMATION = 0x00000040;          // Синяя иконка «i» (Информация)
        public const uint MB_ICONQUESTION = 0x00000020;             // Синяя иконка «?» (Вопрос)
        public const uint MB_TOPMOST = 0x00040000;                  // Флаг «Поверх всех окон»
        public const uint MB_ICONWARNING = 0x00000030;
    
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern DialogResult MessageBox(IntPtr hWnd, string text, string caption, uint type);
    
        [DllImport("user32.dll")]
        public static extern IntPtr GetActiveWindow();
    }
#endif
}

