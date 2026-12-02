using UnityModManagerNet;

namespace DjangoMod
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool infiniteRecipes { get; set; } = false;
        public bool onlyUnlearned { get; set; } = true;
        public bool showRecipeNames { get; set; } = true;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}