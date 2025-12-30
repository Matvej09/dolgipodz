using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Geometry
{
	class Program
	{
		static void Main(string[] args)
		{
			Square square = new Square(5, Color.Red);

			square.Info();

			IntPtr hwnd = GetConsoleWindow();	
			Graphics graphics = Graphics.FromHwnd(hwnd);
			Rectangle window_rect = new Rectangle	
				(
				Console.WindowLeft, Console.WindowTop,
				Console.WindowWidth, Console.WindowHeight
				);
			PaintEventArgs e = new PaintEventArgs(graphics, window_rect);

			Pen pen = new Pen(Color.Red, 5);
			e.Graphics.DrawRectangle(pen, -100, -100, 5000, 5000);
		}
		[DllImport("kernel32.dll")]	
		public static extern IntPtr GetConsoleWindow();	
	}
}
