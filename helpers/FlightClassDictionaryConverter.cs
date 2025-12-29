
using System.Collections;
using System.Numerics;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using AirportBookingApp.Domain;

namespace AirportBookingApp.Persistence;

/// <summary> 
/// Converter to and from strings for dicts that have FlightClass type as key and an INumber as value.  
/// </summary>
public class FlightClassDictionaryConverter<TValue> : IDictionaryGenericConverter where TValue : INumber<TValue>
{
	public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
	{
		var keyType = memberMapData.Member!.MemberType().GetGenericArguments()[0];
		var valueType = memberMapData.Member!.MemberType().GetGenericArguments()[1];
		var dictionaryType = typeof(Dictionary<,>);
		dictionaryType = dictionaryType.MakeGenericType(keyType, valueType);
		var dictionary = value as Dictionary<FlightClass, TValue>;
    
		if (dictionary == null)
		{
			return base.ConvertToString(value, row, memberMapData);
		}

    if (keyType != typeof(FlightClass) || valueType != typeof(TValue)) return null;

    List<string> keyValueStr = [];
		foreach (KeyValuePair<FlightClass, TValue> entry in dictionary)
    {
      keyValueStr.Add(string.Format("{0}:{1}", entry.Key, entry.Value));
    }

		return string.Join('.', keyValueStr);
	}
  
  	public override object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
	{

		var keyType = memberMapData.Member!.MemberType().GetGenericArguments()[0];
		var valueType = memberMapData.Member!.MemberType().GetGenericArguments()[1];
		var dictionaryType = typeof(Dictionary<,>);
		dictionaryType = dictionaryType.MakeGenericType(keyType, valueType);
		var dictionary = (IDictionary)ObjectResolver.Current.Resolve(dictionaryType);
		var valueConverter = row.Context.TypeConverterCache.GetConverter(valueType);
    var keyConverter = row.Context.TypeConverterCache.GetConverter(keyType);


    if ( text == null ) return dictionary;

    var keyValuePairList = text.Split('.');

    foreach (string keyValuePairStr in keyValuePairList)
    {
      var KeyValuePair = keyValuePairStr.Split(':');
      var key = keyConverter.ConvertFromString(KeyValuePair[0], row, memberMapData);
      var value = valueConverter.ConvertFromString(KeyValuePair[1], row, memberMapData);
      if (key != null && value != null)
        dictionary.Add(key, value);
    }

		return dictionary;
	}
}
