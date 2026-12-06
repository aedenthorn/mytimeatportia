using System.Collections.Generic;

namespace ChangeClothes
{
    internal class ClothesChanger
    {

        public ClothesChanger(string displayName, string name, int id, List<int> ordinary, List<int> dlc1, List<int> dlc2)
        {
            this.displayName = displayName;
            this.name = name;
            this.id = id;
            this.ordinary = ordinary;
            this.dlc1 = dlc1;
            this.dlc2 = dlc2;
        }
        public string displayName { get; }
        public string name { get; }
        public int id { get; }
        public List<int> ordinary { get; }
        public List<int> dlc1 { get; }
        public List<int> dlc2 { get; }
    }
}