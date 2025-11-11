namespace PricingTool.API.Models.Util.Database
{
    public interface ITableType
    {
        string GetTableTypeName();
        TableTypePropertiesList GetTableTypeProperties();
    }
}
