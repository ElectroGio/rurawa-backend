using System.ComponentModel;
using System.Runtime.Serialization;
using Domain.Entities.Base;

namespace Domain.Entities;

public enum BloodType
{
    [EnumMember(Value = "A+")] APositive,
    [EnumMember(Value = "A-")] ANegative,
    [EnumMember(Value = "B+")] BPositive,
    [EnumMember(Value = "B-")] BNegative,
    [EnumMember(Value = "AB+")] ABPositive,
    [EnumMember(Value = "AB-")] ABNegative,
    [EnumMember(Value = "O+")] OPositive,
    [EnumMember(Value = "O-")] ONegative,
}

public class User : DomainObject
{
    private readonly List<Email> _emails = new();
    private readonly List<Role> _roles = new();
    private readonly List<Group> _groups = new();
    private readonly List<Activity> _activities = new();

    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string DocumentNumber { get; private set; }
    public string CountryCode { get; private set; }
    public string PhoneNumber { get; private set; }

    public Guid CompanyId { get; private set; }
    public virtual Company Company { get; private set; }

    public string? Profession { get; private set; }
    public string? State { get; private set; }
    public string? City { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public string? BloodType { get; private set; }

    public IReadOnlyCollection<Email> Emails => _emails.AsReadOnly();
    public IReadOnlyCollection<Role> Roles => _roles.AsReadOnly();
    public IReadOnlyCollection<Group> Groups => _groups.AsReadOnly();
    public IReadOnlyCollection<Activity> Activities => _activities.AsReadOnly();

    private User()
    {
    }

    public User(string firstName, string lastName, string documentNumber,
        string countryCode, string phoneNumber, Guid companyId)
    {
        FirstName = firstName;
        LastName = lastName;
        DocumentNumber = documentNumber;
        CountryCode = countryCode;
        PhoneNumber = phoneNumber;
        CompanyId = companyId;
    }

    public User(string firstName, string lastName, string documentNumber, string countryCode, string phoneNumber,
        Guid companyId, Company company, string profession, string state, string city, DateOnly dateOfBirth,
        string bloodType)
    {
        FirstName = firstName;
        LastName = lastName;
        DocumentNumber = documentNumber;
        CountryCode = countryCode;
        PhoneNumber = phoneNumber;
        CompanyId = companyId;
        Company = company;
        Profession = profession;
        State = state;
        City = city;
        DateOfBirth = dateOfBirth;
        BloodType = bloodType;
    }

    public void UpdateFirstName(string firstName)
    {
        FirstName = firstName;
    }

    public void UpdateLastName(string lastName)
    {
        LastName = lastName;
    }

    public void UpdatePhoneNumber(string countryCode, string phoneNumber)
    {
        CountryCode = countryCode;
        PhoneNumber = phoneNumber;
    }

    public void AddEmail(Email email)
    {
        _emails.Add(email);
    }

    public void RemoveEmail(Email email)
    {
        _emails.Remove(email);
    }

    public void AddRole(Role role)
    {
        _roles.Add(role);
    }

    public void RemoveRole(Role role)
    {
        _roles.Remove(role);
    }

    public void AddGroup(Group group)
    {
        if (!_groups.Contains(group))
        {
            _groups.Add(group);
        }
    }

    public void RemoveGroup(Group group)
    {
        _groups.Remove(group);
    }

    public void AddActivity(Activity activity)
    {
        if (!_activities.Contains(activity))
        {
            _activities.Add(activity);
        }
    }

    public void RemoveActivity(Activity activity)
    {
        _activities.Remove(activity);
    }

    public void UpdateProfession(string profession)
    {
        Profession = profession;
    }

    public void UpdateState(string state)
    {
        State = state;
    }

    public void UpdateCity(string city)
    {
        City = city;
    }

    public void UpdateDateOfBirth(DateOnly dateOfBirth)
    {
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Date of birth cannot be in the future.");

        DateOfBirth = dateOfBirth;
    }

    public void UpdateBloodType(string bloodType)
    {
        if (!Enum.GetValues<BloodType>().Select(e => GetEnumValue(e)).Contains(bloodType))
        {
            throw new ArgumentException($"Invalid blood type: {bloodType}");
        }

        BloodType = bloodType;
    }
    
    private static string GetEnumValue(BloodType bloodType)
    {
        // 1. Retrieve the EnumMemberAttribute of the enum value if it exists.
        var enumMemberAttribute = typeof(BloodType)
            .GetField(bloodType.ToString())? // 2. Get the enum field based on its name.
            .GetCustomAttributes(typeof(EnumMemberAttribute), false) //3. Retrieve the custom attributes ([EnumMember(Value = "A+")]).
            .Cast<EnumMemberAttribute>() // 4. Cast to EnumMemberAttribute.
            .FirstOrDefault();  // 5. Get the first found attribute or null if it does not exist.

        // 6. Return the EnumMember attribute value if it exists, otherwise return the enum name as a string.
        return enumMemberAttribute?.Value ?? bloodType.ToString();
    }
    
}