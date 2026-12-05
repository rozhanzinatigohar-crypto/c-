using Dapper;
using IntegrationManager.Extensions;
using IntegrationManager.Repository.admin;
using IntegrationManager.Repository.vendor;
using IntegrationManager.Services;
using IntegrationManager.ViewModel.admin;
using IntegrationManager.ViewModel.vendor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Xml.Linq;
using RepositoryQuotation = IntegrationManager.Repository.admin.RepositoryQuotation;
using ViewModelQuotation = IntegrationManager.ViewModel.admin.ViewModelQuotation;
using ViewModelQuotationItem = IntegrationManager.ViewModel.admin.ViewModelQuotationItem;

namespace IntegrationManager.Controllers.admin
{

    [Authorize]
    public class HomeController : Controller
    {
        #region IConfiguration

        private readonly PersianDate _persianDate;
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration, PersianDate persianDate)
        {
            _configuration = configuration;
            _persianDate = persianDate;
        }

        #endregion


        #region Default

        [HttpGet]
        [Route("")]
        [Route("Home")]
        [Route("Home/Index")]
        [Route("admin/default")]
        
        public IActionResult Index()
        {


            if (User.Identity is { IsAuthenticated: true })
            {
                LogWriter.Logger("default","","");
                var repositoryPages = new RepositoryPages(_configuration);
                var result = repositoryPages.GetPageDefault() ?? new ViewModelPages.ViewModelDefault();
                return View(result);
            }

            return RedirectToAction("Index", "Authentication");
        }





        #endregion

        #region Vendors

        [Route("admin/vendors")]
        public IActionResult Vendors()
        {
            var rep = new RepositoryVendors(_configuration);
            var model = rep.GetVendors();

            ViewBag.TodayShamsi = _persianDate.MiladiToShamsi(DateTime.Now);

            return View(model);
        }

        [Route("admin/maxcreate/delete/all")]
        public async Task<IActionResult> MaximumCredit()
        {
            var rep = new RepositoryParty(_configuration);
            var result = await rep.MaximumCredit();

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "اعتبار با موفقیت صفر شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "حذف ‌اعتبار با مشکل مواجه شد");
            }

            return RedirectToAction("Vendors");
        }
        [HttpPost]
        public IActionResult SetOffline()
        {
            var rep = new RepositoryVendors(_configuration);
            var res = rep.SetOfflineAllVendor();
            return Json(Ok());
        }

        [Route("admin/vendors/activity/{id}")]
        public IActionResult VendorActivity(int id, string type = "all")
        {
            var rep = new RepositoryVendors(_configuration);

            var model = rep.GetnActivity(id, type?.ToLower() ?? "all");

            ViewBag.SelectedType = type?.ToLower() ?? "all";
            ViewBag.PartyRef = id; 

            return View(model);
        }

        [HttpPost]
        [Route("admin/getprovince")]
        public IActionResult GetProvince(int id)
        {
                var repLocation = new RepositoryLocation(_configuration);
                var resLocation = repLocation.GetLocation(3, id);
                return PartialView("P_Get_Province", resLocation);
        }

        [Route("admin/vendors/visit/{id}")]
        public IActionResult VendorVisitTracking(int id)
        {
            var rep = new RepositoryVendors(_configuration);
            var model = rep.GetVisit(id);
            return View(model);
        }


        [Route("admin/vendors/tracking/{id}")]
        public IActionResult VendorTracking(int id)
        {
          
            return View(id);
        }



        [HttpGet]
        public async Task<IActionResult> GetTrackingData(string filter, int id, string? startDate = null, string? endDate = null)
        {
            var rep = new RepositoryVendors(_configuration);

            var model = rep.GetTracking(filter, id, startDate, endDate);

            return Json(model);
        }



       

        [Route("admin/disable-vendor/{id}")]
        public IActionResult DisableVendor(int id)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = rep.DisableVendor(id);
            return Ok(res);
        }

        [Route("admin/password-vendor/{id}")]
        public async Task<IActionResult> SentPassword(int id)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = await rep.SentPasswordVendor(id);
            return Ok(res);
        }

        [Route("admin/status-vendor/{id}/{code}")]
        public async Task<IActionResult> ShowVendorStatus(string id,string code)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = await rep.StatusVendor(id,code); 
            if (res == null)
            {
                return NotFound();
            }
            return View(res);
        }



        [Route("admin/vendor-customers/{code}")]
        public async Task<IActionResult> ShowCustomervendor(string code)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = await rep.ShowCustomervendor(code);

            if (res == null || !res.Any())
            {
                return NotFound("مشتری‌ای یافت نشد.");
            }
            using var connection = new SqlConnection(Connection.GetSepidar());
            var result = connection.QueryFirstOrDefault(
                "SELECT Title FROM ACC.Dl WHERE Code = @Code",
                new { Code = code });

            ViewBag.TodayShamsi = _persianDate.MiladiToShamsi(DateTime.Now);
            ViewBag.FullName = result?.Title;
            return View(res);
        }

        [Route("admin/vendors/delete/visitor/{id}")]
        public async Task<IActionResult> DeleteVisitor(int id)
        {
            try
            {
                if (User.Identity is { IsAuthenticated: true })
                {
                    var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
                    if (user != null)
                    {
                        var rep = new RepositoryVendors(_configuration);
                        var result = await rep.DeleteVendor(id);
                        if (result.IsOk)
                        {
                                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", " ویزیتور با موفقیت حذف شد");
                                return RedirectToAction("Vendors");
                            
                        }
                    }
                }
                return RedirectToAction("Vendors");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return View(null);
            }
        }
        #endregion

        #region Customers

        [Route("admin/customer")]
        public IActionResult Customer(string type = "all")
        {
            var rep = new RepositoryVendors(_configuration);
            var model = rep.GetCustomer(type);

            ViewBag.SelectedType = type?.ToLower() ?? "all";

            return View(model);
        }

        [Route("admin/customers-Status/{code}/{id}")]
        public async Task<IActionResult> ShowCustomerStatus(string code,string id)
        {
            using var connection = new SqlConnection(Connection.GetSepidar());
            await connection.OpenAsync();
            var rep= new RepositoryParty(_configuration);
            var res = await rep.ShowCustomerStatus(code,id);
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT Title FROM ACC.Dl WHERE Code  = @Code",
                new { Code = code });

            ViewBag.FullName = result?.Title ?? "نامی یافت نشد";

            return View(res);
        }

        [Route("admin/customersForVendor/delete/{id}")]
        public async Task<IActionResult> DeleteCustomerWithVendor(int id)
        {
            try
            {
                if (User.Identity is { IsAuthenticated: true })
                {
                    var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
                    if (user != null)
                    {
                        var rep = new RepositoryVendors(_configuration);
                        var result = await rep.DeleteCustomerWithVendor(id);
                        if (result.IsOk)
                        {
                            TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", " مشتری با موفقیت حذف شد");
                            return RedirectToAction("Index");
        
                        }
                    }
                }
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return View(null);
            }
        }


        //[HttpPost]
        //public async Task<IActionResult> CreateCustomer(ViewModelCreateParty value)
        //{
        //    try
        //    {
        //        var rep = new RepositoryVendors(_configuration);
        //        var res = await rep.CreateCustomer(value);
        //        if (res.IsOk)
        //        {
        //            return Json(new { success = true, message = "عملیات با موفقیت انجام شد." });
        //        }
        //        else
        //        {
        //            return BadRequest(new { success = false, message = res.Message });
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        return BadRequest(new { success = false, message = e.Message });
        //    }
        //}

        #endregion

        #region Guaranty

        [Route("admin/guranty")]
        public async Task<IActionResult> Guarnty(string? startDate = null, string? endDate = null)
        {
            var rep = new RepositoryQuotation(_configuration);
            var model = await rep.GetQuotationGuaranty(startDate, endDate);
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(model);
        }

        [Route("admin/quotations/returninvoice/{id}")]
        public async Task<IActionResult> QuotationToReturnInvoice(int id)
        {

            var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
            if (user != null)
            {
                var rep = new RepositoryQuotation(_configuration);
                var result = await rep.CreateReturnInvoiceFromQuotation(id, user.Code);


                if (result != null && int.TryParse(result, out var returnInvoiceId))
                {
                    TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری",
                        "پیش فاکتور با موفقیت به فاکتور مرجوعی تبدیل شد");
                    return RedirectToAction("Guarnty");
                }
                else
                {
                    TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "قبلا به فاکتور برگشتی تبدیل شده");
                    return RedirectToAction("Guarnty");
                }
            }

            TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "مشکل نرم افزار");
            return RedirectToAction("Guarnty");
        }

        [Route("admin/guranty/return-report")]
        public async Task<IActionResult> ReturnReport(string? startDate = null, string? endDate = null)
        {
            var rep = new RepositoryQuotation(_configuration);
            var model = await rep.GetReturnReport(startDate, endDate);
            if (model == null)
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خواندن گزارش مرجوعی با خطا مواجه شد");

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            return View(model);
        }

        [Route(("admin/InvoiceWarranty/{id}"))]
        public IActionResult InvoiceWarranty(int id)
        {
            var rep = new RepositoryQuotation(_configuration);
            var res = rep.GetQuotationByQuotationId(id);
            return View(res);
        }

        [HttpPost]
        [Route("Quotation/SubmitWarrantyItems")]
        public async Task<IActionResult> SubmitWarrantyItems([FromBody] ViewModelQuotation request)
        {
            var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
            if (request == null || request.QuotationItem == null || !request.QuotationItem.Any())
            {
                return Json(new { success = false, message = "هیچ آیتمی برای ارسال انتخاب نشده است." });
            }

            var rep = new RepositoryQuotation(_configuration);
            var result = await rep.CreateInvoiceFromQuotationWithItems(request.QuotationId, request.QuotationItem, user.Code);

            if (result != null && int.TryParse(result, out var invoiceId))
            {
                return Json(new { success = true, message = "پیش فاکتور مرجوعی با موفقیت به فاکتور برگشتی غیر قابل پذیرش تبدیل شد" });
            }

            return Json(new { success = false, message = result ?? "عملیات با مشکل مواجه شد" });
        }

        #endregion

        #region Quotations

        [Route("admin/quotations")]
        public async Task<IActionResult> Quotation(string? startDate = null, string? endDate = null)
        {
            var rep = new RepositoryQuotation(_configuration);
            var model =   await rep.GetQuotation(startDate, endDate);
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(model);
        }

        [Route("admin/quotations/invoice/{id}")]
        public async Task<IActionResult> QuotationToInvoice(int id)
        {
            var rep = new RepositoryQuotation(_configuration);
            var result = await rep.CreateInvoiceFromQuotation(id);

            if (result != null && int.TryParse(result, out int invoiceId))
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "پیش فاکتور با موفقیت به فاکتور تبدیل شد");
                return RedirectToAction("Quotation");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "قبلا به فاکتور تبدیل شده");
                return RedirectToAction("Quotation");
            }
        }

        [Route("admin/quotations/id/{id}")]
        public IActionResult QuotationDetails(int id)
        {
            var rep = new RepositoryQuotation(_configuration);
            var model = rep.GetQuotationByQuotationId(id);
            return View(model);
        }

        [Route("admin/quotations/delete/{id}")]
        public async Task<IActionResult> DeleteQuotation(int id)
        {
            var rep = new RepositoryQuotation(_configuration);
            var result = await rep.DeleteQuotation(id);

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "پیش فاکتور با موفقیت حذف شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "حذف پیش فاکتور با مشکل مواجه شد");
            }

            return RedirectToAction("Index");
        }


        #endregion

        #region Invoices

        [Route("admin/invoices")]
        public async Task<IActionResult> Invoice(string? startDate = null, string? endDate = null)
        {
            var rep = new RepositoryInvoice(_configuration);
            var model = await rep.GetInvoice(startDate, endDate);

            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            return View(model);
        }

        [HttpGet]
        [Route("admin/invoice/sms/{id}")]
        public async Task<IActionResult> SendSmsForOutInvoice(int id)
        {
            var repInvoice = new RepositoryInvoice(_configuration);
            var mobile = await repInvoice.GetCustomerMobileByInvoiceId(id);
            if (string.IsNullOrEmpty(mobile))
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "شماره موبایل مشتری یافت نشد");
                return RedirectToAction("Invoice");
            }
            var sms = new SmsProviders();
            var smsSent = await sms.Send(
                25021,
                mobile,
                "COMPANYNAME$INVOICEID",
                $"شرکت زانیس${id}"
            );
            if (smsSent.status == "1")
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "پیامک خروج انبار ارسال شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "ارسال پیامک ناموفق بود: " + smsSent.message);
            }
            return RedirectToAction("Invoice");
        }

        [Route("admin/invoice/id/{id}")]
        public async Task<IActionResult> InvoicesDetails(int id)
        {
            var rep = new RepositoryInvoice(_configuration);
            var model = await rep.GetInvoiceByInvoiceId(id);
            return View(model);
        }

        [Route("admin/invoice/{id}")]
        public IActionResult invoicesToInvoice(int id)
        {
            return View();
        }

        [Route("admin/invoice/delete/{id}")]

        public async Task<IActionResult> DeleteInvoice(int id)
        {
            var rep = new RepositoryInvoice(_configuration);
            var result = await rep.DeleteInvoice(id);

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "فاکتور با موفقیت حذف شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "حذف ‌فاکتور با مشکل مواجه شد");
            }

            return RedirectToAction("Index");
        }



        [HttpGet("Print/{id}")]
        public async Task<IActionResult> Print(int id)
        {
            var repo = new RepositoryInvoice(_configuration);
            var invoice = await repo.GetInvoiceByInvoiceId(id);
            if (invoice == null) return NotFound();
            return View("PrintDetails", invoice);
        }


        public async Task<IActionResult> DownloadPdf(int id)
        {
            var repoInvoice = new RepositoryInvoice(_configuration);
            var invoice = await repoInvoice.GetInvoiceByInvoiceId(id);
            if (invoice == null) return NotFound();

            var html = await this.RenderViewAsync("Print", invoice, true);

            var pdfService = new PdfService();
            var pdfBytes = pdfService.GeneratePdf(html);

            return File(pdfBytes, "application/pdf", $"Invoice_{invoice.Number}.pdf");
        }

        #endregion

        #region WarehouseExit

        [Route("admin/warehouse/exit/{id}")]
        public IActionResult WarehouseExit(int id)
        {
            var rep = new RepositoryInvoice(_configuration);
            var res = rep.GetInvoiceWareHouse(id);
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTracking(string trackingNumber, int invoiceId, DateTime trackingDate)
        {
            var modelReceipt = new ViewModelReceipt
            {
                TrackingNumber = trackingNumber,
                TrackingDate = trackingDate
            };
            var model = new ViewModelOrderTracking()
            {
                ViewModelReceipt = modelReceipt,
            };

            var rep = new RepositoryInvoice(_configuration);
            var res = await rep.UpdateTracking(model, invoiceId);

            if (res.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "خروج کالا ثبت شد");
                return RedirectToAction("Invoice");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خروج کالا ثبت نشد");
                return RedirectToAction("Invoice");
            }
        }

        #endregion

        #region Notification

        [Route("admin/notification")]
        public IActionResult Notification()
        {
            var rep = new RepositoryNotification(_configuration);
            var res = rep.GetNotification();
            return View(res);
        }

        [Route("admin/notification/detail/{id}")]
        public IActionResult NotificationDetail(Guid id)
        {
            var rep = new RepositoryNotification(_configuration);
            var res = rep.GetNotificationDetail(id);
            return View(res);
        }

        [Route("admin/add-notification")]
        public IActionResult AddNotification()
        {
            var rep = new RepositoryVendors(_configuration);
            var res = rep.GetVendorsTitle();
            return View(res);
        }

        [HttpPost]
        [Route("admin/CreateNotification/{id}")]
        public async Task<IActionResult> CreateNotification([FromForm] ViewModelNotification value, int? id)
        {
            try
            {
                var rep = new RepositoryNotification(_configuration);
                var res = await rep.CreateNotification(value, id);
                if (res.IsOk)
                {
                    return Json(new { success = true, message = "عملیات با موفقیت انجام شد." });
                }
                else
                {
                    return BadRequest(new { success = false, message = "عملیات با مشکل مواجه شد" });
                }
            }
            catch (Exception e)
            {
                return BadRequest(new { success = false, message = e.Message });
            }
        }

        [Route("admin/notification/delete/{id}")]
        public IActionResult DeleteNotification(Guid id)
        {
            var rep = new RepositoryNotification(_configuration);
            var res = rep.DeleteNotefication(id);
            if (res.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "حذف با موفقیت انجام شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خطا در ثبت : " + res.Message);
            }
            return RedirectToAction("Notification");
        }

        #endregion

        [HttpPost]
        public IActionResult DeleteCustomer(string id)
        {
            try
            {
                var rep = new RepositoryVendors(_configuration);
                var res = rep.DeleteCustomer(id);
                if (res.IsOk)
                {
                    return Json(new { success = true, message = "عملیات با موفقیت انجام شد." });
                }
                else
                {
                    return BadRequest(new { success = false, message = res.Message });
                }
            }
            catch (Exception e)
            {
                return BadRequest(new { success = false, message = e.Message });
            }
        }

        [HttpPost]
        public IActionResult GetLoadBalanceVendor(string code)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = rep.GetBalanceVendor(code);
            return View("P_GetVendorBalanced", res);
        }

        [HttpPost]
        public IActionResult UpdateCreditVendor(string id, string price)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = rep.UpdateCreditMaxVendor(id, price);
            return Ok();
        }


        [Route("admin/customer/edit/{id}")]
        public IActionResult EditCustomer(int id)
        {
            var rep = new RepositoryParty(_configuration);
            var model = rep.GetPartyForVendorWithPartyRef(id.ToString());
            var repLocation = new RepositoryLocation(_configuration);
            var resLocation = repLocation.GetLocation(2, 2);
            var vm = new EditCustomerVm
            {
                PartyList = [model],
                Locations = resLocation
            };
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(ViewModelParty value)
        {
            var rep = new RepositoryParty(_configuration);
            var res = await rep.UpatePartyWithPartyId(value);
            if (res.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "ویرایش با موفقیت انجام شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خطا در ثبت : " + res.Message);
            }

            return Redirect("/admin/customer/edit/" + value.PartyId);
        }

        //
        // [Route("admin/customer/delete/{id}/{dl}")]
        // public async Task<IActionResult> DeleteCustomer(int id, int dl)
        // {
        //     var rep = new RepositoryParty(_configuration);
        //     var res = await rep.DeletePartyWithPartyId(id, dl);
        //     if (res.IsOk)
        //     {
        //         TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "ویرایش با موفقیت انجام شد");
        //     }
        //     else
        //     {
        //         TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خطا در ثبت : " + res.Message);
        //     }
        //
        //     return Redirect("/admin/customer");
        // }



        [Route("admin/customer/ok/{id}")]
        public async Task<IActionResult> OkCustomer(int id)
        {
            var rep = new RepositoryVendors(_configuration);
            var res = await rep.OkPartyWithPartyId(id);
            if (res.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", "ثبت با موفقیت انجام شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", "خطا در ثبت : " + res.Message);
            }

            return Redirect("/admin/customer");
        }


        [Route("admin/add-vendor")]
        [HttpGet]
        public async Task<IActionResult> AddVendor()
        {

            var rep = new RepositoryParty(_configuration);
            var res = await rep.GetCustomerGroups();
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVendor(string Name, string lastnameName, string Phone,
            string IdentificationCode, int GroupingID)
        {

            var model = new ViewModelCreateParty
            {
                Name = Name, LastName = lastnameName, Phone = Phone, IdentificationCode = IdentificationCode,
                GroupingID = GroupingID,
                PartyId = 1,
            };
            var rep = new RepositoryParty(_configuration);
            var result = await rep.CreateParty(model);
            if (result.IsOk)
            {
                var party = JsonConvert.DeserializeObject<ViewModelCreateParty>(result.Data.ToString());
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری",
                    "ویزیتور " + party.Name + " " + party.LastName + " با موفقیت ایجاد شد");
                return RedirectToAction("AddVendor");
            }
            else
            {
                TempData["JavaScriptFunction"] =
                    IziToast.Error("پیام های نرم افزاری", "ثبت با خطا مواجه شد : " + result.Message);
                return RedirectToAction("Vendors");
            }
        }


        [Route("admin/open-maps")]
        public IActionResult OpenMaps()
        {
            return View();
        }

        [HttpGet("admin/GetOnlineVendorsMap")]
        public IActionResult GetOnlineVendorsMap()
        {
            var repo = new RepositoryParty(_configuration);
            var model = repo.GetOnlineVendorsLastLocation();
            return Json(model);
        }



        [Route("admin/all-customer")]
        public IActionResult Allcustomer()
        {
            var rep = new RepositoryParty(_configuration);
            var model = rep.GetParty();
            return View(model);
        }

        [Route("admin/customers-delete/{id}")]
        public async Task<IActionResult> DeleteAllCustomer(int id)
        {
            try{
                if (User.Identity is { IsAuthenticated: true })
                {
                    var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
                    if (user != null)
                    {
                        var rep = new RepositoryVendors(_configuration);
                        var result = await rep.DeleteCustomerWithVendor(id);
                        if (result.IsOk)
                        {
                            TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", " مشتری با موفقیت حذف شد");
                            return RedirectToAction("Allcustomer");

                        }
                    }
                }
                return RedirectToAction("Allcustomer");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return View(null);
            }
        }

        [Route("admin/add-customer")]
        [HttpGet]
        public async Task<IActionResult> Addcustomer()
        {

            var rep = new RepositoryParty(_configuration);
            var res = await rep.GetCustomerGroups();
            return View(res);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(string Name, string lastName, string Phone,
            string IdentificationCode, int GroupingID)
        {
            var model = new ViewModelCreateParty
            {
                Name = Name,
                LastName = lastName,
                Phone = Phone,
                IdentificationCode = IdentificationCode,
                GroupingID = GroupingID,
                PartyId = 1,
            };
            var rep = new RepositoryVendors(_configuration);
            var result = await rep.CreateCustomer(model);
            if (result.IsOk)
            {
                var party = JsonConvert.DeserializeObject<ViewModelCreateParty>(result.Data.ToString());
                TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری",
                    "مشتری " + party.Name + " " + party.LastName + " با موفقیت ایجاد شد");
                return RedirectToAction("Addcustomer");
            }
            else
            {
                TempData["JavaScriptFunction"] =
                    IziToast.Error("پیام های نرم افزاری", "ثبت با خطا مواجه شد : " + result.Message);
                return RedirectToAction("Customer");
            }

        }



       

        [Route("admin/visit-customer-tracking/{code}")]
        public async Task<IActionResult> MyCustomerTracking(string code, string type = "all", string? startDate = null, string? endDate = null)
        {
            var repParty = new RepositoryParty(_configuration);
            var resParty = await repParty.GetPartyForVendorWithVendorRef(code, type, startDate, endDate);

            ViewBag.SelectedType = type?.ToLower() ?? "all";
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            using var connection = new SqlConnection(Connection.GetSepidar());
            var result = connection.QueryFirstOrDefault(
                "SELECT Title FROM ACC.Dl WHERE Code = @Code",
                new { Code = code });

            ViewBag.FullName = result?.Title;

            return View(resParty);
        }











        [Route("admin/visit-customer-tracking-in-map/{code}")]
        public async Task<IActionResult> MyCustomerTrackingInMap(string code, string type = "all", string? startDate = null, string? endDate = null)
        {
            var repParty = new RepositoryParty(_configuration);
            var resParty = await repParty.GetPartyForVendorWithVendorRef(code, type, startDate, endDate);

            ViewBag.SelectedType = type?.ToLower() ?? "all";
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;

            using var connection = new SqlConnection(Connection.GetSepidar());
            var result = connection.QueryFirstOrDefault(
                "SELECT Title FROM ACC.Dl WHERE Code = @Code",
                new { Code = code });

            ViewBag.FullName = result?.Title;

            return View(resParty);
        }










        [Route("admin/Other-visits/{partyId}")]
        public async Task<IActionResult> OtherVisitHistory(int partyId, string type = "all")
        {
            var repParty = new RepositoryParty(_configuration);
            var customer = await repParty.OtherVisitHistory(partyId, type);

            ViewBag.SelectedType = type?.ToLower() ?? "all";

            if (customer == null)
                return NotFound();

            return View(customer);
        }




        [Route(("admin/user-profile"))]
        public IActionResult UserProfile()
        {
            //  var repuser= new RepositoryParty(_configuration);

            return View();
        }

        public IActionResult users()
        {
            return View();
        }

        [Route(("admin/user-activity"))]
        public IActionResult Useractivity()
        {
            //  var repuser= new RepositoryParty(_configuration);

            return View();
        }


        [Route(("admin/deposit"))]
        public IActionResult Deposit()
        {
            return View();
        }

        [Route(("admin/deposit/pos"))]
        public IActionResult DepositPos()
        {
            var rep = new RepositoryDeposit(_configuration);
            var res = rep.GetDepositPos();
            return PartialView("P_Load_Deposit_Pos",res);
        }

        [Route(("admin/deposit/cheque"))]
        public IActionResult DepositCheque()
        {
            var rep = new RepositoryDeposit(_configuration);
            var res = rep.GetDepositCheque();
            return PartialView("P_Load_Deposit_Cheque", res);
        }

        [Route(("admin/deposit/bank-transfer"))]
        public IActionResult DepositBankTransfer()
        {
            var rep = new RepositoryDeposit(_configuration);
            var res = rep.GetDepositBankTransfer();
            return PartialView("P_Load_Deposit_BankTransfer", res);
        }

        [Route(("admin/deposit/transfer"))]
        public IActionResult DepositTransfer()
        {
            var rep = new RepositoryDeposit(_configuration);
            var res = rep.GetDepositTransfer();
            return PartialView("P_Load_Deposit_Transfer", res);
        }

        [Route(("admin/deposit/file/{id}"))]
        public IActionResult DepositFile(int id)
        {
            var rep = new RepositoryDeposit(_configuration);
            var res = rep.GetDepositFile(id);
            return View(res);
        }
        [Route(("admin/deposit/delete/{id:int}"))]
        public async Task<IActionResult> DepositDelete(int id)
        {
            try
            {
                if (User.Identity is { IsAuthenticated: true })
                {
                    var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
                    if (user != null)
                    {
                        var rep = new RepositoryDeposit(_configuration);
                        var result = await rep.DeleteDeposit(id);
                        if (result.IsOk)
                        {
                            TempData["JavaScriptFunction"] = IziToast.Success("پیام های نرم افزاری", " ویزیتور با موفقیت حذف شد");
                        }
                        else
                        {
                            TempData["JavaScriptFunction"] = IziToast.Error("پیام های نرم افزاری", " عملیات با موفقیت حذف شد");
                        }

                        return RedirectToAction("Deposit");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return View(null);
            }

            return RedirectToAction("Deposit"); ;
        }


        [Route("admin/menu-accses")]
        public async Task<IActionResult> MenuAccses()
        {
            var rep = new RepositoryMenu();
            var resAdminUser = await rep.GetAdminUsers();
            var resMenu = rep.GetMenuForAccses();
            var resRoles = rep.GetRoles();
            var resUser = rep.GetUserForAccses();

            var model = new ViewModelRoleMenu
            {
                UserWithRoles = resAdminUser?.UserWithRoles ?? new List<ViewModelUserWithRole>(),
                Menus = resMenu ?? new List<ViewModelMenu>(),
                Roles = resRoles ?? new List<ViewModelRole>(),
                Users = resUser ?? new List<ViewModelUser>()
            };

            return View(model);
        }

        [HttpPost]
        [Route("admin/role/assign")]
        public async Task<IActionResult> AssignRole([FromBody] ViewModelAssignRoleRequest request)
        {
            var rep = new RepositoryMenu();
            var user = JsonConvert.DeserializeObject<ViewModelParty>(User.Identity.Name);
            var result = await rep.AssignRole(request, user?.Code!);

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "نقش با موفقیت ثبت شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "عملیات با مشکل مواجه شد");
            }

            return RedirectToAction("MenuAccses");
        }

        [HttpGet]
        [Route("admin/role/menus/{roleRef}")]
        public async Task<IActionResult> GetMenusByRole(Guid roleRef)
        {
            var rep = new RepositoryMenu();
            var menuIds = await rep.GetMenuIdsByRole(roleRef);
            return Json(menuIds);
        }

        [HttpPost]
        [Route("admin/role/update-access")]
        public async Task<IActionResult> UpdateRoleAccess([FromBody] ViewModelUpdateRoleAccessRequest request)
        {
            var rep = new RepositoryMenu();
            var result = await rep.UpdateRoleAccess(request);

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "دسترسی نقش با موفقیت به‌روزرسانی شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "عملیات با مشکل مواجه شد");
            }
            return RedirectToAction("MenuAccses");
        }

        [HttpPost]
        [Route("admin/role/create")]
        public async Task<IActionResult> CreateRole([FromBody] ViewModelCreateRoleRequest request)
        {
            var rep = new RepositoryMenu();
            var result = await rep.CreateRole(request);

            if (result.IsOk)
            {
                TempData["JavaScriptFunction"] = IziToast.Success("موفق", "نقش با موفقیت ثبت شد");
            }
            else
            {
                TempData["JavaScriptFunction"] = IziToast.Error("خطا", "عملیات با مشکل مواجه شد");
            }
            return RedirectToAction("MenuAccses");
        }

        [AllowAnonymous] 
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
