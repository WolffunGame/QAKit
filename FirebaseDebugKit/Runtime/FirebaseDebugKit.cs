using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace QA.FirebaseDebugKit
{
    /// <summary>
    /// Turns Firebase debug logging on in iOS QA builds before Firebase starts, so the Analytics events reach the
    /// device log ("Logging event: origin, name, params: ...") and Testing Tools Box can read them.
    /// Android needs nothing: the tool sets <c>debug.firebase.analytics.app</c> through adb.
    /// </summary>
    public static class FirebaseDebugKit
    {
        public const string LogTag = "FirebaseDebugKit";

        /// <summary>The user defaults the <c>-FIRDebugEnabled</c> launch argument is believed to set (Unverified).</summary>
        public static IReadOnlyList<string> DebugModeKeys { get; } = new[]
        {
            "/google/firebase/debug_mode",
            "/google/measurement/debug_mode",
        };

        /// <summary>True once the debug-mode keys were written in this run.</summary>
        public static bool IsOn { get; private set; }

        // SubsystemRegistration is the earliest hook Unity offers: it runs before any scene object, so before the
        // game's own FirebaseApp.CheckAndFixDependenciesAsync / FirebaseApp.Create.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void SwitchOnBeforeFirebase()
        {
#if UNITY_IOS && !UNITY_EDITOR
            string reason = SwitchReason();
            if (reason == null)
            {
                // An earlier QA build on this device may have left the keys on; clear them so "off" is true.
                foreach (string key in DebugModeKeys) FirebaseDebugKit_RemoveUserDefault(key);
                Log("off: not a development build and QAKIT_FORCE_ON is not defined; debug-mode keys cleared");
                return;
            }

            foreach (string key in DebugModeKeys) FirebaseDebugKit_SetUserDefaultTrue(key);
            IsOn = true;
            Log($"on reason={reason} keys={string.Join(",", DebugModeKeys)}");
#endif
        }

        /// <summary>Why the kit switches on in this build, or null when it stays off.</summary>
        private static string SwitchReason()
        {
#if QAKIT_FORCE_ON
            return "force_on";   // QA build that is not a development build (TestFlight); never define on store builds
#elif DEVELOPMENT_BUILD
            return "development_build";
#else
            return null;
#endif
        }

        private static void Log(string message)
        {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "[{0}] {1}", LogTag, message);
        }

#if UNITY_IOS && !UNITY_EDITOR
        // Runtime/Plugins/iOS/FirebaseDebugKit.mm
        [DllImport("__Internal")]
        private static extern void FirebaseDebugKit_SetUserDefaultTrue(string key);

        [DllImport("__Internal")]
        private static extern void FirebaseDebugKit_RemoveUserDefault(string key);
#endif
    }
}
