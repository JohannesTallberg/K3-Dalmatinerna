using System;
using System.Collections.Generic;
using System.Text;

namespace Resurskollen
{
    public class Equipment
    {
        public int EquipentId { get; }
        public string EquipmentName { get; }
        public string ShortDiscription { get; }
        public string LongDiscription { get; }
        public bool IsAvalible { get; } 
        public string Size { get; }

        public Equipment(int equipentId, string equipmentName, string shortDiscription = "Kommer snart.", string longDiscription = "Beskrivning kommer snart.", bool isAvalible = true, string size = "Storlek saknas.")
        {
            EquipentId = equipentId;
            EquipmentName = equipmentName;
            ShortDiscription = shortDiscription;
            LongDiscription = longDiscription;
            IsAvalible = isAvalible;
            Size = size;
        }
    }
}
