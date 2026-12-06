using UnityModManagerNet;
namespace ChangeClothes
{
    public class Settings : UnityModManager.ModSettings
    {
        public int[] npcHair = new int[]
        {
            10,20,30,80,70,60,50,40
        };
        public int[] npcClothes = new int[]
        {
            11,21,31,81,71,61,51,41
        };
        public int[] npcHeads = new int[]
        {
            14,26,33,83,73,63,53,43
        };
        public int playerClothes;
        public int playerHair;
        public int playerHead;
        public float playerHeadOffset = 0f;
        public float playerHairOffset = 0f;

        public bool EnablePlayerModelling { get; set; } = false;

        //public int PlayerHair { get; set; } = -1;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}