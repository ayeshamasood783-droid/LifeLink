
namespace LifeLink.Api.Algorithms;

public static class BloodCompatibility
{
    public static bool IsCompatible(string donor, string recipient)
    {
        donor = Normalize(donor);
        recipient = Normalize(recipient);

        if (donor == "" || recipient == "")
            return false;

        switch (recipient)
        {
            case "O-":
                return donor == "O-";

            case "O+":
                return donor == "O-" || donor == "O+";

            case "A-":
                return donor == "O-" || donor == "A-";

            case "A+":
                return donor == "O-" || donor == "O+"
                    || donor == "A-" || donor == "A+";

            case "B-":
                return donor == "O-" || donor == "B-";

            case "B+":
                return donor == "O-" || donor == "O+"
                    || donor == "B-" || donor == "B+";

            case "AB-":
                return donor == "O-" || donor == "A-"
                    || donor == "B-" || donor == "AB-";

            case "AB+":
                return true;

            default:
                return false;
        }
    }

    private static string Normalize(string bloodGroup)
    {
        string value = bloodGroup.Trim()
            .Replace(" ", "")
            .Replace("Positive", "+")
            .Replace("Negative", "-");

        value = value.Replace("positive", "+")
                     .Replace("negative", "-");

        return value.ToUpperInvariant();
    }
}
