using UnityModManagerNet;

namespace FuelCapacity
{
    public class Settings : UnityModManager.ModSettings
    {
        public float CapacityMultiplier { get; set; } = 2;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}