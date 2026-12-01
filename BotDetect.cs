using System.Linq;
using MelonLoader;
using UnityEngine;
using Il2CppCharacterCustomization;

[assembly: MelonInfo(typeof(BotDetect.Mod), "BotDetect", "0.1.0", "you")]

namespace BotDetect
{
    // Step 1 of the case bot. It does NOT roll cases yet.
    // Set TargetId to the cosmetic's item ID.
    // F4 = check if the target is unlocked now (and log it).
    // F6 = write the case-screen function names to the log, so the roll loop can be built from them.
    public class Mod : MelonMod
    {
        public const int TargetId = 0; // <- put your cosmetic's ID here

        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("BotDetect loaded. Target ID = " + TargetId + ". F4 checks it, F6 dumps case functions.");
        }

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.F4)) CheckTarget();
            if (Input.GetKeyDown(KeyCode.F6)) DumpFunctions();
        }

        private void CheckTarget()
        {
            try
            {
                var save = CustomizationSave.Load();
                bool unlocked = save.IsItemUnlocked(TargetId);
                LoggerInstance.Msg("Target " + TargetId + " unlocked: " + unlocked);
            }
            catch (System.Exception e)
            {
                LoggerInstance.Error("Check failed: " + e.Message);
            }
        }

        // Writes the names of methods on the case-related classes to the log.
        private void DumpFunctions()
        {
            string[] names = { "NoticeboardUIController", "CustomCaseItemUnlock", "Contract", "LobbyManager" };
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var t in SafeTypes(asm))
                {
                    if (!names.Contains(t.Name)) continue;
                    foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public |
                                                   System.Reflection.BindingFlags.NonPublic |
                                                   System.Reflection.BindingFlags.Instance |
                                                   System.Reflection.BindingFlags.Static |
                                                   System.Reflection.BindingFlags.DeclaredOnly))
                    {
                        LoggerInstance.Msg("FN " + t.FullName + "::" + m.Name);
                    }
                }
            }
            LoggerInstance.Msg("Function dump done.");
        }

        private static System.Type[] SafeTypes(System.Reflection.Assembly asm)
        {
            try { return asm.GetTypes(); }
            catch { return new System.Type[0]; }
        }
    }
}
