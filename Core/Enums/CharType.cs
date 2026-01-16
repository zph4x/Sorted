using System;

namespace Sorted.Core.Enums
{
    [Flags]
    public enum ECharType : int
    {
        Elesis = 1 << 0,   // 1
        Lire = 1 << 1,     // 2
        Arme = 1 << 2,     // 4
        Lass = 1 << 3,     // 8
        Ryan = 1 << 4,     // 16
        Ronan = 1 << 5,    // 32
        Amy = 1 << 6,      // 64
        Jin = 1 << 7,      // 128
        Sieghart = 1 << 8, // 256
        Mari = 1 << 9,     // 512
        Dio = 1 << 10,     // 1024
        Zero = 1 << 11,    // 2048
        Ley = 1 << 12,     // 4096
        Rufus = 1 << 13,   // 8192
        Rin = 1 << 14,     // 16384
        Asin = 1 << 15,    // 32768
        Lime = 1 << 16,    // 65536
        Edel = 1 << 17,    // 131072
        Veigas = 1 << 18,  // 262144
        Uno = 1 << 19,     // 524288
        
        All = 1048575      // SUM(2^0 to 2^19)
    }
}
