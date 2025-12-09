using AuctechCare.Models;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace KebuAPI.Models
{
    public class CaptianModel: Common
    {
        public string? PK_CaptianId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? MobileNo { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Password { get; set; }
        public string? Address { get; set; }
        public string? LoginFrom { get; set; }
        public string? DeviceId { get; set; }
        public string? DeviceToken { get; set; }
        public string? UserType { get; set; }

        public DataSet CaptianRegister()
        {
            try
            {
                SqlParameter[] para = {
                    new SqlParameter("@FullName",FullName),
                    new SqlParameter("@PK_CaptainId", PK_CaptianId),
                    new SqlParameter("@Email",Email),
                    new SqlParameter("@Pincode",Pincode),
                    new SqlParameter("@MobileNo",MobileNo),
                    new SqlParameter("@City",City),
                    new SqlParameter("@State",State),
                    new SqlParameter("@Country",Country),
                    new SqlParameter("@Address",Address),
                    new SqlParameter("@Appversion",Appversion),
                    new SqlParameter("@HeaderToken",HeaderToken)
                };
                DataSet ds = Connection.ExecuteQuery(ProcedureName.CaptianRegister, para);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public DataSet CaptainLogin()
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
                DataSet ds = Connection.ExecuteQuery(ProcedureName.CaptainLogin, para);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class UpdatedCaptianInfoResponse
    {
        public string? PK_CaptainId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Pincode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Address { get; set; }
        public string? MobileNo { get; set; }

    }
    public class CaptianLoginResponse
    {
        public string? PK_CaptainId { get; set; }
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
        public string? IsKYC { get; set; }

    }
}
