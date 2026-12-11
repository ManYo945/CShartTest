using System.ComponentModel.DataAnnotations;

namespace InventoryApi;

public static class RequestValidator
{
    public static Dictionary<string, string[]> Validate(
        object request)
    {
        List<ValidationResult> validationResults = [];

        ValidationContext context = new(request);

        Validator.TryValidateObject(
            request,
            context,
            validationResults,
            validateAllProperties: true
        );

        return validationResults
            .SelectMany(result =>
            {
                IEnumerable<string> memberNames =
                    result.MemberNames.Any()
                        ? result.MemberNames
                        : ["request"];

                return memberNames.Select(
                    memberName => new
                    {
                        MemberName = memberName,
                        Message =
                            result.ErrorMessage ??
                            "輸入資料不正確"
                    }
                );
            })
            .GroupBy(item => item.MemberName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(item => item.Message)
                    .ToArray()
            );
    }
}