namespace GermanFood.Shared.Enums;

/// <summary>
/// Defines which dish category a coupon code applies to.
/// </summary>
public enum CouponCategory
{
    /// <summary>Coupon applies to all categories.</summary>
    All,

    /// <summary>Coupon applies only to Soups.</summary>
    Soups,

    /// <summary>Coupon applies only to Main Course dishes.</summary>
    MainCourse,

    /// <summary>Coupon applies only to Sweet desserts.</summary>
    Sweet,

    /// <summary>Coupon applies only to Drinks.</summary>
    Drinks
}
