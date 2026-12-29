// MonoGame - Copyright (C) The MonoGame Team
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System.Runtime.InteropServices;
using System;

namespace Microsoft.Xna.Platform.Utilities
{
    internal enum OS
    {
        Windows,
        Linux,
        MacOSX,
        Unknown
    }

    internal static class CurrentPlatform
    {
        private static bool _init = false;
        private static OS _os;

        [DllImport("libc")]
        static extern int uname(IntPtr buf);

        private static void Init()
        {
            if (_init)
                return;

            var pid = Environment.OSVersion.Platform;

            switch (pid)
            {
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                    _os = OS.Windows;
                    break;
                case PlatformID.MacOSX:
                    _os = OS.MacOSX;
                    break;
                case PlatformID.Unix:
                    _os = OS.MacOSX;

                    var buf = IntPtr.Zero;
                    
                    try
                    {
                        buf = Marshal.AllocHGlobal(8192);

                        if (uname(buf) == 0 && Marshal.PtrToStringAnsi(buf) == "Linux")
                            _os = OS.Linux;
                    }
                    catch
                    {
                    }
                    finally
                    {
                        if (buf != IntPtr.Zero)
                            Marshal.FreeHGlobal(buf);
                    }

                    break;
                default:
                    _os = OS.Unknown;
                    break;
            }

            _init = true;
        }

        public static OS OS
        {
            get
            {
                Init();
                return _os;
            }
        }

        public static string Rid
        {
            get
            {
                switch (CurrentPlatform.OS)
                {
                    case OS.Windows:
                        {
#if NETSTANDARD2_0 || NET8_0_OR_GREATER
                            switch (RuntimeInformation.ProcessArchitecture)
                            {
                                case Architecture.Arm64:
                                    return "win-arm64";
                                case Architecture.Arm:
                                    return "win-arm";
                                case Architecture.X64:
                                    return "win-x64";
                                case Architecture.X86:
                                    return "win-x86";
                            }
#endif
                            if (Environment.Is64BitProcess)
                                return "win-x64";
                            else
                                return "win-x86";
                        }

                    case OS.Linux:
                        {
#if NETSTANDARD2_0 || NET8_0_OR_GREATER
                            switch (RuntimeInformation.ProcessArchitecture)
                            {
                                case Architecture.Arm64:
                                    return "linux-arm64";
                                case Architecture.Arm:
                                    return "linux-arm";
                                case Architecture.X64:
                                    return "linux-x64";
                                case Architecture.X86:
                                    return "linux-x86";
                            }
#endif
                            if (Environment.Is64BitProcess)
                                return "linux-x64";
                            else
                                return "linux-x86";
                        }

                    case OS.MacOSX:
                        {
                            return "osx";
                        }
                }

                throw new NotSupportedException("Unsupported OS");
            }
        }
    }
}

