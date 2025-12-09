using AuctechCare.Models;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace KebuAPI.Models
{
    public class OnBoardModel:Common
    {
      
        public DataSet GetOnBoardList()
        {
            try
            {
                SqlParameter[] para = {
                    
                };
                DataSet ds = Connection.ExecuteQuery(ProcedureName.GetOnBoardList, para);
                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
    public class OnBoardDataResponse
    {
        public List<OnBoardData>? ListOnboard { get; set; }
       
    }
    public class OnBoardData
    {
        public string? Pk_OnboardId { get; set; }
        public string? OnboardText { get; set; }
        public string? OnboardImage1 { get; set; }
        public string? OnboardImage2 { get; set; }
        public string? IsFacebookLogin { get; set; }
        public string? IsGoogleLogin { get; set; }
        public string? IsAppleLogin { get; set; }
        public string? Usertype { get; set; }
    }
}
