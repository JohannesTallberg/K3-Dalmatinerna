using System;
using System.Collections.Generic;
using System.Text;

namespace Resurskollen
{
    public class Equipment
    {
        public int EquipmentId { get; }
        public string EquipmentName { get; }
        public string ShortDescription { get; }
        public string LongDescription { get; }
        public bool IsAvalible { get; } 
        public string Size { get; }
        public string Category {get; }

        public Equipment(
        int equipmentId,
        string equipmentName, 
        string category = "Okategoriserad", 
        string shortDescription = "Kommer snart.", 
        string longDescription = "Beskrivning kommer snart.", 
        bool isAvalible = true, 
        string size = "Storlek saknas.")
       
        {
            EquipmentId = equipmentId;
            EquipmentName = equipmentName;
            ShortDescription = shortDescription;
            LongDescription = longDescription;
            IsAvalible = isAvalible;
            Size = size;
            Category = category;
        }
    }
}
