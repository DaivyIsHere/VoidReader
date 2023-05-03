using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Runtime.InteropServices;
using System.Drawing;

public class TaskBarCollider : MonoBehaviour
{
    
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
    
    [DllImport("user32")]
    private static extern bool GetWindowRect(IntPtr hWnd, ref LPRECT rect);
    
    [StructLayout(LayoutKind.Sequential)]
    private readonly struct LPRECT
    {
        public readonly int Left;
        public readonly int Top;
        public readonly int Right;
        public readonly int Bottom;
    }

    void Start()
    {
        Bounds result = new Bounds();

        IntPtr TaskBarHandle;
        TaskBarHandle = FindWindow("Shell_traywnd", null);
        if (TaskBarHandle == IntPtr.Zero)
            return;

        LPRECT taskBarLPRect = new LPRECT();
        GetWindowRect(TaskBarHandle, ref taskBarLPRect);
        //Top is topleftPoint.Y, Left is topleftPoint.x.
        //TopRight is 0,0. In unity screen ButtomLeft is 0,0
        Rectangle taskBarRect = new Rectangle(taskBarLPRect.Left, taskBarLPRect.Top, taskBarLPRect.Right - taskBarLPRect.Left, taskBarLPRect.Bottom - taskBarLPRect.Top);
        result.center = new Vector2(taskBarRect.Location.X, taskBarRect.Location.Y);
        result.size = new Vector2(taskBarRect.Width, taskBarRect.Height);
        
        Camera cam = Camera.main;
        
        Bounds bounds = result;
        BoxCollider2D taskBarCollider = this.gameObject.AddComponent<BoxCollider2D>();
        Vector2 centor = cam.ScreenToWorldPoint(bounds.extents);
        Vector2 size = cam.ScreenToWorldPoint(bounds.max) - cam.ScreenToWorldPoint(bounds.min);;
        taskBarCollider.offset = centor;
        taskBarCollider.size = size;
    }

    void Update() 
    {

    }

    public float GetTaskBarHeight()
    {
        IntPtr TaskBarHandle;
        TaskBarHandle = FindWindow("Shell_traywnd", null);
        if (TaskBarHandle == IntPtr.Zero)
            return 0;

        LPRECT taskBarLPRect = new LPRECT();
        GetWindowRect(TaskBarHandle, ref taskBarLPRect);
        float screenHeight = taskBarLPRect.Bottom - taskBarLPRect.Top;

        Camera cam = Camera.main;
        Vector2 size = cam.ScreenToWorldPoint(new Vector2(0,screenHeight)) - cam.ScreenToWorldPoint(Vector2.zero);
        return size.y;
    }
}
