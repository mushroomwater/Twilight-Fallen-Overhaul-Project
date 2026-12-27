using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace TFOP.Tools.Items
{
    [Injectable]
    public class ItemPropertyTools
    {
        public void ApplyAmmoProperties(ItemDefinition item, TemplateItemProperties itemOverrideProperties)
        {
            if (item.Damage.HasValue)
            {
                itemOverrideProperties.Damage = item.Damage.Value;
            }

            if (!string.IsNullOrWhiteSpace(item.Caliber))
            {
                itemOverrideProperties.Caliber = item.Caliber;
            }
        }

        public string? FormatDescription(List<string>? description)
        {
            if (description == null)
            {
                return null;
            }

            string formattedDescription = string.Join("\n", description);
            
            return formattedDescription;
        }
    }
}
