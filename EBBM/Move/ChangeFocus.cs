using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsInput;
using WindowsInput.Native;

namespace EBBM.Move
{
    internal static class ChangeFocus
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        private static extern bool ShowWindow(IntPtr hWnd, ShowWindowEnum flags);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int SetForegroundWindow(IntPtr hwnd);

        private enum ShowWindowEnum
        {
            Hide = 0,
            ShowNormal = 1, ShowMinimized = 2, ShowMaximized = 3,
            Maximize = 3, ShowNormalNoActivate = 4, Show = 5,
            Minimize = 6, ShowMinNoActivate = 7, ShowNoActivate = 8,
            Restore = 9, ShowDefault = 10, ForceMinimized = 11
        };

        public static void BringMainWindowToFront(string processName)
        {
            // get the process
            Process[] bProcesss = Process.GetProcessesByName(processName);

            foreach (var bProcess in bProcesss)
            {
                
                // check if the process is running
                if (bProcess != null)
                {
                    // check if the window is hidden / minimized
                    if (bProcess.MainWindowHandle == IntPtr.Zero)
                    {
                        // the window is hidden so try to restore it before setting focus.
                        ShowWindow(bProcess.MainWindowHandle, ShowWindowEnum.Restore);
                    }

                    ShowWindow(bProcess.MainWindowHandle, ShowWindowEnum.Restore);
                    // set user the focus to the window
                    SetForegroundWindow(bProcess.MainWindowHandle);

                }
                else
                {
                    // the process is not running, so start it
                    Process.Start(processName);
                }
            }

        }

        public static void ShuffleInternalTabs()
        {
            Random rnd = new Random();
            InputSimulator inputSimulator = new InputSimulator();
            List<VirtualKeyCode> virtualKeyCodes = new List<VirtualKeyCode>();
            for (int i = 0; i < rnd.Next(0, 100); i++)
            {
                virtualKeyCodes.Add(VirtualKeyCode.TAB);
            }
            inputSimulator.Keyboard.ModifiedKeyStroke(new[] { VirtualKeyCode.CONTROL }, virtualKeyCodes);
        }
    }
}
