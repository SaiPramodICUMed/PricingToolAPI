namespace PricingTool.API.Models.Util
{
    public class StringIdName : BaseModel<StringIdName>
    {
        public StringIdName()
        {

        }

        public StringIdName(StringIdName stridname)
            : base(stridname)
        {

        }

        public String Id { get; set; }
        public string Name { get; set; }
    }
}
