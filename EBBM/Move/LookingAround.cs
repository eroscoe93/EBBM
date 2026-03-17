using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EBBM.Move
{
    public static class LookingAround
    {

        [DllImport("user32.dll")]
        static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int x, int y);

        struct POINT
        {
            public int X;
            public int Y;
        }

        public static async Task LookAbount(CancellationToken token)
        {
            var rnd = new Random();
            while (!token.IsCancellationRequested)
            {
                var x = ((rnd.Next(0, 3) - 1));
                var y = ((rnd.Next(0, 3) - 1));

                for (int i = 0; i < 30; i++)
                {
                    if (GetCursorPos(out POINT p))
                    {
                        // Move mouse slightly
                        SetCursorPos(p.X + (x * rnd.Next(2, 5)) + (rnd.Next(0, 3) - 1), p.Y + (y * rnd.Next(2, 5)) + (rnd.Next(0, 3) - 1));
                        await Task.Delay(rnd.Next(0, 10));
                    }
                }


                await Task.Delay(rnd.Next(0, 600));
            }
        }
    }
}
