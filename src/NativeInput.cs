using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuickClick
{
    internal static class NativeInput
    {
        internal const int ToggleId = 0x3401;
        private const uint ModNoRepeat = 0x4000;
        private const uint VirtualKeyF6 = 0x75;

        [StructLayout(LayoutKind.Sequential)]
        private struct MouseInput
        {
            internal int X;
            internal int Y;
            internal uint MouseData;
            internal uint Flags;
            internal uint Time;
            internal UIntPtr ExtraInfo;
        }

        // MOUSEINPUT is the largest member of the native INPUT union on x86 and x64.
        [StructLayout(LayoutKind.Sequential)]
        private struct Input
        {
            internal uint Type;
            internal MouseInput Mouse;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ScreenPoint
        {
            internal int X;
            internal int Y;
        }

        private static readonly int InputSize = Marshal.SizeOf(typeof(Input));
        private static readonly Input[] LeftClick = MakePair(0x0002, 0x0004);
        private static readonly Input[] RightClick = MakePair(0x0008, 0x0010);
        private static readonly Input[] MiddleClick = MakePair(0x0020, 0x0040);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint count, [In] Input[] inputs, int size);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hwnd, int id);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out ScreenPoint point);

        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(ScreenPoint point);

        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr parent, IntPtr child);

        internal static bool RegisterToggle(IntPtr hwnd)
        {
            return RegisterHotKey(hwnd, ToggleId, ModNoRepeat, VirtualKeyF6);
        }

        internal static void UnregisterToggle(IntPtr hwnd)
        {
            UnregisterHotKey(hwnd, ToggleId);
        }

        internal static bool PointerOverWindow(IntPtr hwnd)
        {
            ScreenPoint point;
            if (!GetCursorPos(out point)) return true;
            IntPtr target = WindowFromPoint(point);
            return target == IntPtr.Zero || target == hwnd || IsChild(hwnd, target);
        }

        private static Input[] MakePair(uint down, uint up)
        {
            return new Input[]
            {
                new Input { Mouse = new MouseInput { Flags = down } },
                new Input { Mouse = new MouseInput { Flags = up } }
            };
        }

        internal static bool TryClick(MouseButtons button, out string error)
        {
            Input[] pair;
            switch (button)
            {
                case MouseButtons.Left: pair = LeftClick; break;
                case MouseButtons.Right: pair = RightClick; break;
                case MouseButtons.Middle: pair = MiddleClick; break;
                default:
                    error = "请选择左键、右键或中键。";
                    return false;
            }

            uint sent = SendInput(2, pair, InputSize);
            if (sent == 2)
            {
                error = null;
                return true;
            }

            if (sent == 1 && SendInput(1, new Input[] { pair[1] }, InputSize) == 0)
            {
                error = "鼠标按键未能释放，请手动按下并松开该键。";
                return false;
            }
            error = "点击已中断。请检查目标窗口是否可接收输入，以及两个程序的运行权限是否一致。";
            return false;
        }
    }
}
