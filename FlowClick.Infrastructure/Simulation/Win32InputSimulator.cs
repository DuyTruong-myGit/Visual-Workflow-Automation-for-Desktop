using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using FlowClick.Core.Interfaces;
using FlowClick.Infrastructure.Win32;
using static FlowClick.Infrastructure.Win32.NativeMethods;

namespace FlowClick.Infrastructure.Simulation
{
    public class Win32InputSimulator : IInputSimulator
    {
        public Task MoveMouseAsync(int x, int y)
        {
            SetCursorPos(x, y);
            return Task.CompletedTask;
        }

        public async Task ClickLeftAsync(int x, int y)
        {
            SetCursorPos(x, y);
            await Task.Delay(50); // Small delay for OS to process cursor move

            var inputs = new INPUT[2];

            inputs[0].type = INPUT_MOUSE;
            inputs[0].U.mi.dwFlags = MOUSEEVENTF_LEFTDOWN;

            inputs[1].type = INPUT_MOUSE;
            inputs[1].U.mi.dwFlags = MOUSEEVENTF_LEFTUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
        }

        public async Task DoubleClickLeftAsync(int x, int y)
        {
            await ClickLeftAsync(x, y);
            await Task.Delay(100);
            await ClickLeftAsync(x, y);
        }

        public async Task ClickRightAsync(int x, int y)
        {
            SetCursorPos(x, y);
            await Task.Delay(50);

            var inputs = new INPUT[2];

            inputs[0].type = INPUT_MOUSE;
            inputs[0].U.mi.dwFlags = MOUSEEVENTF_RIGHTDOWN;

            inputs[1].type = INPUT_MOUSE;
            inputs[1].U.mi.dwFlags = MOUSEEVENTF_RIGHTUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
        }

        public async Task SendKeyPressAsync(string keyCombination)
        {
            if (string.IsNullOrWhiteSpace(keyCombination)) return;

            string normalized = keyCombination.ToLowerInvariant().Trim();

            if (normalized == "ctrl+a")
            {
                await SendCtrlAndKeyAsync(0x41); // 'A'
            }
            else if (normalized == "ctrl+v")
            {
                await SendCtrlAndKeyAsync(0x56); // 'V'
            }
            else if (normalized == "enter")
            {
                await SendSingleKeyAsync(VK_RETURN);
            }
            else if (normalized == "tab")
            {
                await SendSingleKeyAsync(VK_TAB);
            }
            else if (normalized == "backspace")
            {
                await SendSingleKeyAsync(VK_BACK);
            }
            else
            {
                // Unrecognized keys, just skip for MVP
            }
        }

        private Task SendSingleKeyAsync(ushort vk)
        {
            var inputs = new INPUT[2];

            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = vk;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = vk;
            inputs[1].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
            return Task.CompletedTask;
        }

        private Task SendCtrlAndKeyAsync(ushort vk)
        {
            var inputs = new INPUT[4];

            // Ctrl down
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = VK_CONTROL;

            // Key down
            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = vk;

            // Key up
            inputs[2].type = INPUT_KEYBOARD;
            inputs[2].U.ki.wVk = vk;
            inputs[2].U.ki.dwFlags = KEYEVENTF_KEYUP;

            // Ctrl up
            inputs[3].type = INPUT_KEYBOARD;
            inputs[3].U.ki.wVk = VK_CONTROL;
            inputs[3].U.ki.dwFlags = KEYEVENTF_KEYUP;

            SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
            return Task.CompletedTask;
        }

        public Task SetClipboardTextAsync(string text)
        {
            return RunInStaThreadAsync(() =>
            {
                Clipboard.SetText(text);
            });
        }

        public Task<string> GetClipboardTextAsync()
        {
            return RunInStaThreadAsync(() =>
            {
                return Clipboard.GetText();
            });
        }

        private Task RunInStaThreadAsync(Action action)
        {
            var tcs = new TaskCompletionSource();
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                    tcs.SetResult();
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return tcs.Task;
        }

        private Task<T> RunInStaThreadAsync<T>(Func<T> func)
        {
            var tcs = new TaskCompletionSource<T>();
            var thread = new Thread(() =>
            {
                try
                {
                    var result = func();
                    tcs.SetResult(result);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return tcs.Task;
        }
    }
}
