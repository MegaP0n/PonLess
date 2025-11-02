using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

/*//var process = Process.GetCurrentProcess();

//Console.WriteLine($"{process.Id}");
//Console.WriteLine($"{process.ProcessName}");
//Console.WriteLine($"{process.StartTime}");
//Console.WriteLine($"{process.PagedMemorySize64}");

//foreach (var module in process.Modules)
//{
//    Console.WriteLine(module.ToString());

//}

//Console.ReadLine();

var notepadProcess = Process.Start("notepad.exe");

Console.WriteLine($"Id {notepadProcess.Id}");
Console.WriteLine($"Name {notepadProcess.ProcessName}");

Thread.Sleep(3000);

//notepadProcess.CloseMainWindow();
//notepadProcess.Close();
notepadProcess.Kill();

Console.ReadLine();*/



internal class Program
{

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    const uint WM_CLOSE = 0x0010;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern bool SetWindowText(IntPtr hWnd, string lpString);

    private static void Main(string[] args)
    {
        /*//Task1

        MessageBox(IntPtr.Zero, "Hello world!", "Hello!", 2);

        var notepadProcessId = FindWindow("notepad", null);
        Console.WriteLine(notepadProcessId);

        Console.ReadLine();
        SetWindowText(notepadProcessId, "Hello world!");*/

        /*//Task2

        int uc1 = 6;
        do
        {
            int res = 0;
            int right = 100;

            while (res < right)
            {
                int mid = (res + right) / 2;

                int uc = MessageBox(IntPtr.Zero, $"Ты загадал число больше {mid}?", "Answer", 4);

                if (uc == 6)
                {
                    res = mid + 1;
                }
                else
                {
                    right = mid;
                }
                Console.WriteLine($"{res}\t{right}");
            }
            MessageBox(IntPtr.Zero, $"Ты загадал число {res}!", "Answer", 0);
            uc1 = MessageBox(IntPtr.Zero, $"Хотите сыграть еще?", "Answer", 4);
        } while (uc1 == 6);*/

        //Task3

        var notepadProcess = Process.Start("notepad.exe");

        

        Thread.Sleep(3000);

        notepadProcess.CloseMainWindow();
        //notepadProcess.Close();
    }
}