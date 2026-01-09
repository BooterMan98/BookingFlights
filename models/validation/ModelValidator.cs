using System.ComponentModel.DataAnnotations;

namespace AirportBookingApp.Domain;

public class ModelValidator
{

  public static bool TryValidateModel<T>(T model, out List<ValidationResult> results)
  {
    if (model is null)
    {
      // may return a result
      results = [];
      return false;
    }

    var context = new ValidationContext(model);
    results = new List<ValidationResult>();

    return Validator.TryValidateObject(model, context, results, true);


  }
}