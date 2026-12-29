// MonoGame - Copyright (C) The MonoGame Team
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System.Runtime.InteropServices;
using System;

namespace Microsoft.Xna.Platform.Utilities
{
    internal enum OS
    {
        Windows = 0x0001,
        Linux   = 0x0002,
        MacOSX  = 0x0004,

        Unknown = 0x4000_0000,
    }

    internal static class CurrentPlatform
    {
        private static OS _os = default(OS);

        [DllImport("libc")]
        static extern int uname(IntPtr buf);

        private static OS InitializeOS()
        {
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.Win32NT:
                case PlatformID.Win32S:
                case PlatformID.Win32Windows:
                case PlatformID.WinCE:
                    return OS.Windows;

                case PlatformID.MacOSX:
                    return OS.MacOSX;

                case PlatformID.Unix:
                    {
                        OS os = OS.MacOSX;

                        IntPtr buffer = IntPtr.Zero;
                        try
                        {
                            buffer = Marshal.AllocHGlobal(8192);

                            if (uname(buffer) == 0 && Marshal.PtrToStringAnsi(buffer) == "Linux")
                                os = OS.Linux;
                        }
                        catch
                        {
                            /* ignore error */
                        }
                        finally
                        {
                            if (buffer != IntPtr.Zero)
                                Marshal.FreeHGlobal(buffer);
                        }

                        return os;
                    }

                default:
                    return OS.Unknown;
            }
        }

        public static OS OS
        {
            get
            {
                if (_os == default(OS))
                    _os = InitializeOS();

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

