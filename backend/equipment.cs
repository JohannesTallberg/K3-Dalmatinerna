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

        public Equipment(int equipentId, string equipmentName, string shortDiscription, string longDiscription)
        {
            EquipentId = equipentId;
            EquipmentName = equipmentName;
            ShortDiscription = shortDiscription;
            LongDiscription = longDiscription;
        }
    }
}
