using UnityEngine;

namespace DrillFragn.World
{
    public enum TileType
    {
        Empty = 0,
        Solid = 1,
        Ladder = 2,
        Support = 3,
        // Resources
        Ore = 10,
        Crystal = 11,
        Uranium = 12
    }

    public enum GasType
    {
        None = 0,
        Oxygen = 1,
        Haze = 2,
        Steam = 3
    }

    [System.Serializable]
    public struct TileData
    {
        public TileType type;
        public GasType gasType;
        public byte gasAmount;   // 0-255 pressure
        public short temperature; // -273 to +X
        public byte lightLevel;   // 0-255

        // Constructor
        public TileData(TileType t)
        {
            type = t;
            gasType = GasType.None;
            gasAmount = 0;
            temperature = 20; // 20C default
            lightLevel = 100;
        }
    }
}
