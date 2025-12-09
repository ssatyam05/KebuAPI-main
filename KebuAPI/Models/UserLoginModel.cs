using AuctechCare.Models;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace KebuAPI.Models
{
    public class UserLoginModel
    {
        public string? MobileNo { get; set; }
        public string? Password { get; set; }
        public string? LoginFrom { get; set; }
        public string? DeviceId { get; set; }
        public string? DeviceToken { get; set; }
        public string? UserType { get; set; }
        public string? HeaderToken { get; set; }
        public string? Appversion { get; set; }
        public DataSet LoginAction()
        {
            try
            {
                SqlParameter[] para = {
                    new SqlParameter("@MobileNo", MobileNo),
                    new SqlParameter("@Password",Password),
                    new SqlParameter("@DeviceId",DeviceId),
                    new SqlParameter("@DeviceToken",DeviceToken),
                    new SqlParameter("@LoginFrom",LoginFrom),
                    new SqlParameter("@UserType",UserType),
                    new SqlParameter("@Appversion",Appversion),
                    new SqlParameter("@HeaderToken",HeaderToken)
                };
                DataSet ds = Connection.ExecuteQuery(ProcedureName.UserLogin, para);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class UserLoginResponse
    {
        public string? Pk_UserId { get; set; }
        public string? LoginId { get; set; }
        public string? MobileNo { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public string? LoginToken { get; set; }
        public string? IsUpdated { get; set; }

    }
}
