using System.Runtime.InteropServices;

namespace BellTower.Tray;

internal readonly record struct EndpointVolume(float Master, bool Muted);

/// <summary>Reads the default render endpoint's master volume and mute, and sets this process's own audio session volume. Never changes the endpoint.</summary>
internal static class WindowsVolume
{
    private const int ClsctxAll = 23;
    private const int RenderDataFlow = 0;
    private const int ConsoleRole = 0;
    private static readonly Guid ClsidMmDeviceEnumerator = new("BCDE0395-E52F-467C-8E3D-C4579291692E");
    private static readonly Guid IidAudioEndpointVolume = new("5CDF2C82-841E-4546-9722-0CF74078229A");
    private static readonly Guid IidAudioSessionManager = new("BFA971F1-4D5E-40BB-935E-967039BFBEE4");

    /// <summary>Reads the endpoint; any failure other than process-fatal ones is contained and returned as a short sanitized reason.</summary>
    public static bool TryReadEndpoint(out EndpointVolume volume, out string reason)
    {
        try
        {
            volume = ReadEndpoint();
            reason = "";
            return true;
        }
        catch (Exception e) when (e is not (OutOfMemoryException or StackOverflowException))
        {
            volume = default;
            reason = Describe(e);
            return false;
        }
    }

    /// <summary>Sets the session volume; any failure other than process-fatal ones is contained and returned as a short sanitized reason.</summary>
    public static bool TrySetSessionVolume(float level, out string reason)
    {
        try
        {
            SetSessionVolume(level);
            reason = "";
            return true;
        }
        catch (Exception e) when (e is not (OutOfMemoryException or StackOverflowException))
        {
            reason = Describe(e);
            return false;
        }
    }

    private static string Describe(Exception e) => e.GetType().Name + " 0x" + e.HResult.ToString("X8");

    private static EndpointVolume ReadEndpoint()
    {
        object? enumerator = null;
        object? endpointVolume = null;
        IMMDevice? device = null;
        try
        {
            enumerator = Activator.CreateInstance(Type.GetTypeFromCLSID(ClsidMmDeviceEnumerator, throwOnError: true)!)!;
            Marshal.ThrowExceptionForHR(((IMMDeviceEnumerator)enumerator).GetDefaultAudioEndpoint(RenderDataFlow, ConsoleRole, out device));
            var iid = IidAudioEndpointVolume;
            Marshal.ThrowExceptionForHR(device.Activate(ref iid, ClsctxAll, IntPtr.Zero, out endpointVolume));
            var volume = (IAudioEndpointVolume)endpointVolume;
            Marshal.ThrowExceptionForHR(volume.GetMasterVolumeLevelScalar(out var master));
            Marshal.ThrowExceptionForHR(volume.GetMute(out var muted));
            return new(master, muted);
        }
        finally
        {
            Release(endpointVolume);
            Release(device);
            Release(enumerator);
        }
    }

    /// <summary>Sets this process's default session volume on the current default render endpoint.</summary>
    private static void SetSessionVolume(float level)
    {
        object? enumerator = null;
        object? manager = null;
        IMMDevice? device = null;
        ISimpleAudioVolume? session = null;
        try
        {
            enumerator = Activator.CreateInstance(Type.GetTypeFromCLSID(ClsidMmDeviceEnumerator, throwOnError: true)!)!;
            Marshal.ThrowExceptionForHR(((IMMDeviceEnumerator)enumerator).GetDefaultAudioEndpoint(RenderDataFlow, ConsoleRole, out device));
            var iid = IidAudioSessionManager;
            Marshal.ThrowExceptionForHR(device.Activate(ref iid, ClsctxAll, IntPtr.Zero, out manager));
            Marshal.ThrowExceptionForHR(((IAudioSessionManager)manager).GetSimpleAudioVolume(IntPtr.Zero, 0, out session));
            var context = Guid.Empty;
            Marshal.ThrowExceptionForHR(session.SetMasterVolume(Math.Clamp(level, 0f, 1f), ref context));
        }
        finally
        {
            Release(session);
            Release(manager);
            Release(device);
            Release(enumerator);
        }
    }

    private static void Release(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.ReleaseComObject(value);
        }
    }

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        [PreserveSig] int EnumAudioEndpoints(int dataFlow, uint stateMask, out IntPtr devices);
        [PreserveSig] int GetDefaultAudioEndpoint(int dataFlow, int role, out IMMDevice endpoint);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        [PreserveSig] int Activate(ref Guid iid, int classContext, IntPtr activationParameters, [MarshalAs(UnmanagedType.Interface)] out object activatedInterface);
    }

    [ComImport]
    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioEndpointVolume
    {
        [PreserveSig] int RegisterControlChangeNotify(IntPtr notify);
        [PreserveSig] int UnregisterControlChangeNotify(IntPtr notify);
        [PreserveSig] int GetChannelCount(out uint count);
        [PreserveSig] int SetMasterVolumeLevel(float level, ref Guid context);
        [PreserveSig] int SetMasterVolumeLevelScalar(float level, ref Guid context);
        [PreserveSig] int GetMasterVolumeLevel(out float level);
        [PreserveSig] int GetMasterVolumeLevelScalar(out float level);
        [PreserveSig] int SetChannelVolumeLevel(uint channel, float level, ref Guid context);
        [PreserveSig] int SetChannelVolumeLevelScalar(uint channel, float level, ref Guid context);
        [PreserveSig] int GetChannelVolumeLevel(uint channel, out float level);
        [PreserveSig] int GetChannelVolumeLevelScalar(uint channel, out float level);
        [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool muted, ref Guid context);
        [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool muted);
    }

    [ComImport]
    [Guid("BFA971F1-4D5E-40BB-935E-967039BFBEE4")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionManager
    {
        [PreserveSig] int GetAudioSessionControl(IntPtr sessionGuid, uint flags, out IntPtr control);
        [PreserveSig] int GetSimpleAudioVolume(IntPtr sessionGuid, uint flags, out ISimpleAudioVolume volume);
    }

    [ComImport]
    [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISimpleAudioVolume
    {
        [PreserveSig] int SetMasterVolume(float level, ref Guid context);
        [PreserveSig] int GetMasterVolume(out float level);
        [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)] bool muted, ref Guid context);
        [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)] out bool muted);
    }
}
