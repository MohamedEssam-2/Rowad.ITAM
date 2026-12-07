using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees
{
    public record EmployeeResponse (
          string FullName  
        , string Email
        , bool EmailConfirmed
        , int UserId 
        , string? JobTitle
        , string Phonenumber
        , string EmployeeNumber 
        , int DepartmentId
        ,string DepartmentName
        , DateTime? HiringDate 
        , int? ManagerId 
        ,bool IsDeleted
        ,bool IsActive
        , string ? CreatedBy);
    
}
