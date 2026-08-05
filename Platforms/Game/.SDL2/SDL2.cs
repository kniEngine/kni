// MonoGame - Copyright (C) The MonoGame Team
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Microsoft.Xna.Platform.Utilities;

internal class Sdl
{
    private static Sdl _current;

    public IntPtr NativeLibrary { get; private set; }
    public Window WINDOW { get; private set; }
    public Display DISPLAY { get; private set; }
    public GL OpenGL { get; private set; }
    public Mouse MOUSE { get; private set; }
    public Keyboard KEYBOARD { get; private set; }
    public Joystick JOYSTICK { get; private set; }
    public GameController GAMECONTROLLER { get; private set; }
    public Haptic HAPTIC { get; private set; }
    public Touch TOUCH { get; private set; }

    public readonly Version version;
    private int _SDLInitThreadId = -1;

    public static Sdl Current
    {
        get
        {
            if (_current != null)
                return _current;

            if (_current == null)
                _current = new Sdl();

            return _current;
        }
    }

    public Sdl()
    {
        NativeLibrary = GetNativeLibrary();
        LoadEntryPoints(NativeLibrary);

        if (SDL_GetVersionNumber != null)
            version = UnpackVersion(SDL_GetVersionNumber());
        else
            version = new Version(3, 0, 0);

        WINDOW = new Window(this, NativeLibrary);
        DISPLAY = new Display(this, NativeLibrary);
        OpenGL = new GL(this, NativeLibrary);
        MOUSE = new Mouse(this, NativeLibrary);
        KEYBOARD = new Keyboard(this, NativeLibrary);
        JOYSTICK = new Joystick(this, NativeLibrary);
        GAMECONTROLLER = new GameController(this, NativeLibrary);
        HAPTIC = new Haptic(this, NativeLibrary);
        TOUCH = new Touch(this, NativeLibrary);
    }

    private IntPtr GetNativeLibrary()
    {
        if (CurrentPlatform.OS == OS.Windows)
            return FuncLoader.LoadLibraryExt("SDL3.dll");
        else if (CurrentPlatform.OS == OS.Linux)
            return FuncLoader.LoadLibraryExt("libSDL3.so.0");
        else if (CurrentPlatform.OS == OS.MacOSX)
            return FuncLoader.LoadLibraryExt("libSDL3.0.dylib");
        else
            return FuncLoader.LoadLibraryExt("sdl3");
    }

    private static Version UnpackVersion(int packedVersion)
    {
        byte major = (byte)((packedVersion >> 24) & 0xFF);
        byte minor = (byte)((packedVersion >> 16) & 0xFF);
        byte patch = (byte)((packedVersion >> 8) & 0xFF);
        return new Version(major, minor, patch);
    }


    [Flags]
    public enum InitFlags : int
    {
        Video          = 0x00000020,
        Joystick       = 0x00000200,
        Haptic         = 0x00001000,
        Gamepad        = 0x00002000,
        GameController = 0x00002000,
    }

    public enum EventType : uint
    {
        First = 0,

        Quit = 0x100,

        WindowEvent = 0x200,
        SysWM       = 0x201,

        KeyDown     = 0x300,
        KeyUp       = 0x301,
        TextEditing = 0x302,
        TextInput   = 0x303,

        MouseMotion     = 0x400,
        MouseButtonDown = 0x401,
        MouseButtonUp   = 0x402,
        MouseWheel      = 0x403,

        JoyAxisMotion = 0x600,
        JoyBallMotion = 0x601,
        JoyHatMotion  = 0x602,
        JoyButtonDown = 0x603,
        JoyButtonUp   = 0x604,
        JoyDeviceAdded   = 0x605,
        JoyDeviceRemoved = 0x606,

        ControllerAxisMotion = 0x650,
        ControllerButtonDown = 0x651,
        ControllerButtonUp   = 0x652,
        ControllerDeviceAdded    = 0x653,
        ControllerDeviceRemoved  = 0x654,
        ControllerDeviceRemapped = 0x655,

        FingerDown   = 0x700,
        FingerUp     = 0x701,
        FingerMotion = 0x702,

        DollarGesture = 0x800,
        DollarRecord  = 0x801,
        MultiGesture  = 0x802,

        ClipboardUpdate = 0x900,

        DropFile = 0x1000,
        DropText = 0x1001,
        DropBegin = 0x1002,
        DropComplete = 0x1003,

        AudioDeviceAdded   = 0x1100,
        AudioDeviceRemoved = 0x1101,

        RenderTargetsReset = 0x2000,
        RenderDeviceReset  = 0x2001,

        UserEvent = 0x8000,

        Last = 0xFFFF
    }

    public enum EventAction
    {
        AddEvent = 0x0,
        PeekEvent = 0x1,
        GetEvent = 0x2,
    }

    [StructLayout(LayoutKind.Explicit, Size = 56)]
    public struct Event
    {
        [FieldOffset(0)]
        public EventType Type;

        [FieldOffset(4)]
        public Window.Event Window;
        [FieldOffset(4)]
        public Keyboard.Event Key;
        [FieldOffset(4)]
        public Mouse.MotionEvent Motion;
        [FieldOffset(4)]
        public Keyboard.TextEditingEvent Edit;
        [FieldOffset(4)]
        public Keyboard.TextInputEvent Text;
        [FieldOffset(4)]
        public Mouse.WheelEvent Wheel;
        [FieldOffset(4)]
        public Touch.FingerEvent Finger;
        [FieldOffset(4)]
        public Joystick.DeviceEvent JoystickDevice;
        [FieldOffset(4)]
        public GameController.DeviceEvent ControllerDevice;
        [FieldOffset(4)]
        public Drop.Event Drop;
    }

    public struct Rectangle
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
    }

    public struct Version
    {
        public byte Major;
        public byte Minor;
        public byte Patch;

        public int PackedValue { get { return (Major << 16 | Minor << 8 | Patch); } }

        public Version(byte major, byte minor, byte patch) : this()
        {
            this.Major = major;
            this.Minor = minor;
            this.Patch = patch;
        }

        public static bool operator <(Version l, Version r)
        {
            return l.PackedValue < r.PackedValue;
        }

        public static bool operator >(Version l, Version r)
        {
            return l.PackedValue > r.PackedValue;
        }

        public static bool operator <=(Version l, Version r)
        {
            return l.PackedValue <= r.PackedValue;
        }

        public static bool operator >=(Version l, Version r)
        {
            return l.PackedValue >= r.PackedValue;
        }

        public override string ToString()
        {
            return String.Format("{0}.{1}.{2}",Major, Minor, Patch);
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_sdl_init(InitFlags flags);
    public d_sdl_init SDL_Init;

    public int SDLInitThreadId { get { return _SDLInitThreadId; } }
    public int GetManagedThreadId()
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_0
            return Environment.CurrentManagedThreadId;
#else
        return System.Threading.Thread.CurrentThread.ManagedThreadId;
#endif
    }

    public void Init(InitFlags flags)
    {
        int res = SDL_Init(flags);
        GetError(res);

        _SDLInitThreadId = this.GetManagedThreadId();
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_sdl_InitSubSystem(InitFlags flags);
    public d_sdl_InitSubSystem SDL_InitSubSystem;

    public void InitSubSystem(InitFlags flags)
    {
        int res = SDL_InitSubSystem(flags);
        GetError(res);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_QuitSubSystem(InitFlags flags);
    public d_sdl_QuitSubSystem QuitSubSystem;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_sdl_WasInit(InitFlags flags);
    public d_sdl_init WasInit;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_quit();
    public d_sdl_quit Quit;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_disablescreensaver();
    public d_sdl_disablescreensaver DisableScreenSaver;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_getversion(out Version version);
    public d_sdl_getversion GetVersion;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int d_sdl_getversionnumber();
    private d_sdl_getversionnumber SDL_GetVersionNumber;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_sdl_pollevent([Out] out Event _event);
    public d_sdl_pollevent PollEvent;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_pumpevents();
    public d_sdl_pumpevents PumpEvents;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr d_sdl_creatergbsurfacefrom(IntPtr pixels, int width, int height, int depth, int pitch, uint rMask, uint gMask, uint bMask, uint aMask);
    private d_sdl_creatergbsurfacefrom SDL_CreateRGBSurfaceFrom;

    public IntPtr CreateRGBSurfaceFrom(byte[] pixels, int width, int height, int depth, int pitch, uint rMask, uint gMask, uint bMask, uint aMask)
    {
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            return SDL_CreateRGBSurfaceFrom(handle.AddrOfPinnedObject(), width, height, depth, pitch, rMask, gMask, bMask, aMask);
        }
        finally
        {
            handle.Free();
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_freesurface(IntPtr surface);
    public d_sdl_freesurface FreeSurface;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr d_sdl_geterror();
    private d_sdl_geterror SDL_GetError;

    public string GetError()
    {
        return InteropHelpers.Utf8ToString(SDL_GetError());
    }

    public void GetError(int res)
    {
        if (res < 0)
            Debug.WriteLine(GetError());
    }

    public void GetError(IntPtr pointer)
    {
        if (pointer == IntPtr.Zero)
            Debug.WriteLine(GetError());
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_clearerror();
    public d_sdl_clearerror ClearError;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate IntPtr d_sdl_gethint(string name);
    public d_sdl_gethint SDL_GetHint;

    public string GetHint(string name)
    {
        return InteropHelpers.Utf8ToString(SDL_GetHint(name));
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr d_sdl_loadbmp_rw(IntPtr src, int freesrc);
    private d_sdl_loadbmp_rw SDL_LoadBMP_RW;

    public IntPtr LoadBMP_RW(IntPtr src, int freesrc)
    {
        IntPtr pointer = SDL_LoadBMP_RW(src, freesrc);
        GetError(pointer);
        return pointer;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate IntPtr d_sdl_rwfrommem(byte[] mem, int size);
    private d_sdl_rwfrommem SDL_RWFromMem;

    public IntPtr RwFromMem(byte[] mem, int size)
    {
        IntPtr pointer = SDL_RWFromMem(mem, size);
        GetError(pointer);
        return pointer;
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int d_sdl_sethint(string name, string value);
    public d_sdl_sethint SetHint;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void d_sdl_free(IntPtr ptr);
    public d_sdl_free SDL_Free;


    private void LoadEntryPoints(IntPtr library)
    {
        SDL_Init = FuncLoader.LoadFunctionOrNull<d_sdl_init>(library, "SDL_Init");
        SDL_InitSubSystem = FuncLoader.LoadFunctionOrNull<d_sdl_InitSubSystem>(library, "SDL_InitSubSystem");
        QuitSubSystem = FuncLoader.LoadFunctionOrNull<d_sdl_QuitSubSystem>(library, "SDL_QuitSubSystem");
        WasInit = FuncLoader.LoadFunctionOrNull<d_sdl_init>(library, "SDL_WasInit");
        Quit = FuncLoader.LoadFunctionOrNull<d_sdl_quit>(library, "SDL_Quit");
        DisableScreenSaver = FuncLoader.LoadFunctionOrNull<d_sdl_disablescreensaver>(library, "SDL_DisableScreenSaver");
        SDL_GetVersionNumber = FuncLoader.LoadFunctionOrNull<d_sdl_getversionnumber>(library, "SDL_GetVersion");
        PollEvent = FuncLoader.LoadFunctionOrNull<d_sdl_pollevent>(library, "SDL_PollEvent");
        PumpEvents = FuncLoader.LoadFunctionOrNull<d_sdl_pumpevents>(library, "SDL_PumpEvents");
        SDL_CreateRGBSurfaceFrom = FuncLoader.LoadFunctionOrNull<d_sdl_creatergbsurfacefrom>(library, "SDL_CreateRGBSurfaceFrom");
        FreeSurface = FuncLoader.LoadFunctionOrNull<d_sdl_freesurface>(library, "SDL_DestroySurface");
        SDL_GetError = FuncLoader.LoadFunctionOrNull<d_sdl_geterror>(library, "SDL_GetError");
        ClearError = FuncLoader.LoadFunctionOrNull<d_sdl_clearerror>(library, "SDL_ClearError");
        SDL_GetHint = FuncLoader.LoadFunctionOrNull<d_sdl_gethint>(library, "SDL_GetHint");
        SDL_LoadBMP_RW = FuncLoader.LoadFunctionOrNull<d_sdl_loadbmp_rw>(library, "SDL_LoadBMP_IO");
        SDL_RWFromMem = FuncLoader.LoadFunctionOrNull<d_sdl_rwfrommem>(library, "SDL_IOFromMem");
        SetHint = FuncLoader.LoadFunctionOrNull<d_sdl_sethint>(library, "SDL_SetHint");
        SDL_Free = FuncLoader.LoadFunctionOrNull<d_sdl_free>(library, "SDL_free");
    }


    public class Window
    {
        private Sdl _sdl;

        public const int PosUndefined = 0x1FFF0000;
        public const int PosCentered = 0x2FFF0000;

        public enum EventId : byte
        {
            None,
            Shown,
            Hidden,
            Exposed,
            Moved,
            Resized,
            SizeChanged,
            Minimized,
            Maximized,
            Restored,
            Enter,
            Leave,
            FocusGained,
            FocusLost,
            Close,
        }


        public Window(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        public enum State : int
        {
            Fullscreen      = 0x00000001,
            OpenGL          = 0x00000002,
            Shown           = 0x00000004,
            Hidden          = 0x00000008,
            Borderless      = 0x00000010,
            Resizable       = 0x00000020,
            Minimized       = 0x00000040,
            Maximized       = 0x00000080,
            Grabbed         = 0x00000100,
            InputFocus      = 0x00000200,
            MouseFocus      = 0x00000400,
            Foreign         = 0x00000800,
            FullscreenDesktop = 0x00001001,
            AllowHighDPI    = 0x00002000,
            MouseCapture    = 0x00004000,
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Event
        {
            public uint TimeStamp;
            public uint WindowID;
            public EventId EventID;
            private byte padding1;
            private byte padding2;
            private byte padding3;
            public int Data1;
            public int Data2;
        }

        public enum SysWMType
        {
            Unknown,
            Windows,
            X11,
            Directfb,
            Cocoa,
            UiKit,
            Wayland,
            Mir,
            WinRt,
            Android
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SDL_SysWMinfo_Win
        {
            public IntPtr window; // HWND
            public IntPtr hdc;    // HDC
            public IntPtr hinstance; // HINSTANCE
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct SDL_SysWMinfo_Info
        {
            [FieldOffset(0)]
            public SDL_SysWMinfo_Win win;
            // additional platforms here...
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SDL_SysWMinfo
        {
            public Version version;
            public SysWMType subsystem;
            public SDL_SysWMinfo_Info info;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl3_createwindow(string title, int w, int h, ulong flags);
        private d_sdl3_createwindow SDL3_CreateWindow;

        public IntPtr Create(string title, int x, int y, int w, int h, Sdl.Window.State flags)
        {
            State sdl3Flags = flags & ~State.Shown;
            IntPtr pointer = SDL3_CreateWindow(title, w, h, unchecked((ulong)(uint)sdl3Flags));
            if (pointer != IntPtr.Zero)
                SetPosition(pointer, x, y);

            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_destroywindow(IntPtr window);
        public d_sdl_destroywindow Destroy;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate uint d_sdl_getwindowid(IntPtr window);
        public d_sdl_getwindowid GetWindowId;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_getwindowdisplayindex(IntPtr window);
        private d_sdl_getwindowdisplayindex SDL_GetWindowDisplayIndex;

        public int GetDisplayIndex(IntPtr window)
        {
            int res = SDL_GetWindowDisplayIndex(window);

            _sdl.GetError(res);
            return res;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_getwindowflags(IntPtr window);
        public d_sdl_getwindowflags GetWindowFlags;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setwindowicon(IntPtr window, IntPtr icon);
        public d_sdl_setwindowicon SetIcon;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_getwindowposition(IntPtr window, out int x, out int y);
        public d_sdl_getwindowposition GetPosition;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_getwindowsize(IntPtr window, out int w, out int h);
        public d_sdl_getwindowsize GetSize;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setwindowbordered(IntPtr window, int bordered);
        public d_sdl_setwindowbordered SetBordered;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool d_sdl3_setwindowfullscreen(IntPtr window, bool enabled);
        private d_sdl3_setwindowfullscreen SDL3_SetWindowFullscreen;

        public void SetFullscreen(IntPtr window, Sdl.Window.State flags)
        {
            bool enabled = flags != 0;
            bool res = SDL3_SetWindowFullscreen(window, enabled);
            if (!res)
                Debug.WriteLine(_sdl.GetError());
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setwindowposition(IntPtr window, int x, int y);
        public d_sdl_setwindowposition SetPosition;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setwindowresizable(IntPtr window, bool resizable);
        public d_sdl_setwindowresizable SetResizable;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setwindowsize(IntPtr window, int w, int h);
        public d_sdl_setwindowsize SetSize;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private unsafe delegate void d_sdl_setwindowtitle(IntPtr window, byte* value);
        private d_sdl_setwindowtitle SDL_SetWindowTitle;

        public unsafe void SetTitle(IntPtr handle, string title)
        {
            byte[] str = Encoding.UTF8.GetBytes(title+'\0');

            fixed (byte* pStr = str)
            {
                SDL_SetWindowTitle(handle, pStr);
            }
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_showwindow(IntPtr window);
        public d_sdl_showwindow Show;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate bool d_sdl_getwindowwminfo(IntPtr window, ref SDL_SysWMinfo sysWMinfo);
        public d_sdl_getwindowwminfo GetWindowWMInfo;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_getwindowborderssize(IntPtr window, out int top, out int left, out int right, out int bottom);
        public d_sdl_getwindowborderssize GetBorderSize;


        private void LoadEntryPoints(IntPtr library)
        {
            SDL3_CreateWindow = FuncLoader.LoadFunctionOrNull<d_sdl3_createwindow>(library, "SDL_CreateWindow");

            Destroy = FuncLoader.LoadFunctionOrNull<d_sdl_destroywindow>(library, "SDL_DestroyWindow");
            GetWindowId = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowid>(library, "SDL_GetWindowID");
            SDL_GetWindowDisplayIndex = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowdisplayindex>(library, "SDL_GetDisplayForWindow");
            GetWindowFlags = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowflags>(library, "SDL_GetWindowFlags");
            SetIcon = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowicon>(library, "SDL_SetWindowIcon");
            GetPosition = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowposition>(library, "SDL_GetWindowPosition");
            GetSize = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowsize>(library, "SDL_GetWindowSize");
            SetBordered = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowbordered>(library, "SDL_SetWindowBordered");
            SDL3_SetWindowFullscreen = FuncLoader.LoadFunctionOrNull<d_sdl3_setwindowfullscreen>(library, "SDL_SetWindowFullscreen");
            SetPosition = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowposition>(library, "SDL_SetWindowPosition");
            SetResizable = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowresizable>(library, "SDL_SetWindowResizable");
            SetSize = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowsize>(library, "SDL_SetWindowSize");
            SDL_SetWindowTitle = FuncLoader.LoadFunctionOrNull<d_sdl_setwindowtitle>(library, "SDL_SetWindowTitle");
            Show = FuncLoader.LoadFunctionOrNull<d_sdl_showwindow>(library, "SDL_ShowWindow");
            GetWindowWMInfo = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowwminfo>(library, "SDL_GetWindowWMInfo");
            GetBorderSize = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowborderssize>(library, "SDL_GetWindowBordersSize");
        }
    }

    public class Display
    {
        private Sdl _sdl;

        [StructLayout(LayoutKind.Sequential)]
        private struct SDL3Mode
        {
            public uint DisplayId;
            public uint Format;
            public int Width;
            public int Height;
            public float PixelDensity;
            public float RefreshRate;
            public int RefreshRateNumerator;
            public int RefreshRateDenominator;
            public IntPtr DriverData;
        }

        public struct Mode
        {
            public uint Format;
            public int Width;
            public int Height;
            public int RefreshRate;
            public IntPtr DriverData;
        }

        public Display(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        private uint GetDisplayIdByIndex(int displayIndex)
        {
            int count;
            IntPtr displays = SDL_GetDisplays(out count);
            if (displays == IntPtr.Zero || displayIndex < 0 || displayIndex >= count)
            {
                if (displays != IntPtr.Zero)
                    _sdl.SDL_Free(displays);
                return 0;
            }

            uint id = unchecked((uint)Marshal.ReadInt32(displays, displayIndex * sizeof(uint)));
            _sdl.SDL_Free(displays);
            return id;
        }

        private int GetDisplayIndexById(uint displayId)
        {
            int count;
            IntPtr displays = SDL_GetDisplays(out count);
            if (displays == IntPtr.Zero)
                return 0;

            for (int i = 0; i < count; i++)
            {
                uint id = unchecked((uint)Marshal.ReadInt32(displays, i * sizeof(uint)));
                if (id == displayId)
                {
                    _sdl.SDL_Free(displays);
                    return i;
                }
            }

            _sdl.SDL_Free(displays);
            return 0;
        }

        private static Mode ToMode(SDL3Mode mode)
        {
            Mode result;
            result.Format = mode.Format;
            result.Width = mode.Width;
            result.Height = mode.Height;
            result.RefreshRate = (int)mode.RefreshRate;
            result.DriverData = mode.DriverData;
            return result;
        }

        private static SDL3Mode ToSDL3Mode(Mode mode)
        {
            SDL3Mode result = default(SDL3Mode);
            result.Format = mode.Format;
            result.Width = mode.Width;
            result.Height = mode.Height;
            result.RefreshRate = mode.RefreshRate;
            result.DriverData = mode.DriverData;
            return result;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_getdisplays(out int count);
        private d_sdl_getdisplays SDL_GetDisplays;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_getdisplaybounds(uint displayId, out Rectangle rect);
        private d_sdl_getdisplaybounds SDL_GetDisplayBounds;

        public void GetBounds(int displayIndex, out Rectangle rect)
        {
            int res = SDL_GetDisplayBounds(GetDisplayIdByIndex(displayIndex), out rect);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_getcurrentdisplaymode(uint displayId);
        private d_sdl_getcurrentdisplaymode SDL_GetCurrentDisplayMode;

        public void GetCurrentDisplayMode(int displayIndex, out Mode mode)
        {
            IntPtr pointer = SDL_GetCurrentDisplayMode(GetDisplayIdByIndex(displayIndex));
            _sdl.GetError(pointer);

            if (pointer == IntPtr.Zero)
            {
                mode = default(Mode);
                return;
            }

            mode = ToMode((SDL3Mode)Marshal.PtrToStructure(pointer, typeof(SDL3Mode)));
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_getfullscreendisplaymodes(uint displayId, out int count);
        private d_sdl_getfullscreendisplaymodes SDL_GetFullscreenDisplayModes;

        public void GetDisplayMode(int displayIndex, int modeIndex, out Mode mode)
        {
            int count;
            IntPtr modes = SDL_GetFullscreenDisplayModes(GetDisplayIdByIndex(displayIndex), out count);
            _sdl.GetError(modes);

            if (modes == IntPtr.Zero || modeIndex < 0 || modeIndex >= count)
            {
                if (modes != IntPtr.Zero)
                    _sdl.SDL_Free(modes);
                mode = default(Mode);
                return;
            }

            IntPtr modePtr = Marshal.ReadIntPtr(modes, modeIndex * IntPtr.Size);
            mode = ToMode((SDL3Mode)Marshal.PtrToStructure(modePtr, typeof(SDL3Mode)));
            _sdl.SDL_Free(modes);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool d_sdl_getclosestdisplaymode(uint displayId, ref SDL3Mode mode, out SDL3Mode closest);
        private d_sdl_getclosestdisplaymode SDL_GetClosestDisplayMode;

        public void GetClosestDisplayMode(int displayIndex, Mode mode, out Mode closest)
        {
            SDL3Mode sdl3Mode = ToSDL3Mode(mode);
            SDL3Mode sdl3Closest;

            bool res = SDL_GetClosestDisplayMode(GetDisplayIdByIndex(displayIndex), ref sdl3Mode, out sdl3Closest);
            if (!res)
                _sdl.GetError(-1);

            closest = ToMode(sdl3Closest);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_getdisplayname(uint displayId);
        private d_sdl_getdisplayname SDL_GetDisplayName;

        public string GetDisplayName(int index)
        {
            IntPtr pointer = SDL_GetDisplayName(GetDisplayIdByIndex(index));
            _sdl.GetError(pointer);
            return InteropHelpers.Utf8ToString(pointer);
        }

        public int GetNumDisplayModes(int displayIndex)
        {
            int count;
            IntPtr modes = SDL_GetFullscreenDisplayModes(GetDisplayIdByIndex(displayIndex), out count);
            _sdl.GetError(modes);
            if (modes != IntPtr.Zero)
                _sdl.SDL_Free(modes);
            return count;
        }

        public int GetNumVideoDisplays()
        {
            int count;
            IntPtr displays = SDL_GetDisplays(out count);
            _sdl.GetError(displays);
            if (displays != IntPtr.Zero)
                _sdl.SDL_Free(displays);
            return count;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate uint d_sdl_getwindowdisplayindex(IntPtr window);
        private d_sdl_getwindowdisplayindex SDL_GetWindowDisplayIndex;

        public int GetWindowDisplayIndex(IntPtr window)
        {
            uint res = SDL_GetWindowDisplayIndex(window);
            _sdl.GetError(unchecked((int)res));
            return GetDisplayIndexById(res);
        }


        private void LoadEntryPoints(IntPtr library)
        {
            SDL_GetDisplays = FuncLoader.LoadFunctionOrNull<d_sdl_getdisplays>(library, "SDL_GetDisplays");
            SDL_GetDisplayBounds = FuncLoader.LoadFunctionOrNull<d_sdl_getdisplaybounds>(library, "SDL_GetDisplayBounds");
            SDL_GetCurrentDisplayMode = FuncLoader.LoadFunctionOrNull<d_sdl_getcurrentdisplaymode>(library, "SDL_GetCurrentDisplayMode");
            SDL_GetFullscreenDisplayModes = FuncLoader.LoadFunctionOrNull<d_sdl_getfullscreendisplaymodes>(library, "SDL_GetFullscreenDisplayModes");
            SDL_GetClosestDisplayMode = FuncLoader.LoadFunctionOrNull<d_sdl_getclosestdisplaymode>(library, "SDL_GetClosestFullscreenDisplayMode");
            SDL_GetDisplayName = FuncLoader.LoadFunctionOrNull<d_sdl_getdisplayname>(library, "SDL_GetDisplayName");
            SDL_GetWindowDisplayIndex = FuncLoader.LoadFunctionOrNull<d_sdl_getwindowdisplayindex>(library, "SDL_GetDisplayForWindow");
        }
    }

    public class GL
    {
        private Sdl _sdl;

        public enum Attribute
        {
            RedSize,
            GreenSize,
            BlueSize,
            AlphaSize,
            BufferSize,
            DoubleBuffer,
            DepthSize,
            StencilSize,
            AccumRedSize,
            AccumGreenSize,
            AccumBlueSize,
            AccumAlphaSize,
            Stereo,
            MultiSampleBuffers,
            MultiSampleSamples,
            AcceleratedVisual,
            RetainedBacking,
            ContextMajorVersion,
            ContextMinorVersion,
            ContextEgl,
            ContextFlags,
            ContextProfileMask,
            ShareWithCurrentContext,
            FramebufferSRGBCapable,
            ContextReleaseBehaviour,
        }

        public enum ContextProfile : int
        {
            /// <summary>leaves the choice of profile up to SDL</summary>
            Default = 0,
            Core = 1,
            Compatibility = 2,
            ES = 3,
        }

        [Flags]
        public enum ContextFlag : int
        {
            Debug             = 1,
            ForwardCompatible = 2,
            RobustAccess      = 4,
            ResetIsolation    = 8,
        }

        public enum ContextReleaseBehaviour : int
        {
            None  = 0,
            Flush = 1,
        }

        public GL(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }


        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gl_createcontext(IntPtr window);
        private d_sdl_gl_createcontext SDL_GL_CreateContext;

        public IntPtr CreateGLContext(IntPtr window)
        {
            IntPtr pointer = SDL_GL_CreateContext(window);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_gl_deletecontext(IntPtr context);
        public d_sdl_gl_deletecontext DeleteContext;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gl_getcurrentcontext();
        private d_sdl_gl_getcurrentcontext SDL_GL_GetCurrentContext;

        public IntPtr GetCurrentContext()
        {
            IntPtr pointer = SDL_GL_GetCurrentContext();
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate IntPtr d_sdl_gl_getprocaddress(string proc);
        public d_sdl_gl_getprocaddress GetProcAddress;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gl_getswapinterval();
        public d_sdl_gl_getswapinterval GetSwapInterval;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gl_makecurrent(IntPtr window, IntPtr context);
        public d_sdl_gl_makecurrent MakeCurrent;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_gl_setattribute(Attribute attr, int value);
        private d_sdl_gl_setattribute SDL_GL_SetAttribute;

        public int SetAttribute(Attribute attr, int value)
        {
            int res = SDL_GL_SetAttribute(attr, value);
            _sdl.GetError(res);
            return res;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gl_setswapinterval(int interval);
        public d_sdl_gl_setswapinterval SetSwapInterval;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_gl_swapwindow(IntPtr window);
        public d_sdl_gl_swapwindow SwapWindow;

        private void LoadEntryPoints(IntPtr library)
        {
            SDL_GL_CreateContext = FuncLoader.LoadFunctionOrNull<d_sdl_gl_createcontext>(library, "SDL_GL_CreateContext");
            DeleteContext = FuncLoader.LoadFunctionOrNull<d_sdl_gl_deletecontext>(library, "SDL_GL_DestroyContext");
            SDL_GL_GetCurrentContext = FuncLoader.LoadFunctionOrNull<d_sdl_gl_getcurrentcontext>(library, "SDL_GL_GetCurrentContext");
            GetProcAddress = FuncLoader.LoadFunctionOrNull<d_sdl_gl_getprocaddress>(library, "SDL_GL_GetProcAddress");
            GetSwapInterval = FuncLoader.LoadFunctionOrNull<d_sdl_gl_getswapinterval>(library, "SDL_GL_GetSwapInterval");
            MakeCurrent = FuncLoader.LoadFunctionOrNull<d_sdl_gl_makecurrent>(library, "SDL_GL_MakeCurrent");
            SDL_GL_SetAttribute = FuncLoader.LoadFunctionOrNull<d_sdl_gl_setattribute>(library, "SDL_GL_SetAttribute");
            SetSwapInterval = FuncLoader.LoadFunctionOrNull<d_sdl_gl_setswapinterval>(library, "SDL_GL_SetSwapInterval");
            SwapWindow = FuncLoader.LoadFunctionOrNull<d_sdl_gl_swapwindow>(library, "SDL_GL_SwapWindow");
        }
    }

    public class Mouse
    {
        private Sdl _sdl;

        [Flags]
        public enum Button
        {
            Left = 1 << 0,
            Middle = 1 << 1,
            Right = 1 << 2,
            X1Mask = 1 << 3,
            X2Mask = 1 << 4
        }

        public enum SystemCursor
        {
            Arrow,
            IBeam,
            Wait,
            Crosshair,
            WaitArrow,
            SizeNWSE,
            SizeNESW,
            SizeWE,
            SizeNS,
            SizeAll,
            No,
            Hand
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MotionEvent
        {
            public uint Timestamp;
            public uint WindowID;
            public uint Which;
            public byte State;
            private byte _padding1;
            private byte _padding2;
            private byte _padding3;
            public int X;
            public int Y;
            public int Xrel;
            public int Yrel;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct WheelEvent
        {
            public uint TimeStamp;
            public uint WindowId;
            public uint Which;
            public int X;
            public int Y;
            public uint Direction;
        }

        public Mouse(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_createcolorcursor(IntPtr surface, int x, int y);
        private d_sdl_createcolorcursor SDL_CreateColorCursor;

        public IntPtr CreateColorCursor(IntPtr surface, int x, int y)
        {
            IntPtr pointer = SDL_CreateColorCursor(surface, x, y);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_createsystemcursor(SystemCursor id);
        private d_sdl_createsystemcursor SDL_CreateSystemCursor;

        public IntPtr CreateSystemCursor(SystemCursor id)
        {
            IntPtr pointer = SDL_CreateSystemCursor(id);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_freecursor(IntPtr cursor);
        public d_sdl_freecursor FreeCursor;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Button d_sdl_getglobalmousestate(out int x, out int y);
        public d_sdl_getglobalmousestate GetGlobalState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate uint d_sdl3_getglobalmousestate(out float x, out float y);
        private d_sdl3_getglobalmousestate SDL3_GetGlobalState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Button d_sdl_getmousestate(out int x, out int y);
        public d_sdl_getmousestate GetState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate uint d_sdl3_getmousestate(out float x, out float y);
        private d_sdl3_getmousestate SDL3_GetState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Button d_sdl_getrelativemousestate(out int x, out int y);
        public d_sdl_getrelativemousestate GetRelativeState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate uint d_sdl3_getrelativemousestate(out float x, out float y);
        private d_sdl3_getrelativemousestate SDL3_GetRelativeState;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_setcursor(IntPtr cursor);
        public d_sdl_setcursor SetCursor;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_showcursor(int toggle);
        public d_sdl_showcursor ShowCursor;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void d_sdl3_showcursor();
        private d_sdl3_showcursor SDL3_ShowCursor;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void d_sdl3_hidecursor();
        private d_sdl3_hidecursor SDL3_HideCursor;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool d_sdl3_cursorvisible();
        private d_sdl3_cursorvisible SDL3_CursorVisible;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_warpmouseinwindow(IntPtr window, int x, int y);
        public d_sdl_warpmouseinwindow WarpInWindow;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void d_sdl3_warpmouseinwindow(IntPtr window, float x, float y);
        private d_sdl3_warpmouseinwindow SDL3_WarpInWindow;

        private Button GetGlobalStateSdl3(out int x, out int y)
        {
            if (SDL3_GetGlobalState == null)
            {
                x = 0;
                y = 0;
                return 0;
            }

            float fx, fy;
            uint state = SDL3_GetGlobalState(out fx, out fy);
            x = (int)fx;
            y = (int)fy;
            return (Button)state;
        }

        private Button GetStateSdl3(out int x, out int y)
        {
            if (SDL3_GetState == null)
            {
                x = 0;
                y = 0;
                return 0;
            }

            float fx, fy;
            uint state = SDL3_GetState(out fx, out fy);
            x = (int)fx;
            y = (int)fy;
            return (Button)state;
        }

        private Button GetRelativeStateSdl3(out int x, out int y)
        {
            if (SDL3_GetRelativeState == null)
            {
                x = 0;
                y = 0;
                return 0;
            }

            float fx, fy;
            uint state = SDL3_GetRelativeState(out fx, out fy);
            x = (int)fx;
            y = (int)fy;
            return (Button)state;
        }

        private int ShowCursorSdl3(int toggle)
        {
            if (toggle > 0)
            {
                if (SDL3_ShowCursor != null)
                    SDL3_ShowCursor();
            }
            else if (toggle == 0)
            {
                if (SDL3_HideCursor != null)
                    SDL3_HideCursor();
            }

            if (SDL3_CursorVisible == null)
                return 1;

            return SDL3_CursorVisible() ? 1 : 0;
        }

        private void WarpInWindowSdl3(IntPtr window, int x, int y)
        {
            if (SDL3_WarpInWindow != null)
                SDL3_WarpInWindow(window, x, y);
        }

        private void LoadEntryPoints(IntPtr library)
        {
            SDL_CreateColorCursor = FuncLoader.LoadFunctionOrNull<d_sdl_createcolorcursor>(library, "SDL_CreateColorCursor");
            SDL_CreateSystemCursor = FuncLoader.LoadFunctionOrNull<d_sdl_createsystemcursor>(library, "SDL_CreateSystemCursor");
            FreeCursor = FuncLoader.LoadFunctionOrNull<d_sdl_freecursor>(library, "SDL_DestroyCursor");

            SDL3_GetGlobalState = FuncLoader.LoadFunctionOrNull<d_sdl3_getglobalmousestate>(library, "SDL_GetGlobalMouseState");
            SDL3_GetState = FuncLoader.LoadFunctionOrNull<d_sdl3_getmousestate>(library, "SDL_GetMouseState");
            SDL3_GetRelativeState = FuncLoader.LoadFunctionOrNull<d_sdl3_getrelativemousestate>(library, "SDL_GetRelativeMouseState");

            GetGlobalState = GetGlobalStateSdl3;
            GetState = GetStateSdl3;
            GetRelativeState = GetRelativeStateSdl3;

            SetCursor = FuncLoader.LoadFunctionOrNull<d_sdl_setcursor>(library, "SDL_SetCursor");
            SDL3_ShowCursor = FuncLoader.LoadFunctionOrNull<d_sdl3_showcursor>(library, "SDL_ShowCursor");
            SDL3_HideCursor = FuncLoader.LoadFunctionOrNull<d_sdl3_hidecursor>(library, "SDL_HideCursor");
            SDL3_CursorVisible = FuncLoader.LoadFunctionOrNull<d_sdl3_cursorvisible>(library, "SDL_CursorVisible");
            ShowCursor = ShowCursorSdl3;

            SDL3_WarpInWindow = FuncLoader.LoadFunctionOrNull<d_sdl3_warpmouseinwindow>(library, "SDL_WarpMouseInWindow");
            WarpInWindow = WarpInWindowSdl3;
        }
    }

    public class Touch
    {
        private Sdl _sdl;

        public enum TouchDeviceType
        {
            Invalid          =   -1,
            Direct           = 0x00,
            IndirectAbsolute = 0x01,
            IndirectRelative = 0x02,
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct FingerEvent
        {
            public uint Timestamp;
            public long TouchId;
            public long FingerId;
            public float X;
            public float Y;
            public float Dx;
            public float Dy;
            public float Pressure;
            public uint WindowID;
        }

        public Touch(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_getnumtouchdevices();
        public d_sdl_getnumtouchdevices GetNumTouchDevices;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gettouchdevices(out int count);
        private d_sdl_gettouchdevices SDL_GetTouchDevices;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate long d_sdl_gettouchdevice(int index);
        public d_sdl_gettouchdevice GetTouchDevice;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gettouchfingers(ulong touchId, out int count);
        private d_sdl_gettouchfingers SDL_GetTouchFingers;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_getnumtouchfingers(long touchId);
        public d_sdl_getnumtouchfingers GetNumTouchFingers;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate TouchDeviceType d_sdl_gettouchdevicetype(long touchId);
        public d_sdl_gettouchdevicetype GetTouchDeviceType;

        private int GetNumTouchDevicesSdl3()
        {
            int count;
            IntPtr devices = SDL_GetTouchDevices(out count);
            _sdl.GetError(devices);
            if (devices != IntPtr.Zero)
                _sdl.SDL_Free(devices);
            return count;
        }

        private long GetTouchDeviceSdl3(int index)
        {
            int count;
            IntPtr devices = SDL_GetTouchDevices(out count);
            _sdl.GetError(devices);
            if (devices == IntPtr.Zero || index < 0 || index >= count)
            {
                if (devices != IntPtr.Zero)
                    _sdl.SDL_Free(devices);
                return 0;
            }

            long id = Marshal.ReadInt64(devices, index * sizeof(long));
            _sdl.SDL_Free(devices);
            return id;
        }

        private int GetNumTouchFingersSdl3(long touchId)
        {
            int count;
            IntPtr fingers = SDL_GetTouchFingers(unchecked((ulong)touchId), out count);
            _sdl.GetError(fingers);
            if (fingers != IntPtr.Zero)
                _sdl.SDL_Free(fingers);
            return count;
        }

        private void LoadEntryPoints(IntPtr library)
        {
            SDL_GetTouchDevices = FuncLoader.LoadFunctionOrNull<d_sdl_gettouchdevices>(library, "SDL_GetTouchDevices");
            SDL_GetTouchFingers = FuncLoader.LoadFunctionOrNull<d_sdl_gettouchfingers>(library, "SDL_GetTouchFingers");
            GetNumTouchDevices = GetNumTouchDevicesSdl3;
            GetTouchDevice = GetTouchDeviceSdl3;
            GetNumTouchFingers = GetNumTouchFingersSdl3;
            GetTouchDeviceType = FuncLoader.LoadFunctionOrNull<d_sdl_gettouchdevicetype>(library, "SDL_GetTouchDeviceType");
        }
    }

    public class Keyboard
    {
        private Sdl _sdl;

        public struct Keysym
        {
            public int Scancode;
            public int Sym;
            public Keymod Mod;
            public uint Unicode;
        }

        [Flags]
        public enum Keymod : ushort
        {
            None = 0x0000,
            LeftShift = 0x0001,
            RightShift = 0x0002,
            LeftCtrl = 0x0040,
            RightCtrl = 0x0080,
            LeftAlt = 0x0100,
            RightAlt = 0x0200,
            LeftGui = 0x0400,
            RightGui = 0x0800,
            NumLock = 0x1000,
            CapsLock = 0x2000,
            AltGr = 0x4000,
            Reserved = 0x8000,
            Ctrl = (LeftCtrl | RightCtrl),
            Shift = (LeftShift | RightShift),
            Alt = (LeftAlt | RightAlt),
            Gui = (LeftGui | RightGui)
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Event
        {
            public uint TimeStamp;
            public uint WindowId;
            public byte State;
            public byte Repeat;
            private byte padding2;
            private byte padding3;
            public Keysym Keysym;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct TextEditingEvent
        {
            public uint Timestamp;
            public uint WindowId;
            public fixed byte Text[32];
            public int Start;
            public int Length;
        }

        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct TextInputEvent
        {
            public uint Timestamp;
            public uint WindowId;
            public fixed byte Text[32];
        }


        public Keyboard(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Keymod d_sdl_getmodstate();
        public d_sdl_getmodstate GetModState;

        private void LoadEntryPoints(IntPtr library)
        {
            GetModState = FuncLoader.LoadFunctionOrNull<d_sdl_getmodstate>(library, "SDL_GetModState");
        }
    }

    public class Joystick
    {
        private Sdl _sdl;

        [Flags]
        public enum Hat : byte
        {
            Centered = 0,

            Up    = 1 << 0,
            Right = 1 << 1,
            Down  = 1 << 2,
            Left  = 1 << 3
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DeviceEvent
        {
            public uint TimeStamp;
            public int Which;
        }

        public Joystick(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_joystickclose(IntPtr joystick);
        public d_sdl_joystickclose Close;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_joystickfrominstanceid(int joyid);
        private d_sdl_joystickfrominstanceid SDL_JoystickFromInstanceID;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_getjoysticks(out int count);
        private d_sdl_getjoysticks SDL_GetJoysticks;

        internal uint GetJoystickIdByIndex(int deviceIndex)
        {
            if (SDL_GetJoysticks == null)
                return unchecked((uint)deviceIndex);

            int count;
            IntPtr ids = SDL_GetJoysticks(out count);
            if (ids == IntPtr.Zero || deviceIndex < 0 || deviceIndex >= count)
                return 0;

            uint joystickId = unchecked((uint)Marshal.ReadInt32(ids, deviceIndex * sizeof(uint)));
            _sdl.SDL_Free(ids);
            return joystickId;
        }

        public IntPtr FromInstanceID(int joyid)
        {
            IntPtr pointer = SDL_JoystickFromInstanceID(joyid);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate short d_sdl_joystickgetaxis(IntPtr joystick, int axis);
        public d_sdl_joystickgetaxis GetAxis;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate byte d_sdl_joystickgetbutton(IntPtr joystick, int button);
        public d_sdl_joystickgetbutton GetButton;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_joystickname(IntPtr joystick);
        private d_sdl_joystickname JoystickName;

        public string GetJoystickName(IntPtr joystick)
        {
            return InteropHelpers.Utf8ToString(JoystickName(joystick));
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Guid d_sdl_joystickgetguid(IntPtr joystick);
        public d_sdl_joystickgetguid GetGUID;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate Hat d_sdl_joystickgethat(IntPtr joystick, int hat);
        public d_sdl_joystickgethat GetHat;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_joystickinstanceid(IntPtr joystick);
        public d_sdl_joystickinstanceid InstanceID;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_joystickopen(int deviceIndex);
        private d_sdl_joystickopen SDL_JoystickOpen;

        public IntPtr Open(int deviceIndex)
        {
            deviceIndex = unchecked((int)GetJoystickIdByIndex(deviceIndex));

            IntPtr pointer = SDL_JoystickOpen(deviceIndex);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_joysticknumaxes(IntPtr joystick);
        private d_sdl_joysticknumaxes SDL_JoystickNumAxes;

        public int NumAxes(IntPtr joystick)
        {
            int res = SDL_JoystickNumAxes(joystick);
            _sdl.GetError(res);
            return res;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_joysticknumbuttons(IntPtr joystick);
        private d_sdl_joysticknumbuttons SDL_JoystickNumButtons;

        public int NumButtons(IntPtr joystick)
        {
            int res = SDL_JoystickNumButtons(joystick);
            _sdl.GetError(res);
            return res;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_joysticknumhats(IntPtr joystick);
        private d_sdl_joysticknumhats SDL_JoystickNumHats;

        public int NumHats(IntPtr joystick)
        {
            int res = SDL_JoystickNumHats(joystick);
            _sdl.GetError(res);
            return res;
        }

        public int NumJoysticks()
        {
            if (SDL_GetJoysticks == null)
                return 0;

            int count;
            IntPtr ids = SDL_GetJoysticks(out count);
            if (ids != IntPtr.Zero)
                _sdl.SDL_Free(ids);
            return count;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_JoystickUpdate();
        public d_sdl_JoystickUpdate JoystickUpdate;

        private void LoadEntryPoints(IntPtr library)
        {
            Close = FuncLoader.LoadFunctionOrNull<d_sdl_joystickclose>(library, "SDL_CloseJoystick");
            SDL_JoystickFromInstanceID = FuncLoader.LoadFunctionOrNull<d_sdl_joystickfrominstanceid>(library, "SDL_GetJoystickFromID");
            GetAxis = FuncLoader.LoadFunctionOrNull<d_sdl_joystickgetaxis>(library, "SDL_GetJoystickAxis");
            GetButton = FuncLoader.LoadFunctionOrNull<d_sdl_joystickgetbutton>(library, "SDL_GetJoystickButton");
            JoystickName = FuncLoader.LoadFunctionOrNull<d_sdl_joystickname>(library, "SDL_GetJoystickName");
            GetGUID = FuncLoader.LoadFunctionOrNull<d_sdl_joystickgetguid>(library, "SDL_GetJoystickGUID");
            GetHat = FuncLoader.LoadFunctionOrNull<d_sdl_joystickgethat>(library, "SDL_GetJoystickHat");
            InstanceID = FuncLoader.LoadFunctionOrNull<d_sdl_joystickinstanceid>(library, "SDL_GetJoystickID");
            SDL_JoystickOpen = FuncLoader.LoadFunctionOrNull<d_sdl_joystickopen>(library, "SDL_OpenJoystick");
            SDL_JoystickNumAxes = FuncLoader.LoadFunctionOrNull<d_sdl_joysticknumaxes>(library, "SDL_GetNumJoystickAxes");
            SDL_JoystickNumButtons = FuncLoader.LoadFunctionOrNull<d_sdl_joysticknumbuttons>(library, "SDL_GetNumJoystickButtons");
            SDL_JoystickNumHats = FuncLoader.LoadFunctionOrNull<d_sdl_joysticknumhats>(library, "SDL_GetNumJoystickHats");
            SDL_GetJoysticks = FuncLoader.LoadFunctionOrNull<d_sdl_getjoysticks>(library, "SDL_GetJoysticks");
            JoystickUpdate = FuncLoader.LoadFunctionOrNull<d_sdl_JoystickUpdate>(library, "SDL_UpdateJoysticks");
        }
    }

    public class GameController
    {
        private Sdl _sdl;

        public enum Axis
        {
            Invalid = -1,
            LeftX,
            LeftY,
            RightX,
            RightY,
            TriggerLeft,
            TriggerRight,
            Max,
        }

        public enum Button
        {
            Invalid = -1,
            A,
            B,
            X,
            Y,
            Back,
            Guide,
            Start,
            LeftStick,
            RightStick,
            LeftShoulder,
            RightShoulder,
            DpadUp,
            DpadDown,
            DpadLeft,
            DpadRight,
            Max,
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DeviceEvent
        {
            public uint TimeStamp;
            public int Which;
        }

        public GameController(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gamecontrolleraddmapping(string mappingString);
        public d_sdl_gamecontrolleraddmapping AddMapping;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gamecontrolleraddmappingsfromrw(IntPtr rw, int freew);
        public d_sdl_gamecontrolleraddmappingsfromrw AddMappingFromRw;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_gamecontrollerclose(IntPtr gamecontroller);
        public d_sdl_gamecontrollerclose Close;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_joystickfrominstanceid(int joyid);
        private d_sdl_joystickfrominstanceid SDL_GameControllerFromInstanceID;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool d_sdl3_gamecontrollerrumble(IntPtr gamecontroller, ushort left, ushort right, uint duration);
        private d_sdl3_gamecontrollerrumble SDL3_GameControllerRumble;
        private d_sdl3_gamecontrollerrumble SDL3_GameControllerRumbleTriggers;

        private int GameControllerRumbleSdl3(IntPtr gamecontroller, ushort left, ushort right, uint duration)
        {
            if (SDL3_GameControllerRumble == null)
                return -1;

            return SDL3_GameControllerRumble(gamecontroller, left, right, duration) ? 0 : -1;
        }

        private int GameControllerRumbleTriggersSdl3(IntPtr gamecontroller, ushort left, ushort right, uint duration)
        {
            if (SDL3_GameControllerRumbleTriggers == null)
                return -1;

            return SDL3_GameControllerRumbleTriggers(gamecontroller, left, right, duration) ? 0 : -1;
        }

        private byte HasRumbleSdl3(IntPtr gamecontroller)
        {
            return (byte)(SDL3_GameControllerRumble != null ? 1 : 0);
        }

        private byte HasRumbleTriggersSdl3(IntPtr gamecontroller)
        {
            return (byte)(SDL3_GameControllerRumbleTriggers != null ? 1 : 0);
        }

        public IntPtr FromInstanceID(int joyid)
        {
            IntPtr pointer = SDL_GameControllerFromInstanceID(joyid);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate short d_sdl_gamecontrollergetaxis(IntPtr gamecontroller, Axis axis);
        public d_sdl_gamecontrollergetaxis GetAxis;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate byte d_sdl_gamecontrollergetbutton(IntPtr gamecontroller, Button button);
        public d_sdl_gamecontrollergetbutton GetButton;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gamecontrollergetjoystick(IntPtr gamecontroller);
        private d_sdl_gamecontrollergetjoystick SDL_GameControllerGetJoystick;

        public IntPtr GetJoystick(IntPtr gamecontroller)
        {
            IntPtr pointer = SDL_GameControllerGetJoystick(gamecontroller);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate byte d_sdl_isgamecontroller(int joystickIndex);
        public d_sdl_isgamecontroller IsGameController;
        private d_sdl_isgamecontroller SDL3_IsGameController;

        private int GetJoystickIdForGamepadIndex(int joystickIndex)
        {
            return unchecked((int)_sdl.JOYSTICK.GetJoystickIdByIndex(joystickIndex));
        }

        private byte IsGameControllerSdl3(int joystickIndex)
        {
            if (SDL3_IsGameController == null)
                return 0;

            return SDL3_IsGameController(GetJoystickIdForGamepadIndex(joystickIndex));
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate IntPtr d_sdl_gamecontrollermapping(IntPtr gamecontroller);
        public d_sdl_gamecontrollermapping SDL_GameControllerMapping;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gamecontrolleropen(int joystickIndex);
        private d_sdl_gamecontrolleropen SDL_GameControllerOpen;

        public IntPtr Open(int joystickIndex)
        {
            joystickIndex = GetJoystickIdForGamepadIndex(joystickIndex);
            IntPtr pointer = SDL_GameControllerOpen(joystickIndex);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_gamecontrollername(IntPtr gamecontroller);
        private d_sdl_gamecontrollername SDL_GameControllerName;

        public string GetName(IntPtr gamecontroller)
        {
            return InteropHelpers.Utf8ToString(SDL_GameControllerName(gamecontroller));
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_gamecontrollerrumble(IntPtr gamecontroller, ushort left, ushort right, uint duration);
        public d_sdl_gamecontrollerrumble Rumble;
        public d_sdl_gamecontrollerrumble RumbleTriggers;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate byte d_sdl_gamecontrollerhasrumble(IntPtr gamecontroller);
        public d_sdl_gamecontrollerhasrumble HasRumble;
        public d_sdl_gamecontrollerhasrumble HasRumbleTriggers;


        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_GameControllerUpdate();
        public d_sdl_GameControllerUpdate GameControllerUpdate;

        private void LoadEntryPoints(IntPtr library)
        {            
            AddMapping = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrolleraddmapping>(library, "SDL_AddGamepadMapping");
            AddMappingFromRw = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrolleraddmappingsfromrw>(library, "SDL_AddGamepadMappingsFromIO");
            Close = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollerclose>(library, "SDL_CloseGamepad");
            SDL_GameControllerFromInstanceID = FuncLoader.LoadFunctionOrNull<d_sdl_joystickfrominstanceid>(library, "SDL_GetGamepadFromID");
            GetAxis = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollergetaxis>(library, "SDL_GetGamepadAxis");
            GetButton = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollergetbutton>(library, "SDL_GetGamepadButton");
            SDL_GameControllerGetJoystick = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollergetjoystick>(library, "SDL_GetGamepadJoystick");
            SDL3_IsGameController = FuncLoader.LoadFunctionOrNull<d_sdl_isgamecontroller>(library, "SDL_IsGamepad");
            IsGameController = IsGameControllerSdl3;
            SDL_GameControllerMapping = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollermapping>(library, "SDL_GetGamepadMapping");
            SDL_GameControllerOpen = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrolleropen>(library, "SDL_OpenGamepad");
            SDL_GameControllerName = FuncLoader.LoadFunctionOrNull<d_sdl_gamecontrollername>(library, "SDL_GetGamepadName");

            SDL3_GameControllerRumble = FuncLoader.LoadFunctionOrNull<d_sdl3_gamecontrollerrumble>(library, "SDL_RumbleGamepad");
            SDL3_GameControllerRumbleTriggers = FuncLoader.LoadFunctionOrNull<d_sdl3_gamecontrollerrumble>(library, "SDL_RumbleGamepadTriggers");
            Rumble = GameControllerRumbleSdl3;
            RumbleTriggers = GameControllerRumbleTriggersSdl3;

            HasRumble = HasRumbleSdl3;
            HasRumbleTriggers = HasRumbleTriggersSdl3;
            GameControllerUpdate = FuncLoader.LoadFunctionOrNull<d_sdl_GameControllerUpdate>(library, "SDL_UpdateGamepads");
        }
    }

    public class Haptic
    {
        private Sdl _sdl;

        // For some reason, different game controllers support different maximum values
        // Also, the closer a given res is to the maximum, the more likely the res will be ignored
        // Hence, we're setting an arbitrary safe res as a maximum
        public const uint Infinity = 1000000U;

        public enum EffectId : ushort
        {
            LeftRight = (1 << 2),
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct LeftRight
        {
            public EffectId Type;
            public uint Length;
            public ushort LargeMagnitude;
            public ushort SmallMagnitude;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct Effect
        {
            [FieldOffset(0)] public EffectId type;
            [FieldOffset(0)] public LeftRight leftright;
        }

        public Haptic(Sdl sdl, IntPtr library)
        {
            _sdl = sdl;
            LoadEntryPoints(library);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate void d_sdl_hapticclose(IntPtr haptic);
        public d_sdl_hapticclose Close;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_hapticeffectsupported(IntPtr haptic, ref Effect effect);
        public d_sdl_hapticeffectsupported EffectSupported;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int d_sdl_joystickishaptic(IntPtr joystick);
        public d_sdl_joystickishaptic IsHaptic;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticneweffect(IntPtr haptic, ref Effect effect);
        private d_sdl_hapticneweffect SDL_HapticNewEffect;

        public void NewEffect(IntPtr haptic, ref Effect effect)
        {
            int res = SDL_HapticNewEffect(haptic, ref effect);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate IntPtr d_sdl_hapticopen(int device_index);
        public d_sdl_hapticopen Open;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr d_sdl_hapticopenfromjoystick(IntPtr joystick);
        private d_sdl_hapticopenfromjoystick SDL_HapticOpenFromJoystick;

        public IntPtr OpenFromJoystick(IntPtr joystick)
        {
            IntPtr pointer = SDL_HapticOpenFromJoystick(joystick);
            _sdl.GetError(pointer);
            return pointer;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticrumbleinit(IntPtr haptic);
        private d_sdl_hapticrumbleinit SDL_HapticRumbleInit;

        public void RumbleInit(IntPtr haptic)
        {
            int res = SDL_HapticRumbleInit(haptic);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticrumbleplay(IntPtr haptic, float strength, uint length);
        private d_sdl_hapticrumbleplay SDL_HapticRumblePlay;

        public void RumblePlay(IntPtr haptic, float strength, uint length)
        {
            int res = SDL_HapticRumblePlay(haptic, strength, length);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticrumblesupported(IntPtr haptic);
        private d_sdl_hapticrumblesupported SDL_HapticRumbleSupported;

        public int RumbleSupported(IntPtr haptic)
        {
            int res = SDL_HapticRumbleSupported(haptic);
            _sdl.GetError(res);
            return res;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticruneffect(IntPtr haptic, int effect, uint iterations);
        private d_sdl_hapticruneffect SDL_HapticRunEffect;

        public void RunEffect(IntPtr haptic, int effect, uint iterations)
        {
            int res = SDL_HapticRunEffect(haptic, effect, iterations);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticstopall(IntPtr haptic);
        private d_sdl_hapticstopall SDL_HapticStopAll;

        public void StopAll(IntPtr haptic)
        {
            int res = SDL_HapticStopAll(haptic);
            _sdl.GetError(res);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int d_sdl_hapticupdateeffect(IntPtr haptic, int effect, ref Effect data);
        private d_sdl_hapticupdateeffect SDL_HapticUpdateEffect;

        public void UpdateEffect(IntPtr haptic, int effect, ref Effect data)
        {
            int res = SDL_HapticUpdateEffect(haptic, effect, ref data);
            _sdl.GetError(res);
        }

        private void LoadEntryPoints(IntPtr library)
        {
            Close = FuncLoader.LoadFunctionOrNull<d_sdl_hapticclose>(library, "SDL_HapticClose");
            EffectSupported = FuncLoader.LoadFunctionOrNull<d_sdl_hapticeffectsupported>(library, "SDL_HapticEffectSupported");
            IsHaptic = FuncLoader.LoadFunctionOrNull<d_sdl_joystickishaptic>(library, "SDL_JoystickIsHaptic");
            SDL_HapticNewEffect = FuncLoader.LoadFunctionOrNull<d_sdl_hapticneweffect>(library, "SDL_HapticNewEffect");
            Open = FuncLoader.LoadFunctionOrNull<d_sdl_hapticopen>(library, "SDL_HapticOpen");
            SDL_HapticOpenFromJoystick = FuncLoader.LoadFunctionOrNull<d_sdl_hapticopenfromjoystick>(library, "SDL_HapticOpenFromJoystick");
            SDL_HapticRumbleInit = FuncLoader.LoadFunctionOrNull<d_sdl_hapticrumbleinit>(library, "SDL_HapticRumbleInit");
            SDL_HapticRumblePlay = FuncLoader.LoadFunctionOrNull<d_sdl_hapticrumbleplay>(library, "SDL_HapticRumblePlay");
            SDL_HapticRumbleSupported = FuncLoader.LoadFunctionOrNull<d_sdl_hapticrumblesupported>(library, "SDL_HapticRumbleSupported");
            SDL_HapticRunEffect = FuncLoader.LoadFunctionOrNull<d_sdl_hapticruneffect>(library, "SDL_HapticRunEffect");
            SDL_HapticStopAll = FuncLoader.LoadFunctionOrNull<d_sdl_hapticstopall>(library, "SDL_HapticStopAll");
            SDL_HapticUpdateEffect = FuncLoader.LoadFunctionOrNull<d_sdl_hapticupdateeffect>(library, "SDL_HapticUpdateEffect");
        }
    }

    public class Drop
    {
        [StructLayout(LayoutKind.Sequential)]
        public unsafe struct Event
        {
            public uint TimeStamp;
            public IntPtr File;
            public uint WindowId;
        }
    }
}
