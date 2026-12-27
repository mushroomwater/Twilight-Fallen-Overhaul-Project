using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;

using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace TFOP.Tools.Items
{
    [Injectable]
    public class ItemValidator(
        ISptLogger<ItemValidator> logger,
        ItemHelper itemHelper,
        TemplateTable templateTable)
    {
        public bool IsValidId([NotNullWhen(true)] string? itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                logger.Error($"Item Id: {itemId} is null or whitespace!");
                return false;
            }

            return Regex.IsMatch(itemId, @"\A[0-9a-fA-F]{24}\z");
        }

        // Checks if itemId is vailid if so than it outputs a item using that itemId.
        public bool TryGetItem(string? itemId, [NotNullWhen(true)] out TemplateItem? item)
        {
            item = null;

            if (!IsValidId(itemId))
            {
                logger.Error($"[ERROR] Method TryGetItem was given a null or white space id!");
                return false;
            }

            MongoId mongoId = new MongoId(itemId);

            return templateTable.Items.TryGetValue(mongoId, out item);
        }

        // Checks to see if the clone item baseclass matches the item baseclass we are trying to make.
        public bool TryGetItemOfCategory(string itemId, string? itemClass, [NotNullWhen(true)] out TemplateItem? item)
        {
            if (!TryGetItem(itemId, out item) || item == null)
            {
                logger.Error($"[ERROR] Id:{itemId} item base does not match naming pattern!");
                return false;
            }

            string? itemBaseClass = itemHelper.BaseClassDecider(itemClass);

            if (itemBaseClass == null)
            {
                item = null;
                logger.Error($"[ERROR] Id:{itemId} does not have a base class! Item Class:{itemBaseClass}");
                return false;
            }

            if (item.Parent != itemBaseClass)
            {
                item = null;
                logger.Error($"[ERROR] Id:{itemId} item base does not match item parent Id!");
                return false;
            }

            return true;
        }

        // Checks to see if name, shortname, and description is whitespace or null.
        public bool IsValidLocale(
            string? name,
            string? shortName,
            string? description)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(shortName) || string.IsNullOrWhiteSpace(description))
            {
                return false;
            }

            return true;
        }

        // Checks to see if the item data is null and checks Id with IsValidId.
        public bool IsValidItemData([NotNullWhen(true)] ItemDefinition? item, string itemId)
        {
            string action = "Read";

            if (item == null)
            {
                logger.Error($"[ERROR] Could not {action} item, Id:{itemId} entry returned null!");
                return false;
            }

            bool isOveride = item.isOverride;

            if (isOveride)
            {
                action = "edit";
            }
            else
            {
                action = "create";
            }
            
            if (!IsValidId(itemId))
            {
                logger.Error($"[ERROR] Could not {action} item, Id:{itemId} itemId does not match naming pattern!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(item.BaseClass))
            {
                logger.Error($"[ERROR] Could not {action} item, Id:{itemId} item baseclass is white space or null!");
                return false;
            }

            return true;
        }
    }

    [Injectable]
    public class ItemHelper
    {
        // Produces the correct Mongo Id for the baseclass being targeted.
        public MongoId? BaseClassDecider(string? itemClass)
        {
            if (itemClass == "AMMO")
            {
                return BaseClasses.AMMO;
            }

            if (itemClass == "BARREL")
            {
                return BaseClasses.BARREL;
            }

            return null;
        }
    }
}
