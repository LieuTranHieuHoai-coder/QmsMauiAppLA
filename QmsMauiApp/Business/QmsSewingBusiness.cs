using MASMauiApp.Models.QmsModels;
using Newtonsoft.Json;
using QMS.Models.QcModels;
using QmsMauiApp.Models.QmsModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Xamarin.Google.MLKit.Vision.Barcode.Common.Barcode;

namespace QmsMauiApp.Business
{
    public class QmsSewingBusiness
    {
        public QmsSewingBusiness() { }
        public async Task<string> ScanSewingLine(string result, DefectProcessStatus _defect, string _key)
        {
            try
            {
                if (result != null)
                {
                    HttpClient client = new HttpClient();
                    using (var clientUid = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                    {
                        var api = $"/login/{result}";
                        var response = await clientUid.GetAsync(api);
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            if (!string.IsNullOrEmpty(content))
                            {
                                var user = JsonConvert.DeserializeObject<xUser>(content);
                                _defect.ProcessPerson = user.Uid;
                                var json = JsonConvert.SerializeObject(_defect);
                                var data = new StringContent(json, Encoding.UTF8, "application/json");

                                if (_key == "create")
                                {
                                    await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SaveDefectProcess", data);
                                    return "Ok"; // new row
                                }
                                else
                                {
                                    await client.GetAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/UpdateDefectProcessStatusByPerson?uid=" + _defect.Id + "&person=" + _defect.ProcessPerson);
                                    return "Ok"; // update
                                }
                               
                            }

                        }
                        else
                        {
                            return "wrongQr";
                        }

                    }

                    
                }
                return "fail";
            }
            catch (Exception ex)
            {

                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
            
        }
        public async Task<string> ScanSaveWorker(string result)
        {
            try
            {
                if (result != null)
                {
                    HttpClient client = new HttpClient();
                    using (var clientUid = new HttpClient { BaseAddress = new Uri(Global.ApiUrls.qmsApiUrl) })
                    {
                        var api = $"/login/{result}";
                        var response = await clientUid.GetAsync(api);
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            if (!string.IsNullOrEmpty(content))
                            {
                                var user = JsonConvert.DeserializeObject<xUser>(content);
                                Global.ObjClass.SaveWorker = user.Uid;
                                return "Ok";
                            }
                            else
                            {
                                return "null";
                            }
                        }
                        else
                        {
                            api = Global.ApiUrls.apiLocal + "/login/loginbycode?code=" + result;
                            response = await client.GetAsync(api);
                            if (response.IsSuccessStatusCode)
                            {
                                var content = await response.Content.ReadAsStringAsync();
                                if (!string.IsNullOrEmpty(content))
                                {
                                    var user = JsonConvert.DeserializeObject<xUser>(content);
                                    Global.ObjClass.SaveWorker = user.Uid;
                                    return "Ok";
                                }
                                else
                                {
                                    return "null";
                                }
                            }
                            else
                            {
                                return "wrongQr";
                            }
                            
                        }

                    }


                }
                return "fail";
            }
            catch (Exception ex)
            {

                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }

        }

        public async Task<string> SaveDefectProcess(DefectProcessStatus defect)
        {
            try
            {
                var json = JsonConvert.SerializeObject(defect);
                var data = new StringContent(json, Encoding.UTF8, "application/json");
                HttpClient client = new HttpClient();
                var api = Global.ApiUrls.qmsApiUrl + "/qc/defect/CheckWorkerInProcess/" + defect.DefectId;
                HttpResponseMessage checkPerson = await client.GetAsync(api);

                if (checkPerson.IsSuccessStatusCode)
                {
                    var result = await checkPerson.Content.ReadAsStringAsync();
                    var dataPerson = JsonConvert.DeserializeObject<List<DefectProcessPerson>>(result);
                    if (dataPerson.Count < 1)
                    {
                        var response = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SaveDefectProcessSone", data);
                        //new row DefectProcess = D
                        //await DisplayAlert(this.Translate("Msg"), this.Translate("ConfirmRepair"), "OK");
                        //imageButton.IsEnabled = false;
                        //showDefectList(Commons.GlobalDefines.QcQrCode);
                        return "D";
                    }
                    else
                    {
                        if (dataPerson[0].ProcStatus == "")
                        {
                            //await DisplayAlert(this.Translate("Msg"), this.Translate("NoWorkersToFix"), "OK");
                            //PersonName.Text = "";
                            return "NoWorkersToFix";
                        }
                        else
                        {
                            var response = await client.PostAsync(Global.ApiUrls.qmsApiUrl + "/qc/defect/SaveDefectProcessSone", data);
                            //await DisplayAlert(this.Translate("Msg"), this.Translate("ConfirmRepair"), "OK");
                            //imageButton.IsEnabled = false;
                            //showDefectList(Commons.GlobalDefines.QcQrCode);
                            return "D";
                        }
                    }

                }
                else
                {
                    return "NoWorkersToFix";
                }
            }
            catch (Exception ex)
            {
                Global.ObjClass.errorMes = ex.Message;
                return ex.Message;
            }
            
        }
    }
}
