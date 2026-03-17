using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace EBBM.ClickClack
{
    public static class ClickClackListener
    {
        private static IntPtr hookId = IntPtr.Zero;
        private static LowLevelKeyboardProc proc = HookCallback;


        public static void Listen()
        {
            hookId = SetHook(proc);
            Console.WriteLine("Press ESC to stop...");
            List<Keys> downKeysList = new List<Keys>();
            // Keep the application running until the ESC key is pressed
            while (true)
            {

                foreach (Keys k in Enum.GetValues(typeof(Keys)))
                {
                    if ((GetAsyncKeyState((int)k) & 0x01) != 0)
                    {
                        Console.WriteLine(k);
                        if (!downKeysList.Contains(k))
                            downKeysList.Add(k);
                    }

                    if (downKeysList.Contains(k) && (GetAsyncKeyState((int)k) & 0x8000) == 0)
                    {
                        downKeysList.Remove(k);
                        Console.WriteLine($"{k} is up");
                    }
                }

                Thread.Sleep(100);
            }

            UnhookWindowsHookEx(hookId);
        }

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (var curProcess = Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                string key = ((Keys)vkCode).ToString();
                Console.WriteLine(key);
            }
            return CallNextHookEx(hookId, nCode, wParam, lParam);
        }

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private enum Keys
        {
            // Control keys (as VK codes)
            Back = 0x08,            // VK_BACK
            Tab = 0x09,             // VK_TAB
            Enter = 0x0D,           // VK_RETURN
            Shift = 0x10,           // VK_SHIFT
            Control = 0x11,         // VK_CONTROL
            Alt = 0x12,             // VK_MENU
            Pause = 0x13,           // VK_PAUSE
            CapsLock = 0x14,        // VK_CAPITAL
            Escape = 0x1B,          // VK_ESCAPE
            Space = 0x20,           // VK_SPACE
            PageUp = 0x21,          // VK_PRIOR
            PageDown = 0x22,        // VK_NEXT
            End = 0x23,             // VK_END
            Home = 0x24,            // VK_HOME
            Left = 0x25,            // VK_LEFT
            Up = 0x26,              // VK_UP
            Right = 0x27,           // VK_RIGHT
            Down = 0x28,            // VK_DOWN
            Select = 0x29,          // VK_SELECT
            Print = 0x2A,           // VK_PRINT
            Execute = 0x2B,         // VK_EXECUTE
            PrintScreen = 0x2C,     // VK_SNAPSHOT
            Insert = 0x2D,          // VK_INSERT
            Delete = 0x2E,          // VK_DELETE
            Help = 0x2F,            // VK_HELP

            // Number keys
            D0 = 0x30,
            D1 = 0x31,
            D2 = 0x32,
            D3 = 0x33,
            D4 = 0x34,
            D5 = 0x35,
            D6 = 0x36,
            D7 = 0x37,
            D8 = 0x38,
            D9 = 0x39,

            // A-Z
            A = 0x41,
            B = 0x42,
            C = 0x43,
            D = 0x44,
            E = 0x45,
            F = 0x46,
            G = 0x47,
            H = 0x48,
            I = 0x49,
            J = 0x4A,
            K = 0x4B,
            L = 0x4C,
            M = 0x4D,
            N = 0x4E,
            O = 0x4F,
            P = 0x50,
            Q = 0x51,
            R = 0x52,
            S = 0x53,
            T = 0x54,
            U = 0x55,
            V = 0x56,
            W = 0x57,
            X = 0x58,
            Y = 0x59,
            Z = 0x5A,

            // Numpad keys
            NumPad0 = 0x60,
            NumPad1 = 0x61,
            NumPad2 = 0x62,
            NumPad3 = 0x63,
            NumPad4 = 0x64,
            NumPad5 = 0x65,
            NumPad6 = 0x66,
            NumPad7 = 0x67,
            NumPad8 = 0x68,
            NumPad9 = 0x69,
            Multiply = 0x6A,
            Add = 0x6B,
            Separator = 0x6C,
            Subtract = 0x6D,
            Decimal = 0x6E,
            Divide = 0x6F,

            // Function keys
            F1 = 0x70,
            F2 = 0x71,
            F3 = 0x72,
            F4 = 0x73,
            F5 = 0x74,
            F6 = 0x75,
            F7 = 0x76,
            F8 = 0x77,
            F9 = 0x78,
            F10 = 0x79,
            F11 = 0x7A,
            F12 = 0x7B,
            F13 = 0x7C,
            F14 = 0x7D,
            F15 = 0x7E,
            F16 = 0x7F,
            F17 = 0x80,
            F18 = 0x81,
            F19 = 0x82,
            F20 = 0x83,
            F21 = 0x84,
            F22 = 0x85,
            F23 = 0x86,
            F24 = 0x87,

            // Lock keys
            NumLock = 0x90,
            ScrollLock = 0x91,

            // OEM and misc punctuation
            Semicolon = 0xBA,       // VK_OEM_1
            Plus = 0xBB,            // VK_OEM_PLUS
            Comma = 0xBC,           // VK_OEM_COMMA
            Minus = 0xBD,           // VK_OEM_MINUS
            Period = 0xBE,          // VK_OEM_PERIOD
            Slash = 0xBF,           // VK_OEM_2
            Tilde = 0xC0,           // VK_OEM_3
            OpenBracket = 0xDB,     // VK_OEM_4
            Backslash = 0xDC,       // VK_OEM_5
            CloseBracket = 0xDD,    // VK_OEM_6
            Quote = 0xDE,           // VK_OEM_7

            // Windows keys
            LeftWindows = 0x5B,
            RightWindows = 0x5C,
            Applications = 0x5D,
        }

    }

}
