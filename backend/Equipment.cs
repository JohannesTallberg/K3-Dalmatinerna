using System;
using System.Collections.Generic;
using System.Text;

namespace Resurskollen
{
    public class Equipment
    {
        public int EquipentId { get; }
        public string EquipmentName { get; }
        public string ShortDescription { get; }
        public string LongDescription { get; }
        public bool IsAvalible { get; } 
        public string Size { get; }

        public Equipment(int equipentId, string equipmentName, string shortDescription = "Kommer snart.", string longDescription = "Beskrivning kommer snart.", bool isAvalible = true, string size = "Storlek saknas.")
        {
            EquipentId = equipentId;
            EquipmentName = equipmentName;
            ShortDescription = shortDescription;
            LongDescription = longDescription;
            IsAvalible = isAvalible;
            Size = size;
        }
    }
}
