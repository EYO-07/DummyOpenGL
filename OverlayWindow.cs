// OverlayWindow.cs 
namespace DummyOpenGL; 
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Runtime.InteropServices;
using System.ComponentModel;
using System.Text;
using System.Text.Json;
using Codex; 
using static Codex.Transmutation;

public class Form_DATA {
    public int Width { get; set; }
    public int Height { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public Form_DATA() {
        Width = 250;
        Height = 200;
        X = 50;
        Y = 50;
    }
}

public class OverlayWindow : GameWindow {
	public OverlayWindow(GameWindowSettings gws, NativeWindowSettings nws) : base(gws, nws) {
		this.data = new_object_from_json<Form_DATA>( join(get_exec_dir(), "DOT.sav") );
	}
	public OverlayWindow() : this (
		new GameWindowSettings() {
			UpdateFrequency = 30
		},
		new NativeWindowSettings() {
			Size = new Vector2i(250, 200),
			Title = "DOT"
		}
	) {}
    // -- attributes 
    private Form_DATA data; 
	// -- basic win32 hooks 
	[DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    [DllImport("user32.dll")]
    private static extern bool SetLayeredWindowAttributes(
        IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags
	);
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_LAYERED = 0x80000;
    private const int LWA_ALPHA = 0x2;
	// -- dragging 
	private bool _dragging;
	private Vector2i _dragOffset;
	// -- win32 context menu / not working
	// [DllImport("user32.dll")]
	// private static extern IntPtr CreatePopupMenu();
	// [DllImport("user32.dll", CharSet = CharSet.Unicode)]
	// private static extern bool AppendMenu(IntPtr hMenu, uint uFlags, UIntPtr uIDNewItem, string lpNewItem);
	// [DllImport("user32.dll")]
	// private static extern int TrackPopupMenuEx(
		// IntPtr hMenu,
		// uint uFlags,
		// int x,
		// int y,
		// IntPtr hWnd,
		// IntPtr lptpm
	// );
	// [DllImport("user32.dll")]
	// private static extern bool DestroyMenu(IntPtr hMenu);
	// private const uint MF_STRING = 0x00000000;
	// private const uint TPM_RETURNCMD = 0x0100;
	// private const uint TPM_RIGHTBUTTON = 0x0002;

    // -- methods || events override
	protected override void OnLoad() {
        base.OnLoad();
        var hwnd = (IntPtr) this.Context.WindowPtr;
        int style = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE, style | WS_EX_LAYERED);
        // Semi-transparent
        SetLayeredWindowAttributes(hwnd, 0, 180, LWA_ALPHA);
		this.Size = new Vector2i(this.data.Width, this.data.Height);
		this.Location = new Vector2i(this.data.X, this.data.Y);
    }
    protected override void OnFocusedChanged(FocusedChangedEventArgs e) {
        base.OnFocusedChanged(e);
        if (IsFocused) {
			this.UpdateFrequency = 30;
			WindowBorder = WindowBorder.Resizable;
        } else {
			this.UpdateFrequency = 1;
			WindowBorder = WindowBorder.Hidden;
		}
	}
    protected override void OnRenderFrame(FrameEventArgs args) {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);
        SwapBuffers();
    }
	protected override void OnClosing(CancelEventArgs args) {
		this.WindowBorder = WindowBorder.Resizable;
		this.data.Width = this.Size.X;
		this.data.Height = this.Size.Y;
		this.data.X = this.Location.X;
		this.data.Y = this.Location.Y;
		save(
			join(get_exec_dir(), "DOT.sav"), 
			JsonSerializer.Serialize(this.data)
		);
	}
	protected override void OnMouseDown(MouseButtonEventArgs e) {
		base.OnMouseDown(e);

		if (e.Button == OpenTK.Windowing.GraphicsLibraryFramework.MouseButton.Left)
		{
			_dragging = true;

			// Convert client mouse position to screen space
			var mouseScreen = new Vector2i(
				Location.X + (int)MousePosition.X,
				Location.Y + (int)MousePosition.Y
			);

			_dragOffset = mouseScreen - Location;
		}
	}
	protected override void OnMouseUp(MouseButtonEventArgs e) {
		base.OnMouseUp(e);
		_dragging = false;
	}
	protected override void OnUpdateFrame(FrameEventArgs args) {
		base.OnUpdateFrame(args);

		if (_dragging)
		{
			var mouseScreen = new Vector2i(
				Location.X + (int)MousePosition.X,
				Location.Y + (int)MousePosition.Y
			);

			Location = mouseScreen - _dragOffset;
		}
	}
}

// END 
