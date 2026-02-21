// DummyOpenGL - Just to Display the Statistics Overlay of RivatunerStatisticsServer (guru3d.com) 

// -- 
namespace DummyOpenGL;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using System.Runtime.InteropServices;

// ENTRY POINT 
class Program {
    static void Main() {
        using var window = new OverlayWindow();
        window.Run();
    }
}

// END 