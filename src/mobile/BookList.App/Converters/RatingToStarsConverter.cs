using System.Globalization;

namespace BookList.App.Converters;

public class RatingToStarsConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int || value is double or decimal)
        {
            double rating = System.Convert.ToDouble(value);
            int fullStars = (int)Math.Floor(rating);
            bool hasHalfStar = rating - fullStars >= 0.5;

            string stars = new string('★', fullStars);
            if (hasHalfStar && fullStars < 5)
                stars += "½";

            return stars;
        }
        return "☆☆☆☆☆";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}


// deze code en logica werd gegenereerd door AI 
