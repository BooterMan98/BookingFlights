using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AirportBookingApp.Domain;
class ModelConstraintsVisualizer
{
  public static void GetPropertyConstraints(Type modelType)
  {
   foreach (var property in modelType.GetProperties())
    {
      var validationAttributes = property.GetCustomAttributes<ValidationAttribute>();
      if (!validationAttributes.Any())
        continue;

      Console.WriteLine($"Property: {property.Name}, Attributes:");
      Console.WriteLine($"Type: {GetTypeDescription(property.PropertyType)}");

      foreach (var attribute in validationAttributes)
      {
        Console.WriteLine(GetAttributeDescription(attribute));
      }
      Console.WriteLine("---");
    }
    Console.WriteLine("---------");
  }

  private static string GetAttributeDescription(ValidationAttribute attribute)
  {
    switch (attribute) 
    {
      case RequiredAttribute:
        return("Required");
      case StringLengthAttribute attr:
        return($"String Length - Min: {attr.MinimumLength}, Max: {attr.MaximumLength}");
      case RangeAttribute attr when attr.OperandType == typeof(DateTime):
        return ($"(DateTime) Range - Min: {attr.Minimum}, Max: {attr.Maximum}");
      case RangeAttribute attr when attr.OperandType == typeof(string):
        return ($"(String) Range - Min: {attr.Minimum}, Max: {attr.Maximum}");
      case EnumDataTypeAttribute attr:
        var posibleValues = string.Join(", ", Enum.GetNames(attr.EnumType));
        return($"Posible values: {posibleValues}");
      case DataTypeAttribute attr:
        return($"Data Type: {attr.DataType}");
      default:
        return "";
      }

  }

  private static string GetTypeDescription(Type type)
  {
    switch (type.Name)
    {
      case "String":
        return "Free Text";
      case "Decimal":
        return "Decimal number";
      case "DateTime":
        return "Date and Time";
      case "Int32":
        return "Integer number";
      case "FlightClass":
        return "Flight class tiers";
      case "Dictionary`2":
        var generics = type.GetGenericArguments();
        return $"Key-Value Pairs of {GetTypeDescription(generics[0])} and {GetTypeDescription(generics[1])}";
      default:
        return type.Name;
    }
  } 

}