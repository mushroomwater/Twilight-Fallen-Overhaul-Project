using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace TTOP.Core.Tools
{
    [Injectable]
    public class Compatibility(
        ISptLogger<Compatibility> logger,
        ItemValidator itemValidator)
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

        public void ItemConflictDecide(List<string>? conflictingItemsToRemove, HashSet<MongoId>? conflictingItems)
        {
            if ((conflictingItemsToRemove == null) || conflictingItemsToRemove.Count == 0)
            {
                return;
            }
            
            if (conflictingItemsToRemove.Contains("ClearAll"))
            {
                ClearConflictingItems(conflictingItems);
                return;
            }

            List<MongoId> conflictingItemIds = new List<MongoId>();

            foreach (var entry in conflictingItemsToRemove)
            {
                if (itemValidator.IsValidItemId(entry))
                {
                    MongoId entryId = new MongoId(entry);
                    conflictingItemIds.Add(entryId);
                }
                else
                {
                    logger.Warning($"[WARNING] Unable to remove item: {entry} is not a valid item ID");
                }
            }

            RemoveConflictingItems(conflictingItems, conflictingItemIds);
        }

        public void ClearConflictingItems(HashSet<MongoId>? conflictingItems)
        {
            if (conflictingItems == null)
            {
                logger.Warning("[WARNING] Unable to clear conflicting items: conflictingItems is null");
                return;
            }

            conflictingItems.Clear();
        }

        public void RemoveConflictingItems(HashSet<MongoId>? conflictingItems, IEnumerable<MongoId>? itemsToRemove)
        {
            if (conflictingItems == null)
            {
                logger.Warning("[WARNING] Unable to remove conflicting items: conflictingItems is null");
                return;
            }

            if (itemsToRemove == null)
            {
                logger.Warning("[WARNING] Unable to remove conflicting items: itemsToRemove is null");
                return;
            }

            conflictingItems.ExceptWith(itemsToRemove);
        }
    }
}
