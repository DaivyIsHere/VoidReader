using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Runtime.InteropServices;
using UnityEngine.EventSystems;

public class WindowDisplay : MonoBehaviour
{
    public static WindowDisplay instance;

    void Awake()
    {
        if (!instance)
            instance = this;
    }

    private Camera mainCam;

    public bool forceFocus = false;

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewlong);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    static extern int SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cxTopHeight;
        public int cxBottomHeight;
    }

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    const int GWL_EXSTYLE = -20;
    const uint WS_EX_LAYERED = 0x00080000;
    const uint WS_EX_TRANSPARENT = 0x00000020;

    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

    const uint LWA_COLORKEY = 0x00000001;

    private IntPtr hWnd;

    void Start()
    {
        mainCam = Camera.main;
        Application.runInBackground = true;

#if !UNITY_EDITOR
        //Set the margin of the window to be extended
        hWnd = GetActiveWindow();
        MARGINS margins = new MARGINS{ cxLeftWidth = -1};
        DwmExtendFrameIntoClientArea(hWnd, ref margins);

        //Set the window to click through
        SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT);
        
        //SetLayeredWindowAttributes(hWnd, 0, 0, LWA_COLORKEY);

        //Set the window draw on top
        ///ENABLE THIS ON BUILD
        SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, 0);
        
#endif

    }

    void Update()
    {
        if(forceFocus)
            SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED);
        else
            SetClickThrough();
    }

    ///Need EventSystem in the scene
    private void SetClickThrough()
    {
        if (MouseOverUI() || MouseOverCollider())
            SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED);
        else
            SetWindowLong(hWnd, GWL_EXSTYLE, WS_EX_LAYERED | WS_EX_TRANSPARENT);
    }


    public bool MouseOverCollider()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = mainCam.nearClipPlane;
        Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(mousePos);

        Collider2D[] colliders = Physics2D.OverlapPointAll(mouseWorldPosition);
        foreach (var c in colliders)
        {
            if (c.tag != "IgnoreMouseClick")
                return true;
        }
        return false;
    }

    public bool MouseOverUI()
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;

        List<RaycastResult> raycastResultList = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResultList);

        bool result = false;
        for (int i = 0; i < raycastResultList.Count; i++)
        {
            RaycastResult curRaysastResult = raycastResultList[i];
            if (curRaysastResult.gameObject.layer == LayerMask.NameToLayer("UI"))
                result = true;
        }

        return result;
    }
}
