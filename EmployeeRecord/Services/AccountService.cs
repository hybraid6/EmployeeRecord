using EmployeeRecord.DTOs;
using EmployeeRecord.Interfaces;
using EmployeeRecord.Models;

namespace EmployeeRecord.Services
{
    public class AccountService:IAccountService
    {
        private static List<Account> accounts = new List<Account>
        {
            new Account{ FirstName = "Ben", LastName = "Tennyson",
                Address = "Lagos, Nigeria",
                Email = "BenTen@gmail.com",
                PhoneNumber = "09022244456",
                CreatedAt = DateTime.Now,
                LastModifiedAt = DateTime.Now,
                IsActive = true
            },

            new Account{ FirstName = "Gwen", LastName = "Tennyson",
                Address = "Abuja, Nigeria",
                Email = "GwenTen@gmail.com",
                PhoneNumber = "09012345678",
                CreatedAt = DateTime.Now,
                LastModifiedAt = DateTime.Now,
                IsActive = true
            },

            new Account{ FirstName = "Kelvin", LastName = "Levin",
                Address = "Abuja, Nigeria",
                Email = "Kellev@gmail.com",
                PhoneNumber = "09024681012",
                CreatedAt = DateTime.Now,
                LastModifiedAt = DateTime.Now,
                IsActive = true
            },
        };
        public AccountService()
        {
            
        }

        public async Task<dynamic> CreateAccountAsync(CreateAccountDto payload)
        {
            var serviceResponse = new Account();

            try
            {
                var newRecord = new Account
                {
                    FirstName = payload.FirstName,
                    LastName = payload.LastName,
                    Address = payload.Address,
                    Email = payload.Email,
                    PhoneNumber = payload.PhoneNumber,
                    CreatedAt = DateTime.Now,
                    LastModifiedAt = DateTime.Now,
                    IsActive = true
                };

                accounts.Add(newRecord);
                
                serviceResponse = newRecord;
                

            }
            catch (Exception)

            {
                throw;
            }

            return serviceResponse;
        }

        public async Task<dynamic> GetAllRecords()
        {
            var serviceResponse = new List<Account>();

            try
            {
                var result = accounts.ToList();

                if(result.Count > 0)
                {
                    serviceResponse = result;
                }
                else
                {
                    serviceResponse = new List<Account>();
                }


            }
            catch(Exception)

            {
                throw;
            }

            return serviceResponse;
        }
    }
}
