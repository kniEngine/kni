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
    public class Display
    {
        private Sdl _sdl;

        [DebuggerDisplay("{Width}x{Height} @{RefreshRate}Hz, Format:{Format}")]
        [StructLayout(LayoutKind.Sequential)]
        public struct Mode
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

            mode = (Mode)Marshal.PtrToStructure(pointer, typeof(Mode));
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
            mode = (Mode)Marshal.PtrToStructure(modePtr, typeof(Mode));
            _sdl.SDL_Free(modes);
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate bool d_sdl_getclosestdisplaymode(uint displayId, ref Mode mode, out Mode closest);
        private d_sdl_getclosestdisplaymode SDL_GetClosestDisplayMode;

        public void GetClosestDisplayMode(int displayIndex, Mode mode, out Mode closest)
        {
            Mode sdl3Mode = (mode);
            Mode sdl3Closest;

            bool res = SDL_GetClosestDisplayMode(GetDisplayIdByIndex(displayIndex), ref sdl3Mode, out sdl3Closest);
            if (!res)
                _sdl.GetError(-1);

            closest = sdl3Closest;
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

        internal bool TryFindDisplay(int x, int y, out int displayIndex)
        {
            int displayCount = this.GetNumVideoDisplays();
            for (int i = 0; i < displayCount; i++)
            {
                this.GetBounds(i, out Sdl.Rectangle displayBounds);

                if (x >= displayBounds.X && x < displayBounds.X + displayBounds.Width
                &&  y >= displayBounds.Y && y < displayBounds.Y + displayBounds.Height)
                {
                    displayIndex = i;
                    return true;
                }
            }

            displayIndex = -1;
            return false;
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
}
