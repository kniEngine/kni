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
}
