using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLeave.Application.Interfaces
{
    public interface ITokenService
    {
        Task<(string accessToken, string refreshToken)> CreateTokensAsync(int userId, string userName, IList<string> roles);
        Task RevokeRefreshTokenAsync(string refreshToken);
    }
}
