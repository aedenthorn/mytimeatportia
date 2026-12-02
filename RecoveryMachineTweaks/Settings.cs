using UnityModManagerNet;

namespace RecoveryMachineTweaks
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool alwaysInstantRecovery { get; set; } = false;
        public bool alwaysTakeFromContainers { get; set; } = true;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}