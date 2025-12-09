using AuctechCare.Models;
using KebuAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;
using System.Runtime.Serialization.Json;

namespace KebuAPI.Controllers
{
    [Route("api/KebuAPI")]
    [ApiController]
    public class KebuApiController : ControllerBase
    {
        [HttpPost("UserLogin")]
        [Produces("application/json")]
        public ResponseModel UserLogin(RequestModel requestModel)
        {

            string EncryptedText = "";
            ModeResponse<UserLoginResponse> objres = new ModeResponse<UserLoginResponse>();
            ResponseModel returnResponse = new ResponseModel();
            try
            {

                UserLoginModel loginRequest = new UserLoginModel();

                string dcdata = ApiEncrypt_Decrypt.DecryptString(ApiEncrypt_Decrypt.Aeskey, requestModel.Body);
                loginRequest = JsonConvert.DeserializeObject<UserLoginModel>(dcdata);
                DataSet dataSet = loginRequest.LoginAction();
                if (dataSet != null)
                {
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0]["Flag"].ToString() == "1")
                        {
                            objres = new ModeResponse<UserLoginResponse>
                            {
                                Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString()),
                                Message = dataSet.Tables[0].Rows[0]["Message"].ToString(),
                                Response = new UserLoginResponse()
                                {
                                    Pk_UserId = dataSet.Tables[0].Rows[0]["Pk_UserId"].ToString(),
                                    FullName = dataSet.Tables[0].Rows[0]["FullName"].ToString(),
                                    Email = dataSet.Tables[0].Rows[0]["Email"].ToString(),
                                    MobileNo = dataSet.Tables[0].Rows[0]["MobileNo"].ToString(),
                                    Pincode = dataSet.Tables[0].Rows[0]["Pincode"].ToString(),
                                    State = dataSet.Tables[0].Rows[0]["State"].ToString(),
                                    City = dataSet.Tables[0].Rows[0]["City"].ToString(),
                                    Address = dataSet.Tables[0].Rows[0]["Address"].ToString(),
                                    Country = dataSet.Tables[0].Rows[0]["Country"].ToString(),
                                    LoginId = dataSet.Tables[0].Rows[0]["LoginId"].ToString(),
                                    IsUpdated = dataSet.Tables[0].Rows[0]["IsUpdated"].ToString(),
                                    LoginToken = dataSet.Tables[0].Rows[0]["LoginToken"].ToString(),
                                    
                                }
                            };


                        }
                        else
                        {
                            objres.Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString());
                          objres.Message = dataSet.Tables[0].Rows[0]["Message"].ToString();
                        }

                    }
                    else
                    {
                        objres.Message = Messages.InvalidLoginId;
                        objres.Status = 0;

                    }
                }
                else
                {
                    objres.Message = Messages.InvalidLoginId;
                    objres.Status = 0;

                }

            }
            catch (Exception ex)
            {
                objres.Message = Messages.ProblemInConnection;
                objres.Status = 0;
            }
            string CustData = "";
            DataContractJsonSerializer js;
            MemoryStream ms;
            js = new DataContractJsonSerializer(typeof(ModeResponse<UserLoginResponse>));
            ms = new MemoryStream();
            js.WriteObject(ms, objres);
            ms.Position = 0;
            StreamReader sr = new StreamReader(ms);
            CustData = sr.ReadToEnd();
            sr.Close();
            ms.Close();
            EncryptedText = ApiEncrypt_Decrypt.EncryptString(ApiEncrypt_Decrypt.Aeskey, CustData);
            returnResponse.Body = EncryptedText;
            return returnResponse;
        }

        [HttpPost("Onboardlist")]
        [Produces("application/json")]
        public ResponseModel Onboardlist(RequestModel requestModel)
        {

            string EncryptedText = "";
            ModeResponse<OnBoardDataResponse> objres = new ModeResponse<OnBoardDataResponse>();
            ResponseModel returnResponse = new ResponseModel();
            try
            {

                OnBoardModel model = new OnBoardModel();
                DataSet dataSet = model.GetOnBoardList();
                if (dataSet != null)
                {
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0]["Flag"].ToString() == "1")
                        {
                            List<OnBoardData> lstObj = new List<OnBoardData>();
                            foreach(DataRow item in dataSet.Tables[1].Rows)
                            {
                                OnBoardData data = new OnBoardData()
                                {
                                    Pk_OnboardId = item["Pk_OnboardId"].ToString(),
                                    OnboardText = item["OnboardText"].ToString(),
                                    OnboardImage1 = item["OnboardImage1"].ToString(),
                                    OnboardImage2 = item["OnboardImage2"].ToString(),
                                    IsFacebookLogin = item["IsFacebookLogin"].ToString(),
                                    IsGoogleLogin = item["IsGoogleLogin"].ToString(),
                                    IsAppleLogin = item["IsAppleLogin"].ToString(),
                                    Usertype = item["Usertype"].ToString(),
                                };
                                lstObj.Add(data);
                            }
                            objres = new ModeResponse<OnBoardDataResponse>
                            {
                                Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString()),
                                Message = dataSet.Tables[0].Rows[0]["Message"].ToString(),
                                Response = new OnBoardDataResponse()
                                {
                                    ListOnboard= lstObj,
                                }
                            };


                        }
                        else
                        {
                            objres.Status = 0;
                            objres.Message = Messages.NoRecordFound;
                        }

                    }
                    else
                    {
                        objres.Message = Messages.Something;
                        objres.Status = 0;

                    }
                }
                else
                {
                    objres.Message = Messages.Something;
                    objres.Status = 0;

                }

            }
            catch (Exception ex)
            {
                objres.Message = Messages.ProblemInConnection;
                objres.Status = 0;
            }
            string CustData = "";
            DataContractJsonSerializer js;
            MemoryStream ms;
            js = new DataContractJsonSerializer(typeof(ModeResponse<OnBoardDataResponse>));
            ms = new MemoryStream();
            js.WriteObject(ms, objres);
            ms.Position = 0;
            StreamReader sr = new StreamReader(ms);
            CustData = sr.ReadToEnd();
            sr.Close();
            ms.Close();
            EncryptedText = ApiEncrypt_Decrypt.EncryptString(ApiEncrypt_Decrypt.Aeskey, CustData);
            returnResponse.Body = EncryptedText;
            return returnResponse;
        }

        [HttpPost("UpdateUser")]
        [Produces("application/json")]
        public ResponseModel UpdateUser(RequestModel requestModel)
        {
            string EncryptedText = "";
            ModeResponse<UpdatedUserInfoResponse> objres = new ModeResponse<UpdatedUserInfoResponse>();
            ResponseModel returnResponse = new ResponseModel();
            try
            {
                UserModel model = new UserModel();
                string dcdata = ApiEncrypt_Decrypt.DecryptString(ApiEncrypt_Decrypt.Aeskey, requestModel.Body);
                model = JsonConvert.DeserializeObject<UserModel>(dcdata);
                DataSet dataSet = model.UpdateUserInfo();
                if (dataSet != null)
                {
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0]["Flag"].ToString() == "1")
                        {
                            objres = new ModeResponse<UpdatedUserInfoResponse>
                            {
                                Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString()),
                                Message = dataSet.Tables[0].Rows[0]["Message"].ToString(),
                                Response = new UpdatedUserInfoResponse()
                                {
                                    Pk_UserId = dataSet.Tables[0].Rows[0]["Pk_UserId"].ToString(),
                                    FullName = dataSet.Tables[0].Rows[0]["FullName"].ToString(),
                                    NickName = dataSet.Tables[0].Rows[0]["NickName"].ToString(),
                                    Gender = dataSet.Tables[0].Rows[0]["Gender"].ToString(),
                                    DOB = dataSet.Tables[0].Rows[0]["DOB"].ToString(),
                                    Email = dataSet.Tables[0].Rows[0]["Email"].ToString(),
                                    MobileNo = dataSet.Tables[0].Rows[0]["MobileNo"].ToString(),
                                    Pincode = dataSet.Tables[0].Rows[0]["Pincode"].ToString(),
                                    State = dataSet.Tables[0].Rows[0]["State"].ToString(),
                                    City = dataSet.Tables[0].Rows[0]["City"].ToString(),
                                    Address = dataSet.Tables[0].Rows[0]["Address"].ToString(),
                                    Country = dataSet.Tables[0].Rows[0]["Country"].ToString(),
                                }
                            };


                        }
                        else
                        {
                            objres.Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString());
                            objres.Message = dataSet.Tables[0].Rows[0]["Message"].ToString();
                        }

                    }
                    else
                    {
                        objres.Message = Messages.InvalidLoginId;
                        objres.Status = 0;

                    }
                }
                else
                {
                    objres.Message = Messages.InvalidLoginId;
                    objres.Status = 0;
                }
            }
            catch (Exception ex)
            {
                objres.Message = Messages.ProblemInConnection;
                objres.Status = 0;
            }
            string CustData = "";
            DataContractJsonSerializer js;
            MemoryStream ms;
            js = new DataContractJsonSerializer(typeof(ModeResponse<UpdatedUserInfoResponse>));
            ms = new MemoryStream();
            js.WriteObject(ms, objres);
            ms.Position = 0;
            StreamReader sr = new StreamReader(ms);
            CustData = sr.ReadToEnd();
            sr.Close();
            ms.Close();
            EncryptedText = ApiEncrypt_Decrypt.EncryptString(ApiEncrypt_Decrypt.Aeskey, CustData);
            returnResponse.Body = EncryptedText;
            return returnResponse;
        }

        [HttpPost("CaptainRegister")]
        [Produces("application/json")]
        public ResponseModel CaptainRegister(RequestModel requestModel)
        {

            string EncryptedText = "";
            ModeResponse<UpdatedCaptianInfoResponse> objres = new ModeResponse<UpdatedCaptianInfoResponse>();
            ResponseModel returnResponse = new ResponseModel();
            try
            {

                CaptianModel model = new CaptianModel();
                string dcdata = ApiEncrypt_Decrypt.DecryptString(ApiEncrypt_Decrypt.Aeskey, requestModel.Body);
                model = JsonConvert.DeserializeObject<CaptianModel>(dcdata);
                DataSet dataSet = model.CaptianRegister();
                if (dataSet != null)
                {
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0]["Flag"].ToString() == "1")
                        {
                            objres = new ModeResponse<UpdatedCaptianInfoResponse>
                            {
                                Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString()),
                                Message = dataSet.Tables[0].Rows[0]["Message"].ToString(),
                                Response = new UpdatedCaptianInfoResponse()
                                {
                                    PK_CaptainId = dataSet.Tables[0].Rows[0]["Pk_CaptainId"].ToString(),
                                    FullName = dataSet.Tables[0].Rows[0]["FullName"].ToString(),
                                    Email = dataSet.Tables[0].Rows[0]["Email"].ToString(),
                                    MobileNo = dataSet.Tables[0].Rows[0]["MobileNo"].ToString(),
                                    Pincode = dataSet.Tables[0].Rows[0]["Pincode"].ToString(),
                                    State = dataSet.Tables[0].Rows[0]["State"].ToString(),
                                    City = dataSet.Tables[0].Rows[0]["City"].ToString(),
                                    Address = dataSet.Tables[0].Rows[0]["Address"].ToString(),
                                    Country = dataSet.Tables[0].Rows[0]["Country"].ToString(),
                                }
                            };


                        }
                        else
                        {
                            objres.Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString());
                            objres.Message = dataSet.Tables[0].Rows[0]["Message"].ToString();
                        }

                    }
                    else
                    {
                        objres.Message = Messages.InvalidLoginId;
                        objres.Status = 0;

                    }
                }
                else
                {
                    objres.Message = Messages.InvalidLoginId;
                    objres.Status = 0;

                }

            }
            catch (Exception ex)
            {
                objres.Message = Messages.ProblemInConnection;
                objres.Status = 0;
            }
            string CustData = "";
            DataContractJsonSerializer js;
            MemoryStream ms;
            js = new DataContractJsonSerializer(typeof(ModeResponse<UpdatedCaptianInfoResponse>));
            ms = new MemoryStream();
            js.WriteObject(ms, objres);
            ms.Position = 0;
            StreamReader sr = new StreamReader(ms);
            CustData = sr.ReadToEnd();
            sr.Close();
            ms.Close();
            EncryptedText = ApiEncrypt_Decrypt.EncryptString(ApiEncrypt_Decrypt.Aeskey, CustData);
            returnResponse.Body = EncryptedText;
            return returnResponse;
        }

        [HttpPost("CaptianLogin")]
        [Produces("application/json")]
        public ResponseModel CaptianLogin(RequestModel requestModel)
        {

            string EncryptedText = "";
            ModeResponse<CaptianLoginResponse> objres = new ModeResponse<CaptianLoginResponse>();
            ResponseModel returnResponse = new ResponseModel();
            try
            {

                CaptianModel loginRequest = new CaptianModel();

                string dcdata = ApiEncrypt_Decrypt.DecryptString(ApiEncrypt_Decrypt.Aeskey, requestModel.Body);
                loginRequest = JsonConvert.DeserializeObject<CaptianModel>(dcdata);
                DataSet dataSet = loginRequest.CaptainLogin();
                if (dataSet != null)
                {
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        if (dataSet.Tables[0].Rows[0]["Flag"].ToString() == "1")
                        {
                            objres = new ModeResponse<CaptianLoginResponse>
                            {
                                Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString()),
                                Message = dataSet.Tables[0].Rows[0]["Message"].ToString(),
                                Response = new CaptianLoginResponse()
                                {
                                    PK_CaptainId = dataSet.Tables[0].Rows[0]["PK_CaptainId"].ToString(),
                                    FullName = dataSet.Tables[0].Rows[0]["FullName"].ToString(),
                                    Email = dataSet.Tables[0].Rows[0]["Email"].ToString(),
                                    MobileNo = dataSet.Tables[0].Rows[0]["MobileNo"].ToString(),
                                    Pincode = dataSet.Tables[0].Rows[0]["Pincode"].ToString(),
                                    State = dataSet.Tables[0].Rows[0]["State"].ToString(),
                                    City = dataSet.Tables[0].Rows[0]["City"].ToString(),
                                    Address = dataSet.Tables[0].Rows[0]["Address"].ToString(),
                                    Country = dataSet.Tables[0].Rows[0]["Country"].ToString(),
                                    LoginId = dataSet.Tables[0].Rows[0]["LoginId"].ToString(),
                                    IsKYC = dataSet.Tables[0].Rows[0]["IsKYC"].ToString(),
                                    LoginToken = dataSet.Tables[0].Rows[0]["LoginToken"].ToString(),

                                }
                            };


                        }
                        else
                        {
                            objres.Status = Convert.ToInt32(dataSet.Tables[0].Rows[0]["Flag"].ToString());
                            objres.Message = dataSet.Tables[0].Rows[0]["Message"].ToString();
                        }

                    }
                    else
                    {
                        objres.Message = Messages.InvalidLoginId;
                        objres.Status = 0;

                    }
                }
                else
                {
                    objres.Message = Messages.InvalidLoginId;
                    objres.Status = 0;

                }

            }
            catch (Exception ex)
            {
                objres.Message = Messages.ProblemInConnection;
                objres.Status = 0;
            }
            string CustData = "";
            DataContractJsonSerializer js;
            MemoryStream ms;
            js = new DataContractJsonSerializer(typeof(ModeResponse<CaptianLoginResponse>));
            ms = new MemoryStream();
            js.WriteObject(ms, objres);
            ms.Position = 0;
            StreamReader sr = new StreamReader(ms);
            CustData = sr.ReadToEnd();
            sr.Close();
            ms.Close();
            EncryptedText = ApiEncrypt_Decrypt.EncryptString(ApiEncrypt_Decrypt.Aeskey, CustData);
            returnResponse.Body = EncryptedText;
            return returnResponse;
        }

    }
}
