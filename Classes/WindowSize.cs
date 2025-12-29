using System;
using Avalonia.Controls;

namespace TodoList.Classes;

public class WindowSize
{
    public WindowPosition Calculate(Screens screens)
    {
        WindowPosition wp = new WindowPosition();
        
        var screen = screens.Primary;
        if (screen != null)
        {
            var taskbarSize = 40;
            wp.Height = screen.WorkingArea.Height - taskbarSize;
            var Width = wp.Height * (6.0 / 16.0);
            wp.Width = Convert.ToInt32(Width);

            var windowYoffset = screen.WorkingArea.Width - Width;
            wp.PosX = Convert.ToInt32(windowYoffset);
            wp.PosY = 0;
        }
        return wp;
    }
}
