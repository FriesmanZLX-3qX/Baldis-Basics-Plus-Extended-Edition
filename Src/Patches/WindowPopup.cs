using UnityEngine;
using System.Runtime.InteropServices;
using System;

namespace BaldisBasicsPlusExtendedEdition.Patches
{
    internal class WindowPopup : MonoBehaviour
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, BestFitMapping = true, EntryPoint = "none", ExactSpelling = true)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);
        private const uint MB_OK = 0x00000000;
        private const uint MB_YESNO = 0x00000004;
        private const uint MB_ICONWARNING = 0x00000030;
        private const uint MB_ICONERROR = 0x00000010;
        private const int IDYES = 6;
        private const int IDNO = 7;
        public static void Throw(string title, string message)
        {
            MessageBoxW(IntPtr.Zero, message, title, MB_OK | MB_ICONWARNING);
        }

        public bool ShowYesNo(string title, string message)
        {
        int result = MessageBoxW(IntPtr.Zero, message, title, MB_YESNO | MB_ICONERROR);
        return result == IDYES;
        }
    }
}
