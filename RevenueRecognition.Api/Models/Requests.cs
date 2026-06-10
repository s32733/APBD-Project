using RevenueRecognition.Api.Domain;

namespace RevenueRecognition.Api.Models;

public record LoginRequest(string Login, string Password);

public record AuthResponse(string Token, string Role);

public record ErrorDto(string ErrorMessage);

public record CreateCustomerRequest(
    CustomerType Type,
    string? FirstName,
    string? LastName,
    string? CompanyName,
    string Address,
    string Email,
    string PhoneNumber,
    string? Pesel,
    string? KrsNumber);

public record UpdateIndividualCustomerRequest(
    string FirstName,
    string LastName,
    string Address,
    string Email,
    string PhoneNumber);

public record UpdateCompanyCustomerRequest(
    string CompanyName,
    string Address,
    string Email,
    string PhoneNumber);

public record CreateContractRequest(
    int CustomerId,
    int ProductId,
    string? SoftwareVersion,
    DateTime StartDate,
    DateTime EndDate,
    int AdditionalSupportYears);

public record ContractPaymentRequest(int CustomerId, decimal Amount, DateTime PaidAt);

public record RevenueResponse(decimal Amount, string Currency);
