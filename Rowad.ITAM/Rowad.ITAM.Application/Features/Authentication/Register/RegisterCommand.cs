using MediatR;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Register;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string Password,
    string? PhoneNumber,
    string? EmployeeNumber,
    string? JobTitle,
    int DepartmentId,
    int? ManagerId,
    DateTime? HireDate) : IRequest<ResultT<ResponseDTO>>;
