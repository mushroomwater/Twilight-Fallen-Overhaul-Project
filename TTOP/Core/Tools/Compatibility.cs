using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using TTOP.Core.Configs;

namespace TTOP.Core.Tools
{
    [Injectable]
    public class Compatibility
    {
        public void InheritSlotCompatibility(
            IEnumerable<Slot>? slots,
            MongoId source,
            MongoId custom)
        {
            if (slots == null)
            {
                return;
            }

            foreach (var slot in slots)
            {
                var filters = slot.Properties?.Filters;

                if (filters == null)
                {
                    continue;
                }

                foreach (var filter in filters)
                {
                    var compatibleAmmo = filter.Filter;

                    if (compatibleAmmo == null)
                    {
                        continue;
                    }

                    if (compatibleAmmo.Contains(source))
                    {
                        compatibleAmmo.Add(custom);
                    }
                }
            }
        }
    }
}
