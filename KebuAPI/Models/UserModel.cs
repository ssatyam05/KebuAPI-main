using AuctechCare.Models;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace KebuAPI.Models
{
    public class UserModel:Common
    {
        public string? PK_UserId { get; set; }
        public string? FullName { get; set; }
        public string? NickName { get; set; }
        public string? DOB { get; set; }
        public string? Gender { get; set; }
        public string? Email { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
      
        public DataSet UpdateUserInfo()
        {
            try
            {
                SqlParameter[] para = {
                    new SqlParameter("@PK_UserId", PK_UserId),
                    new SqlParameter("@FullName",FullName),
                    new SqlParameter("@NickName",NickName),
                    new SqlParameter("@Gender",Gender),
                    new SqlParameter("@DOB",DOB),
                    new SqlParameter("@Email",Email),
                    new SqlParameter("@Pincode",Pincode),
                    new SqlParameter("@City",City),
                    new SqlParameter("@State",State),
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Address",Address),
                    new SqlParameter("@Appversion",Appversion),
                    new SqlParameter("@HeaderToken",HeaderToken)
                };
                DataSet ds = Connection.ExecuteQuery(ProcedureName.UpdateUserInfo, para);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class UpdatedUserInfoResponse
    {
        public string? Pk_UserId { get; set; }
        public string? FullName { get; set; }
        public string? NickName { get; set; }
        public string? Gender { get; set; }
        public string? DOB { get; set; }
        public string? Email { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public string? MobileNo { get; set; }

    }
}
