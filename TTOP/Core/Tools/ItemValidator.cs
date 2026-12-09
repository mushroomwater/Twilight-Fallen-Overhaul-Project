using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

using System.Text.RegularExpressions;
using System.Diagnostics.CodeAnalysis;

namespace TTOP.Core.Tools
{
    [Injectable]
    public class ItemValidator (
        TemplateTable templateTable
        )
    {
        public bool IsValidItemId([NotNullWhen(true)] string? itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return Regex.IsMatch(itemId, @"\A[0-9a-fA-F]{24}\z");
        }

        public bool TryGetItem(string? itemId, out TemplateItem? item)
        {
            item = null;

            if (!IsValidItemId(itemId))
            {
                return false;
            }

            MongoId mongoId = new MongoId(itemId);

            return templateTable.Items.TryGetValue(mongoId, out item);
        }

        public bool TryGetItemOfCategory(
            string? itemId,
            MongoId categoryId,
            [NotNullWhen(true)] out TemplateItem? item)
        {
            if (!TryGetItem(itemId, out item) || item == null)
            {
                return false;
            }

            if (item.Parent != categoryId)
            {
                item = null;
                return false;
            }

            return true;
        }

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

        public bool IsValidPricing(
            double? handbookPrice,
            double? fleaPrice,
            string? handbookParentId)
        {
            if (handbookPrice  == null || 
                fleaPrice == null ||
                handbookPrice <= 0 ||
                fleaPrice <= 0 ||
                string.IsNullOrWhiteSpace(handbookParentId))
            {
                return false;
            }
            return true;
        }
    }
}
