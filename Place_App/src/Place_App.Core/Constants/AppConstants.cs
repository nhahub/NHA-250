namespace Place_App.Core.Constants;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Owner = "Owner";
    public const string Customer = "Customer";
}

public static class UserTypes
{
    public const string Individual = "Individual";
    public const string Business = "Business";
}

public static class BookingStatus
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Cancelled = "Cancelled";
    public const string Completed = "Completed";
}

public static class PaymentStatus
{
    public const string Pending = "Pending";
    public const string Completed = "Completed";
    public const string Failed = "Failed";
    public const string Refunded = "Refunded";
}

public static class WorkspaceStatus
{
    public const string Active = "Active";
    public const string Inactive = "Inactive";
    public const string Pending = "Pending";
}

public static class ServiceTypes
{
    public const string Desk = "Desk";
    public const string MeetingRoom = "MeetingRoom";
    public const string PrivateOffice = "PrivateOffice";
    public const string EventSpace = "EventSpace";
}

public static class PriceTypes
{
    public const string Hourly = "Hourly";
    public const string Daily = "Daily";
    public const string Weekly = "Weekly";
    public const string Monthly = "Monthly";
}

