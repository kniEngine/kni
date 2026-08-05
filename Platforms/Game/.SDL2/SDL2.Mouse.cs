// MonoGame - Copyright (C) The MonoGame Team
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

// Copyright (C)2026 Nick Kastellanos

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Platform.Utilities;

internal partial class Sdl
{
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
}
