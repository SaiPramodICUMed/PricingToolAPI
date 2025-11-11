using System.Reflection;

namespace PricingTool.API.Models
{
    public class BaseModel<T>
    {
        public BaseModel()
        {
        }

        /// <summary>
        /// Copy constructor
        /// </summary>
        /// <param name="sourceObject">The source object of T type</param>
        public BaseModel(T sourceObject)
        {
            if (sourceObject != null)
            {
                // get all the fields in the source class
                FieldInfo[] fieldsOfSourceClass = sourceObject.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                // get all the fields in the current class
                FieldInfo[] fieldsOfCurrentClass = this.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                FieldInfo[] fieldsOfCurrentClassBaseClass = this.GetType().BaseType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

                // iterate through fields of the source class
                foreach (FieldInfo fi in fieldsOfSourceClass)
                {

                    // find FieldInfo object in current class corresponding to FieldInfo object from source class by field name 
                    FieldInfo correspondingFieldInCurrentClass = getFieldInfoByName(fieldsOfCurrentClass, fi.Name);

                    // if found appropriate field copy the field value from
                    if (correspondingFieldInCurrentClass != null)
                    {
                        try
                        {   // copy the value from source object to current object for each field from source class
                            // if there is type inconsistancy between source and current classes on the same field name
                            // try to convert from source field type to current class field type.    



                            Type t = Nullable.GetUnderlyingType(correspondingFieldInCurrentClass.FieldType) ?? correspondingFieldInCurrentClass.FieldType;

                            object safeValue = fi.GetValue(sourceObject) == null ? null : Convert.ChangeType(fi.GetValue(sourceObject), t);

                            correspondingFieldInCurrentClass.SetValue(this, safeValue);




                            //correspondingFieldInCurrentClass.SetValue(this, Convert.ChangeType(fi.GetValue(sourceObject), correspondingFieldInCurrentClass.FieldType));
                        }
                        catch (Exception)
                        {
                            //Either can not set the value or there is conversion problem. Do nothing!
                        }
                    }
                    else
                    {
                        // find FieldInfo object in current class's base class corresponding to FieldInfo object from source class by field name 
                        FieldInfo correspondingFieldInCurrentClassBaseClass = getFieldInfoByName(fieldsOfCurrentClassBaseClass, fi.Name);

                        if (correspondingFieldInCurrentClassBaseClass != null)
                        {
                            try
                            {   // copy the value from source object to current object for each field from source class
                                // if there is type inconsistancy between source and current classes on the same field name
                                // try to convert from source field type to current class field type.  

                                Type t = Nullable.GetUnderlyingType(correspondingFieldInCurrentClassBaseClass.FieldType) ?? correspondingFieldInCurrentClassBaseClass.FieldType;

                                object safeValue = fi.GetValue(sourceObject) == null ? null : Convert.ChangeType(fi.GetValue(sourceObject), t);

                                correspondingFieldInCurrentClassBaseClass.SetValue(this, safeValue);


                                // correspondingFieldInCurrentClassBaseClass.SetValue(this, Convert.ChangeType(fi.GetValue(sourceObject), correspondingFieldInCurrentClassBaseClass.FieldType));
                            }
                            catch (Exception)
                            {
                                //Either can not set the value or there is conversion problem. Do nothing!
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Finds FieldInfo object from given FieldInfo[] array by field name
        /// </summary>
        /// <param name="fields">array of FieldInfo objects</param>
        /// <param name="name">the name of the field we want to find</param>
        /// <returns>FieldInfo object from FieldInfo[] by given name. Null if not found</returns>
        private FieldInfo getFieldInfoByName(FieldInfo[] fields, string name)
        {
            // iterate through the FieldInfo[] array
            foreach (FieldInfo fi in fields)
            {
                if (fi.Name.Equals(name))
                {
                    // found the FieldInfo object by given name
                    return fi;
                }
            }
            //not found the FieldInfo object by given name
            return null;
        }


    }
}
