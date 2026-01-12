using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using Aruba.Workflow.Cloud.Common;
using System.Collections.Generic;

namespace Aruba.Workflow.Cloud
{
	public class OPSaveOrderCloud : OperationBase<DTO.CloudOrder, ReadModel.CloudOrderResult, NullWorkflowOperationValidator<DTO.CloudOrder>>
	{
		public override bool CanReverse { get { return true; } }
		public override bool CanRetry { get { return true; } }

		public OPSaveOrderCloud(DTO.CloudOrder parameter) : base(parameter) { }

		public override void Run()
		{
			var modelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
			var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
			var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
			var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
			var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
			var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
			var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
			var commModelInterface = new COMM_ModelInterface(UserContext);
			var paymentModelInterface = new Payment_ModelInterface(UserContext);

			// Check CompanyID e ParentCompanyID: viene fatto qui perché condizionerà la SalesArea!
			// Il check viene eseguito solo se entrambi i parametri sono nulli:
			if (!Parameter.CloudCompanyID.HasValue && !Parameter.CloudParentCompanyID.HasValue)
			{
				var userInfo = readModelInterface.GetCustomerCloudDetails(Parameter.Login).Result;
				Parameter.CloudCompanyID = userInfo.CompanyId;
				Parameter.CloudParentCompanyID = userInfo.ParentCompanyId;
			}


			// Get sales Area
			var salesAreaId = Parameter.IdAreaVendita;
			if (salesAreaId == null)
			{
				// Hard Coded default salesAreaName
				var salesAreaName = "Cloud Computing";

				// try to get SalesAreaName of company
				var companySalesAreaId = Parameter.CloudParentCompanyID ?? Parameter.CloudCompanyID;
				var companySalesAreaName = ConfigurationManager.AppSettings[string.Format("Cloud.SalesAreaName_{0}", companySalesAreaId)];

				if (!string.IsNullOrWhiteSpace(companySalesAreaName))
				{
					salesAreaName = companySalesAreaName;
				}
				else
				{
					// try to get default salesAreaName
					var defaultSalesAreaName = ConfigurationManager.AppSettings["Cloud.SalesAreaName"];
					if (!string.IsNullOrWhiteSpace(defaultSalesAreaName))
					{
						salesAreaName = defaultSalesAreaName;
					}
				}

				salesAreaId = technoCommReadModelInterface.GetSalesAreaIdByName(salesAreaName);
			}


			var tableNameLink = ConfigurationManager.AppSettings["Cloud.TableNameLink"];//  "CloudComputing";            
			var cloudCategoryCode = ConfigurationManager.AppSettings["Cloud.CategoryCode"]; // "CLOUD";            
			var cloudDiscountProductCode = ConfigurationManager.AppSettings["Cloud.DiscountProductCode"]; // "CLC_DISCOUNT";
			int defaultDiscount = Convert.ToInt32(ConfigurationManager.AppSettings["Cloud.ResellerDefaultDiscount"]);
			decimal tresholdCredit = Convert.ToDecimal(ConfigurationManager.AppSettings.Get("Cloud.TresholdCredit"));
			int commitmentAdjustmentArticleID = Convert.ToInt32(ConfigurationManager.AppSettings["FlexibleContracts.CommitmentAdjustmentArticleID"]);

			int defaultPaymentType = (int)ArubaPaymentTypes.CartaDiCredito;

			// Take principal article cloud
			var articleOrderCloudId = commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(cloudCategoryCode);
			if (!articleOrderCloudId.HasValue)
			{
				throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PRINCIPALARTICLEID_MAPPING_NOT_FOUND.AddPar(cloudCategoryCode));
			}

			// Take technorailId for CloudCreditProductCode
			var articleOrderItemIdCloud = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(Parameter.RechargeCreditProductCode);
			if (!articleOrderItemIdCloud.HasValue)
			{
				throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDIT_ARTICLEID_MAPPING_NOT_FOUND.AddPar(Parameter.RechargeCreditProductCode));
			}

			// Take technorailId for CloudDiscountProductCode
			var articleOrderItemDiscountCloudId = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(cloudDiscountProductCode);
			if (!articleOrderItemDiscountCloudId.HasValue)
			{
				throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_DISCOUNT_ARTICLEID_MAPPING_NOT_FOUND.AddPar(cloudDiscountProductCode));
			}

			var orderDate = DateTime.Now;

			//Set credit
			decimal rechargeCredit = Parameter.RechargeCredit ?? 0;
			decimal discountPrice = 0;

			// Get Anagraphic Data
			var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(Parameter.CustomerID);

			if (anagraphicData == null || anagraphicData.Anagrafica == null)
			{
				throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(Parameter.CustomerID));
			}

			var loginID = commReadModelInterface.GetIDLoginByLogin(Parameter.Login);
			var languageCode = anagraphicData.DatiAggiuntivi != null ? anagraphicData.DatiAggiuntivi.CommLanguage : "it";

			// Test CustomerId
			var customerIdTest = technoCustReadModelInterface.GetAnagrficaIDByLogin(Parameter.Login);
			if (!customerIdTest.HasValue || customerIdTest != Parameter.CustomerID)
			{
				throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_VALID);
			}

			// Get VatRate
			ReadModel.VatRateMOSSInternal vatRate;
			if (Parameter.ForceDefaultVatRate.HasValue && Parameter.ForceDefaultVatRate.Value)
				vatRate = commReadModelInterface.GetMOSSVatRateDefault();
			else
				vatRate = commReadModelInterface.GetVatRateForCustomer(Parameter.CustomerID.ToString());

			// Check if is firstOrder
			ReadModel.CloudComputing cloudComputingDetail = null;
			var isCloudFirstOrder = readModelInterface.IsCloudFirstOrderByLoginID(loginID);

			// Check coupon
			ReadModel.CloudCoupon coupon = null;
			if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
			{
				coupon = readModelInterface.GetCloudCoupon(Parameter.VoucherCode);
				if (coupon != null)
				{
					if (coupon.Available == 0)
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_NOT_AVAILABLE.AddPar(coupon.Code));
					}
					else
					{
						//If the Coupon is available, I have to check if the Coupon has been already used by this login(SWPMC-1850):

						bool couponUsed = IsCouponAlreadyUsed(coupon.Code, Parameter.Login);
						if (couponUsed)
						{
							throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_ALREADY_USED.AddPar(coupon.Code, loginID));
						}
					}

					
					if (coupon.CloudCouponTypeID.HasValue && coupon.CloudCouponTypeID.Value == (int)ReadModel.Enums.CloudCouponTypes.PercentagePromotion)
					{
						//Percentage promotion - value must be entire recharge
						rechargeCredit = Parameter.RechargeCredit ?? 0;
					}
					else
					{
						//if here, no problems about voucher:
						rechargeCredit = coupon.Value;
					}

				}
			}


			// Check FiendCode
			int? friendCodeId = null;
			if (!string.IsNullOrEmpty(Parameter.FriendCode) && isCloudFirstOrder)
			{
				var friendCode = readModelInterface.GetCloudFriendCodeValidity(Parameter.FriendCode);

				// If not found frindCode allow saveOrder
				if (friendCode != null && friendCode.IsFriendCodeValid == false)
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_INVALID_FRIENDCODE.AddPar(Parameter.FriendCode));
				}
				else
				{
					friendCodeId = friendCode.FriendCodeID;
				}
			}

			using (var transation = new TransactionScope())
			{
				// ----------------------------------------------------------------------------
				// --------------------Cloud Computing-----------------------------------------
				// ----------------------------------------------------------------------------
				var bloccoFatturazione = false;
				int cloudComputingId;
				if (isCloudFirstOrder)
				{
					// FirstOrder
					var cloudComputingToInsert = new DTO.CloudComputing();
					cloudComputingToInsert.IDLogin = loginID;
					cloudComputingToInsert.ServiceState = CloudServiceState.WaitingForPayment;
					cloudComputingToInsert.ThresholdAlertSMS = tresholdCredit;
					cloudComputingToInsert.LanguageCode = languageCode;
					cloudComputingToInsert.SMSAlert = false;
					cloudComputingToInsert.CompanyID = Parameter.CloudCompanyID;
					cloudComputingToInsert.ParentCompanyID = Parameter.CloudParentCompanyID;

					// set FriendCode data
					if (friendCodeId.HasValue)
					{
						cloudComputingToInsert.FriendCodeID = friendCodeId;
						cloudComputingToInsert.GeneratedFriendCoupon = false;
					}

					if (Parameter.ResellerInfo != null)
					{
						cloudComputingToInsert.UserType = CloudComputingUserType.Reseller;

						cloudComputingToInsert.ResellerName = Parameter.ResellerInfo.ResellerName;
						cloudComputingToInsert.ResellerTag = Parameter.ResellerInfo.ResellerTag;

						if (Parameter.ResellerInfo.PaymentTypeIdFido.HasValue)
						{
							ArubaPaymentTypes paymentTypeFido;
							if (!Enum.TryParse(Parameter.ResellerInfo.PaymentTypeIdFido.Value.ToString(), true, out paymentTypeFido))
							{
								throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_WRONG_PAYMENTTYPE.AddPar(Parameter.ResellerInfo.PaymentTypeIdFido.Value));
							}

							cloudComputingToInsert.PaymentTypeId = Parameter.ResellerInfo.PaymentTypeIdFido;
						}
					}
					else
					{
						cloudComputingToInsert.UserType = CloudComputingUserType.User;
					}

					cloudComputingId = modelInterface.InsertCloudComputing(cloudComputingToInsert);

				}
				else
				{
					//Renew
					cloudComputingDetail = readModelInterface.GetActiveCloudComputing(loginID);
					cloudComputingId = cloudComputingDetail.IDCloudComputing;
					bloccoFatturazione = readModelInterface
						.GetBloccoFatturazione(cloudComputingDetail.UserID.GetValueOrDefault(), null)
						.GetValueOrDefault();
				}


				//----------------------------------------------------------------------------
				//------------------------Discounts-------------------------------------------
				//----------------------------------------------------------------------------
				if (Parameter.UserType == CloudComputingUserType.Reseller && Parameter.ResellerInfo != null)
				{
					var discounts = readModelInterface.GetActiveCloudDiscounts(Parameter.CustomerID);

					if (!discounts.Any())
					{
						var discount = Parameter.ResellerInfo.Discount ?? defaultDiscount;

						var discountToInsert = new DTO.CloudDiscount()
						{
							CustomerId = Parameter.CustomerID,
							InsertDate = DateTime.Now,
							MinThreshold = 0,
							PercentValue = discount
						};

						modelInterface.InsertCloudDiscount(discountToInsert);
					}

				}


				//----------------------------------------------------------------------------
				//--------------------------Order---------------------------------------------
				//----------------------------------------------------------------------------                
				var orderInsertedId = 0;
				//Tab Ordini
				//TODO insert VatRateID
				var orderToInsert = new DTO.ArubaOrder()
				{
					ArticleID = articleOrderCloudId.Value,
					CustomerID = Parameter.CustomerID,
					IpAddress = ClientIP,
					RivAna = Parameter.IdRivAna ?? 230,
					OrderDate = orderDate,
					PaymentType = defaultPaymentType.ToString(),
					VatRateCode = vatRate.VatRateCode
				};

				var orderInsertedResult = technoCommModelInterface.InsertOrder(orderToInsert);
				if (orderInsertedResult.ReturnValue > 0)
				{
					orderInsertedId = orderInsertedResult.ReturnValue;
				}
				else
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_INSERT_FAILED.AddPar(orderInsertedResult.DescErrore));
				}
				var extraCredit = technoCommReadModelInterface.Get_CloudArticoliCreditoExtra_ByID(articleOrderItemIdCloud.ToString());

				//Tab OrdiniCloud
				var cloudComputingOrderDetail = new DTO.CloudComputingOrderDetail()
				{
					IsFirstOrder = isCloudFirstOrder,
					OrderDate = DateTime.Now,
					OrderId = orderInsertedId,
					RechargePrice = rechargeCredit + ((extraCredit?.CreditoExtra != null) ? extraCredit.CreditoExtra.Value : 0),
					VoucherCode = Parameter.VoucherCode,
					VoucherId = null //Use the code
				};
				var orderdetailCloudId = modelInterface.InsertCloudOrderDetail(cloudComputingOrderDetail);
				if (orderdetailCloudId <= 0)
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_INSERT_FAILED.AddPar(orderInsertedResult.DescErrore));
				}


				//----------------------------------------------------------------------------
				//---------------------Order-Items--------------------------------------------
				//----------------------------------------------------------------------------                

				var orderItem = new DTO.ArubaOrderItem()
				{
					OrderID = orderInsertedId,
					AnagFatID = 0,
					ArticleID = articleOrderItemIdCloud,
					Price = rechargeCredit,
					Duration = 0,
					FuturePrice = null,
					LinkID = cloudComputingId,
					SaleAreaID = salesAreaId,
					TableNameLink = tableNameLink,
					AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
					Quantity = 1,
					DismissFlag = false,
					EvadedFlag = false,
					Renew = 0,
					InvoiceClosedFlag = false,
					ModifyType = 0,
					SaleTypeID = 2, //AttivazioneServizioAcquistato
					LooseCreditFlag = false,
					PaymentTypeId = defaultPaymentType
				};

				var itemInsertedId = 0;
				var itemInserted = technoCommModelInterface.InsertItem(orderItem);
				if (itemInserted.ReturnValue > 0)
				{
					itemInsertedId = itemInserted.ReturnValue;
				}
				else
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ITEM_INSERT_FAILED.AddPar(itemInserted.DescErrore));
				}

				//----------------------------------------------------------------------------
				//---------------------Discount for percentage coupon-------------------------
				//---------------------------------------------------------------------------- 
				if (coupon != null &&
					coupon.CloudCouponTypeID.HasValue &&
					coupon.CloudCouponTypeID.Value == (int)ReadModel.Enums.CloudCouponTypes.PercentagePromotion)
				{
					var price = Parameter.RechargeCredit ?? 0;
					var discountPercent = Math.Min(Math.Max(coupon.Value, 0), 100);
					discountPrice = -price * (discountPercent / 100);

					var orderItemDiscount = new DTO.ArubaOrderItem()
					{
						OrderID = orderInsertedId,
						AnagFatID = 0,
						ArticleID = articleOrderItemDiscountCloudId,
						Price = discountPrice,
						Duration = 0,
						FuturePrice = null,
						LinkID = cloudComputingId,
						SaleAreaID = salesAreaId,
						TableNameLink = tableNameLink,
						AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
						Quantity = 1,
						DismissFlag = false,
						EvadedFlag = false,
						Renew = 0,
						InvoiceClosedFlag = false,
						ModifyType = 0,
						SaleTypeID = 2, //AttivazioneServizioAcquistato
						LooseCreditFlag = false,
						PaymentTypeId = defaultPaymentType
					};

					var retOrderItemDiscount = technoCommModelInterface.InsertItem(orderItemDiscount);

					if (retOrderItemDiscount.ReturnValue <= 0)
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ITEM_DISCOUNT_INSERT_FAILED.AddPar(retOrderItemDiscount.DescErrore));
					}
				}


				if (Parameter.CommitmentAdjustment > decimal.Zero)
				{
					var additionalItem = new DTO.ArubaOrderItem()
					{
						OrderID = orderInsertedId,
						AnagFatID = 0,
						ArticleID = commitmentAdjustmentArticleID,
						Price = Parameter.CommitmentAdjustment,
						Duration = 0,
						FuturePrice = null,
						LinkID = cloudComputingId,
						SaleAreaID = salesAreaId,
						TableNameLink = tableNameLink,
						AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
						Quantity = 1,
						DismissFlag = false,
						EvadedFlag = false,
						Renew = 0,
						InvoiceClosedFlag = false,
						ModifyType = 0,
						SaleTypeID = 2, //AttivazioneServizioAcquistato
						LooseCreditFlag = false,
						PaymentTypeId = defaultPaymentType
					};

					var additionalItemInserted = technoCommModelInterface.InsertItem(additionalItem);
					if (additionalItemInserted.ReturnValue <= 0)
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ITEM_INSERT_FAILED.AddPar(additionalItemInserted.DescErrore));
					}
				}

				if (bloccoFatturazione)
				{
					modelInterface.SetFlagFatturaChiusura(orderInsertedId, true);
				}

				//----------------------------------------------------------------------------
				//---------------Billing and Owner Data---------------------------------------
				//----------------------------------------------------------------------------
				if (isCloudFirstOrder)
				{
					//Insert Invoice data
					var billingDataId = 0;
					DTO.ServiceBillingData billingData = null;
					if (Parameter.ResellerOwnerData != null)
					{
						billingData = new DTO.ServiceBillingData
						{
							VatNumber = Parameter.ResellerOwnerData.VatNumber,
							Address = Parameter.ResellerOwnerData.Address,
							City = Parameter.ResellerOwnerData.City,
							Country = Parameter.ResellerOwnerData.Country,
							CustomerId = Parameter.CustomerID,
							Email = Parameter.ResellerOwnerData.Email,
							DocumentNumber = Parameter.ResellerOwnerData.DocumentNumber,
							FaxNumber = Parameter.ResellerOwnerData.FaxNumber,
							FiscalCode = Parameter.ResellerOwnerData.FiscalCode,
							Name = Parameter.ResellerOwnerData.Name,
							PhoneNumber = Parameter.ResellerOwnerData.Name,
							Province = Parameter.ResellerOwnerData.Province,
							Surname = Parameter.ResellerOwnerData.Surname,
							UserTypeIdIn = Parameter.ResellerOwnerData.UserTypeIdIn,
							ZipCode = Parameter.ResellerOwnerData.ZipCode
						};
					}
					else
					{
						billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);
					}

					var retBillingData = technoCommModelInterface.InsertServiceBillingData(billingData);
					if (retBillingData.ReturnValue > 0)
					{
						billingDataId = retBillingData.ReturnValue;
					}
					else
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore));
					}

					//Insert Owner data
					var ownerDataId = 0;
					DTO.ServiceOwnerData ownerData = null;
					if (Parameter.ResellerOwnerData != null)
					{
						ownerData = Parameter.ResellerOwnerData;
					}
					else
					{
						ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);
					}
					var retOwnerData = technoCommModelInterface.InsertServiceOwnerData(ownerData);
					if (retOwnerData.ReturnValue > 0)
					{
						ownerDataId = retOwnerData.ReturnValue;
					}
					else
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore));
					}

					//Insert correlation
					var correlationServiceData = new DTO.CorrelationServiceData()
					{
						ServiceBillingDataId = billingDataId,
						ServiceOwnerDataId = ownerDataId,
						ServiceTabId = cloudComputingId,
						ServiceTabName = tableNameLink
					};
					var retCorrelationServiceData = technoCommModelInterface.InsertCorrelationServiceData(correlationServiceData);

					if (retCorrelationServiceData.ReturnValue <= 0)
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
					}

				}
				else
				{
					//Update Billing Data
					var billingDataOld = technoCommReadModelInterface.GetBillingData(cloudComputingId, tableNameLink);
					if (billingDataOld != null)
					{
						//Update Invoice data                    
						var billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);
						billingData.BillingDataId = billingDataOld.BillingDataId;
						var retBillingData = technoCommModelInterface.UpdateServiceInvoiceData(billingData);

						if (retBillingData.ReturnValue <= 0)
						{
							throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_UPDATE_FAILED.AddPar(retBillingData.DescErrore));
						}

					}

					//Update Owner data
					var ownerDataOld = technoCommReadModelInterface.GetOwnerData(cloudComputingId, tableNameLink);

					if (ownerDataOld != null)
					{
						DTO.ServiceOwnerData ownerData = null;
						if (Parameter.ResellerOwnerData != null)
						{
							ownerData = Parameter.ResellerOwnerData;
						}
						else
						{
							ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);
						}
						ownerData.OwnerDataId = ownerDataOld.OwnerDataId;
						ownerData.FlagValidatedDoc = ownerDataOld.FlagValidatedDoc;
						ownerData.DateValidatedDoc = ownerDataOld.DateValidatedDoc;
						var retOwnerData = technoCommModelInterface.UpdateServiceOwnerData(ownerData);

						if (retOwnerData.ReturnValue <= 0)
						{
							throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_UPDATE_FAILED.AddPar(retOwnerData.DescErrore));
						}
					}

				}

				//----------------------------------------------------------------------------
				//----------------------------Discounts---------------------------------------
				//----------------------------------------------------------------------------
				if (Parameter.NoDiscount == false && coupon == null)
				{
					var bestDiscount = readModelInterface.GetBestActiveCloudDiscount(Parameter.CustomerID, rechargeCredit);

					if (bestDiscount != null && bestDiscount.PercentValue > 0)
					{
						discountPrice = -rechargeCredit * (bestDiscount.PercentValue / 100);

						var orderItemDiscount = new DTO.ArubaOrderItem()
						{
							OrderID = orderInsertedId,
							AnagFatID = 0,
							ArticleID = articleOrderItemDiscountCloudId,
							Price = discountPrice,
							Duration = 0,
							FuturePrice = null,
							LinkID = cloudComputingId,
							SaleAreaID = salesAreaId,
							TableNameLink = tableNameLink,
							AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
							Quantity = 1,
							DismissFlag = false,
							EvadedFlag = false,
							Renew = 0,
							InvoiceClosedFlag = false,
							ModifyType = 0,
							SaleTypeID = 2, //AttivazioneServizioAcquistato
							LooseCreditFlag = false,
							PaymentTypeId = defaultPaymentType
						};

						var retOrderItemDiscount = technoCommModelInterface.InsertItem(orderItemDiscount);

						if (retOrderItemDiscount.ReturnValue <= 0)
						{
							throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_ITEM_DISCOUNT_INSERT_FAILED.AddPar(retOrderItemDiscount.DescErrore));
						}

					}

				}

				//----------------------------------------------------------------------------
				//----------------------------Recharge Details--------------------------------
				//----------------------------------------------------------------------------
				var cloudRechargeDetail = new DTO.CloudRechargeDetail()
				{
					CloudRechargeState = CloudRechargeState.WaitForPayment,
					IdItem = itemInsertedId,
					IdCloudComputing = cloudComputingId
				};
				var rechargeDetailId = modelInterface.InsertCloudRechargeDetail(cloudRechargeDetail);
				if (rechargeDetailId <= 0)
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_RECHARGE_DETAIL_INSERT_FAILED);
				}


				//----------------------------------------------------------------------------
				//----------------------------Decrease Coupon---------------------------------
				//----------------------------------------------------------------------------

				//Check if is >0 because if Available is = -1 -> unlimited
				if (coupon != null && coupon.Available > 0)
				{
					try
					{
						modelInterface.DecreaseCoupon(coupon.Code);
					}
					catch (Exception)
					{
						throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_NOT_AVAILABLE.AddPar(coupon.Code));
					}
				}

				//----------------------------------------------------------------------------
				//--------------------------Complete transaction------------------------------
				//----------------------------------------------------------------------------
				transation.Complete();

				Result = new ReadModel.CloudOrderResult()
				{
					OrderID = orderInsertedId,
					SendMail = Parameter.SendMail ?? false,
					OrderDate = orderDate,
					ServiceID = cloudComputingId,
					TotalRecharge = rechargeCredit,
					TotalDiscount = (discountPrice * -1),
					IsFirstOrder = isCloudFirstOrder,
					CouponUsed = coupon != null ? coupon.Code : null,
					VatRate = vatRate.Rate
				};

			}

			//Insert order token MOSS
			commModelInterface.InsertMOSSOrder(new DTO.MOSSOrder()
			{
				OrderId = Result.OrderID,
				Token = vatRate.Token
			});

			//----------------------------------------------------------------------------
			//----------------------------Payment-----------------------------------------
			//----------------------------------------------------------------------------
			//If coupon, and its type is not valued or is PercentagePromotion type,
			//will not perform the automatic payment
			if (coupon != null && 
				(!coupon.CloudCouponTypeID.HasValue || (coupon.CloudCouponTypeID.HasValue && 
				coupon.CloudCouponTypeID != (int)ReadModel.Enums.CloudCouponTypes.PercentagePromotion)))
			{
				var arubaPayment = new DTO.ArubaPayment()
				{
					OrderIds = new List<string> { Result.OrderID.ToString() },
					Price = coupon.Value,
					SendMail = false,
					PaymentType = ArubaPaymentTypes.Credito
				};

				var resultPayment = paymentModelInterface.SetArubaPayment(arubaPayment);
				if (resultPayment.ReturnValue < 0)
				{
					throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_PAYMENT_FAILED.AddPar(resultPayment.DescErrore));
				}
				else
				{
					paymentModelInterface.SetOrderBilled(new Business.DTO.OrderBilled()
					{
						OrderId = Result.OrderID,
						PaymentId = resultPayment.ReturnValue
					});
				}

				//Add note
				technoCommModelInterface.AddOrUpdateServiceNotes(new DTO.ServiceNote()
				{
					ServiceId = Result.ServiceID.Value,
					Text = string.Format("Ordine {0} DEMO", Result.OrderID),
					ServiceTableName = tableNameLink,
					Operator = "aruba\\onearchitecture"
				});

			}

			//----------------------------------------------------------------------------
			//----------------------------Contact Data------------------------------------
			//----------------------------------------------------------------------------
			if (!isCloudFirstOrder)
			{
				if (anagraphicData.Anagrafica.Cell != null)
				{
					try
					{
						modelInterface.SaveUserContacts(cloudComputingDetail.UserID.Value, CloudContactType.MobileNumber, anagraphicData.Anagrafica.Cell);
					}
					catch { }
				}

				if (anagraphicData.Anagrafica.Email != null)
				{
					try
					{
						modelInterface.SaveUserContacts(cloudComputingDetail.UserID.Value, CloudContactType.Email, anagraphicData.Anagrafica.Email);
					}
					catch { }

				}
			}

		}

		private bool IsCouponAlreadyUsed(string voucher, string userLogin)
		{
			var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
			bool result = false;
			var orders = readModelInterface.GetOrdersIntranet(
				orderId: null,
				serviceStatus: null,
				paymentStatus: null,
				fromDate: null,
				toDate: null,
				login: userLogin,
				name: string.Empty,
				surname: string.Empty,
				businessName: string.Empty,
				vatNumber: string.Empty,
				email: string.Empty,
				taxCode: string.Empty,
				userId: null,
				account: null,
				country: string.Empty,
				voucherCode: voucher,
				orderStatus: null,
				isFirstOrder: null,
				orderType: null,
				companyId: null,
				salesArea: null,
				isAutoRecharge: null,
				currentPage: null,
				pageSize: null,
				userIds: null
				);
			if (orders.TotRec > 0)
			{
				var searchOrder = orders.IntranetOrderList.Where(x => x.StatoOrdine != (int)OrderStatus.Cancelled && !CloudConfig.IgnoreAlreadyUsedCouponCodes.Contains(x.VoucherCode));
				if (searchOrder.Count() > 0)
				{
					result = true;
				}
			}

			return result;
		}

		public override void Reverse()
		{

		}

	}
}
