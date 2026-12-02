using UnityModManagerNet;

namespace GiftLimits
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool InfinteGifts { get; set; } = true;
        public int DailyGifts { get; set; } = 2;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}