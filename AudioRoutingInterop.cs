using System;
using System.Runtime.InteropServices;

namespace AudioRouterApp
{
    // The COM interfaces used by Windows 10 (1803+) for App Volume and Device Preferences.
    // Based on the reverse-engineered `IAudioPolicyConfigFactory` and `IAudioPolicyConfig.

    public enum EDataFlow
    {
        eRender = 0,
        eCapture = 1,
        eAll = 2,
    }

    public enum ERole
    {
        eConsole = 0,
        eMultimedia = 1,
        eCommunications = 2,
    }

    [ComImport]
    [Guid("7B9C74E4-3A03-4B9F-AC82-629F01A18F58")]
    internal class AudioPolicyConfigClient
    {
    }

    [ComImport]
    [Guid("B28EA419-EFBA-4329-9D19-F28268F42145")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioPolicyConfigFactory
    {
        [PreserveSig]
        int __stdcall1();
        
        [PreserveSig]
        int __stdcall2();
        
        [PreserveSig]
        int __stdcall3();
        
        [PreserveSig]
        int __stdcall4();
        
        [PreserveSig]
        int __stdcall5();
        
        [PreserveSig]
        int __stdcall6();
        
        [PreserveSig]
        int __stdcall7();
        
        [PreserveSig]
        int __stdcall8();

        [PreserveSig]
        int __stdcall9();

        [PreserveSig]
        int __stdcall10();

        [PreserveSig]
        int SetPersistedDefaultAudioEndpoint(
            uint processId,
            EDataFlow flow,
            ERole role,
            [MarshalAs(UnmanagedType.HString)] string deviceId);

        [PreserveSig]
        int GetPersistedDefaultAudioEndpoint(
            uint processId,
            EDataFlow flow,
            ERole role,
            [Out, MarshalAs(UnmanagedType.HString)] out string deviceId);

        [PreserveSig]
        int ClearAllPersistedApplicationDefaultEndpoints();
    }

    public static class AudioRouter
    {
        private static readonly Guid[] CLSIDs = new Guid[]
        {
            new Guid("8F9FB2AA-1C0B-4D54-B6BB-B2F2A10CE03C"), // Newer Windows 11
            new Guid("7B9C74E4-3A03-4B9F-AC82-629F01A18F58"), // Windows 11
            new Guid("2A59116D-6C4F-45E0-A74F-707E3FCEE142")  // Windows 10
        };

        public static void SetApplicationAudioEndpoint(uint processId, string deviceId)
        {
            IAudioPolicyConfigFactory factory = null;
            
            foreach (var clsid in CLSIDs)
            {
                Type type = Type.GetTypeFromCLSID(clsid, false);
                if (type != null)
                {
                    try 
                    {
                        var instance = Activator.CreateInstance(type);
                        if (instance is IAudioPolicyConfigFactory f)
                        {
                            factory = f;
                            break;
                        }
                    }
                    catch 
                    { 
                        // Try next CLSID
                    }
                }
            }

            if (factory == null)
            {
                Console.WriteLine("Error: Could not find or activate a registered IAudioPolicyConfigFactory CLSID on this OS.");
                return;
            }

            // Set for both Multimedia and Console roles to be robust
            int hr1 = factory.SetPersistedDefaultAudioEndpoint(processId, EDataFlow.eRender, ERole.eMultimedia, deviceId);
            int hr2 = factory.SetPersistedDefaultAudioEndpoint(processId, EDataFlow.eRender, ERole.eConsole, deviceId);

            if (hr1 != 0 && hr2 != 0)
            {
                Console.WriteLine($"Warning: Failed to set audio endpoint for PID {processId}. HRESULT: {hr1:X}");
            }
            else
            {
                Console.WriteLine($"Successfully routed PID {processId} to device: {deviceId}");
            }
        }
    }
}
