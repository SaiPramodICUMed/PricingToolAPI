using System.Linq.Expressions;
using System.Reflection;

namespace PricingTool.API.Models.Util.Database
{
    public class TableTypePropertiesList : List<PropertyInfo>
    {

    }

    public class TableTypePropertiesList<TModel> : TableTypePropertiesList
    {
        private readonly Type type = typeof(TModel);

        public void Add<TValue>(Expression<Func<TModel, TValue>> property)
        {
            this.Add(((MemberExpression)property.Body).Member as PropertyInfo);
        }
    }
}
