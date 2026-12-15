using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Comman.Interface
{
    public interface IEmailService
    {
        Task SendEmail(string To , string subject , string msg);
    }
}
