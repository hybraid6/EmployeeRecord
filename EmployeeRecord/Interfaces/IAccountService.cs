using EmployeeRecord.DTOs;

namespace EmployeeRecord.Interfaces
{
    public interface IAccountService
    {
        Task<dynamic> CreateAccountAsync(CreateAccountDto payload);
        Task<dynamic> GetAllRecords();
    }
}
