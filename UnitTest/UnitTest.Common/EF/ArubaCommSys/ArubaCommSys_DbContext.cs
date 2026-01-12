namespace UnitTest.Common.EF.ArubaCommSys
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class ArubaCommSys_DbContext : DbContext
    {
        public ArubaCommSys_DbContext()
            : base("name=ArubaCommSys")
        {
        }

        public virtual DbSet<COMM_AvailablePaymentTypes> COMM_AvailablePaymentTypes { get; set; }
        public virtual DbSet<COMM_BaseConfigurations> COMM_BaseConfigurations { get; set; }
        public virtual DbSet<COMM_BaseConfigurationsProducts> COMM_BaseConfigurationsProducts { get; set; }
        public virtual DbSet<COMM_BrandProductFamily> COMM_BrandProductFamily { get; set; }
        public virtual DbSet<COMM_Brands> COMM_Brands { get; set; }
        public virtual DbSet<COMM_BrandStatus> COMM_BrandStatus { get; set; }
        public virtual DbSet<COMM_CatalogRules> COMM_CatalogRules { get; set; }
        public virtual DbSet<COMM_CatalogRuleTypes> COMM_CatalogRuleTypes { get; set; }
        public virtual DbSet<COMM_CompanyPaymentConditions> COMM_CompanyPaymentConditions { get; set; }
        public virtual DbSet<COMM_CompanyPaymentTypes> COMM_CompanyPaymentTypes { get; set; }
        public virtual DbSet<COMM_ContractElements> COMM_ContractElements { get; set; }
        public virtual DbSet<COMM_ContractElementsHistory> COMM_ContractElementsHistory { get; set; }
        public virtual DbSet<COMM_ContractElementsServices> COMM_ContractElementsServices { get; set; }
        public virtual DbSet<COMM_ContractElementsServicesHistory> COMM_ContractElementsServicesHistory { get; set; }
        public virtual DbSet<COMM_ContractElementStatus> COMM_ContractElementStatus { get; set; }
        public virtual DbSet<COMM_Contracts> COMM_Contracts { get; set; }
        public virtual DbSet<COMM_ContractsHistory> COMM_ContractsHistory { get; set; }
        public virtual DbSet<COMM_ContractStatus> COMM_ContractStatus { get; set; }
        public virtual DbSet<COMM_Currencies> COMM_Currencies { get; set; }
        public virtual DbSet<COMM_InternalProvisioningParameters> COMM_InternalProvisioningParameters { get; set; }
        public virtual DbSet<COMM_OrderBillingStatus> COMM_OrderBillingStatus { get; set; }
        public virtual DbSet<COMM_OrderCustomerIdentities> COMM_OrderCustomerIdentities { get; set; }
        public virtual DbSet<COMM_OrderElementPrices> COMM_OrderElementPrices { get; set; }
        public virtual DbSet<COMM_OrderElementProvisioningParameters> COMM_OrderElementProvisioningParameters { get; set; }
        public virtual DbSet<COMM_OrderElements> COMM_OrderElements { get; set; }
        public virtual DbSet<COMM_OrderPaymentStatus> COMM_OrderPaymentStatus { get; set; }
        public virtual DbSet<COMM_Orders> COMM_Orders { get; set; }
        public virtual DbSet<COMM_OrderStatus> COMM_OrderStatus { get; set; }
        public virtual DbSet<COMM_ParameterTypes> COMM_ParameterTypes { get; set; }
        public virtual DbSet<COMM_PaymentFile> COMM_PaymentFile { get; set; }
        public virtual DbSet<COMM_PaymentFileStatus> COMM_PaymentFileStatus { get; set; }
        public virtual DbSet<COMM_PaymentFileType> COMM_PaymentFileType { get; set; }
        public virtual DbSet<COMM_PaymentOrders> COMM_PaymentOrders { get; set; }
        public virtual DbSet<COMM_Payments> COMM_Payments { get; set; }
        public virtual DbSet<COMM_PaymentStatus> COMM_PaymentStatus { get; set; }
        public virtual DbSet<COMM_PaymentTypes> COMM_PaymentTypes { get; set; }
        public virtual DbSet<COMM_PeriodTypes> COMM_PeriodTypes { get; set; }
        public virtual DbSet<COMM_PriceListElements> COMM_PriceListElements { get; set; }
        public virtual DbSet<COMM_PriceListElementStatus> COMM_PriceListElementStatus { get; set; }
        public virtual DbSet<COMM_PriceLists> COMM_PriceLists { get; set; }
        public virtual DbSet<COMM_PriceModifierRules> COMM_PriceModifierRules { get; set; }
        public virtual DbSet<COMM_PricingTypes> COMM_PricingTypes { get; set; }
        public virtual DbSet<COMM_ProductBrandOrderIndex> COMM_ProductBrandOrderIndex { get; set; }
        public virtual DbSet<COMM_ProductCategories> COMM_ProductCategories { get; set; }
        public virtual DbSet<COMM_ProductCategoryBrandOrderIndex> COMM_ProductCategoryBrandOrderIndex { get; set; }
        public virtual DbSet<COMM_ProductFamily> COMM_ProductFamily { get; set; }
        public virtual DbSet<COMM_ProductFamilyCategory> COMM_ProductFamilyCategory { get; set; }
        public virtual DbSet<COMM_ProductFeatures> COMM_ProductFeatures { get; set; }
        public virtual DbSet<COMM_Products> COMM_Products { get; set; }
        public virtual DbSet<COMM_ProductsPrevisioningTypes> COMM_ProductsPrevisioningTypes { get; set; }
        public virtual DbSet<COMM_ProductTechnorailBundleMappings> COMM_ProductTechnorailBundleMappings { get; set; }
        public virtual DbSet<COMM_ProductTechnorailSingleMappings> COMM_ProductTechnorailSingleMappings { get; set; }
        public virtual DbSet<COMM_ProductTechnorailSingleMappingTypes> COMM_ProductTechnorailSingleMappingTypes { get; set; }
        public virtual DbSet<COMM_ProductVariant> COMM_ProductVariant { get; set; }
        public virtual DbSet<COMM_SignalledPayments> COMM_SignalledPayments { get; set; }
        public virtual DbSet<COMM_SignalledPaymentStatus> COMM_SignalledPaymentStatus { get; set; }
        public virtual DbSet<COMM_UnitsOfMeasurement> COMM_UnitsOfMeasurement { get; set; }
        public virtual DbSet<COMM_VatRate> COMM_VatRate { get; set; }
        public virtual DbSet<CUST_Cities> CUST_Cities { get; set; }
        public virtual DbSet<CUST_CompatibilityLevels> CUST_CompatibilityLevels { get; set; }
        public virtual DbSet<CUST_Countries> CUST_Countries { get; set; }
        public virtual DbSet<CUST_CustomerNotes> CUST_CustomerNotes { get; set; }
        public virtual DbSet<CUST_OwnerTypes> CUST_OwnerTypes { get; set; }
        public virtual DbSet<CUST_Preferences> CUST_Preferences { get; set; }
        public virtual DbSet<CUST_Provinces> CUST_Provinces { get; set; }
        public virtual DbSet<CUST_SubjectIdentities> CUST_SubjectIdentities { get; set; }
        public virtual DbSet<CUST_SubjectIdentityExtensions> CUST_SubjectIdentityExtensions { get; set; }
        public virtual DbSet<CUST_SubjectIdentityLegalTypes> CUST_SubjectIdentityLegalTypes { get; set; }
        public virtual DbSet<CUST_SubjectIdentityTypes> CUST_SubjectIdentityTypes { get; set; }
        public virtual DbSet<CUST_Subjects> CUST_Subjects { get; set; }
        public virtual DbSet<CUST_SubjectsCompanyOptions> CUST_SubjectsCompanyOptions { get; set; }
        public virtual DbSet<CUST_SubjectsStatus> CUST_SubjectsStatus { get; set; }
        public virtual DbSet<CUST_SubjectTypes> CUST_SubjectTypes { get; set; }
        public virtual DbSet<LEGL_ContractContents> LEGL_ContractContents { get; set; }
        public virtual DbSet<LEGL_Contracts> LEGL_Contracts { get; set; }
        public virtual DbSet<LEGL_ContractSignatureRelations> LEGL_ContractSignatureRelations { get; set; }
        public virtual DbSet<LEGL_ContractSignatures> LEGL_ContractSignatures { get; set; }
        public virtual DbSet<LEGL_OperationContracts> LEGL_OperationContracts { get; set; }
        public virtual DbSet<LEGL_ProductContracts> LEGL_ProductContracts { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<SYST_NumeratorComponents> SYST_NumeratorComponents { get; set; }
        public virtual DbSet<SYST_Numerators> SYST_Numerators { get; set; }
        public virtual DbSet<SYST_NumeratorSequences> SYST_NumeratorSequences { get; set; }
        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<COMM_ContractNotes> COMM_ContractNotes { get; set; }
        public virtual DbSet<COMM_ProductBillingMapping> COMM_ProductBillingMapping { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<COMM_AvailablePaymentTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_AvailablePaymentTypes>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_AvailablePaymentTypes>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_BaseConfigurations>()
                .HasMany(e => e.COMM_BaseConfigurationsProducts)
                .WithRequired(e => e.COMM_BaseConfigurations)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .Property(e => e.BrandCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Brands>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Brands>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_BaseConfigurations)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_BrandProductFamily)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_CatalogRules)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_Contracts)
                .WithRequired(e => e.COMM_Brands)
                .HasForeignKey(e => e.SupplierBrandID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_Orders)
                .WithRequired(e => e.COMM_Brands)
                .HasForeignKey(e => e.SellerBrandID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_PriceLists1)
                .WithRequired(e => e.COMM_Brands1)
                .HasForeignKey(e => e.BrandID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_PriceModifierRules)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_ProductBrandOrderIndex)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.COMM_ProductCategoryBrandOrderIndex)
                .WithRequired(e => e.COMM_Brands)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Brands>()
                .HasMany(e => e.CUST_Subjects1)
                .WithOptional(e => e.COMM_Brands1)
                .HasForeignKey(e => e.ParentSubjectBrandId);

            modelBuilder.Entity<COMM_BrandStatus>()
                .HasMany(e => e.COMM_Brands)
                .WithRequired(e => e.COMM_BrandStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_CatalogRuleTypes>()
                .HasMany(e => e.COMM_CatalogRules)
                .WithRequired(e => e.COMM_CatalogRuleTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_CompanyPaymentConditions>()
                .Property(e => e.CompanyPaymentConditionCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_CompanyPaymentConditions>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_CompanyPaymentConditions>()
                .HasMany(e => e.COMM_Orders)
                .WithRequired(e => e.COMM_CompanyPaymentConditions)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_CompanyPaymentTypes>()
                .Property(e => e.PaymentCoordinates)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_CompanyPaymentTypes>()
                .Property(e => e.PaymentTypeSubCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_CompanyPaymentTypes>()
                .HasMany(e => e.COMM_Payments)
                .WithRequired(e => e.COMM_CompanyPaymentTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_CompanyPaymentTypes>()
                .HasMany(e => e.COMM_SignalledPayments)
                .WithRequired(e => e.COMM_CompanyPaymentTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ContractElements>()
                .HasMany(e => e.COMM_ContractElements1)
                .WithOptional(e => e.COMM_ContractElements2)
                .HasForeignKey(e => e.ParentContractElementID);

            modelBuilder.Entity<COMM_ContractElements>()
                .HasMany(e => e.COMM_ContractElementsServices)
                .WithRequired(e => e.COMM_ContractElements)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ContractElementStatus>()
                .HasMany(e => e.COMM_ContractElements)
                .WithRequired(e => e.COMM_ContractElementStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Contracts>()
                .Property(e => e.ContractCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Contracts>()
                .HasMany(e => e.COMM_ContractElements)
                .WithRequired(e => e.COMM_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Contracts>()
                .HasMany(e => e.COMM_ContractNotes)
                .WithRequired(e => e.COMM_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Contracts>()
                .HasMany(e => e.COMM_Orders)
                .WithMany(e => e.COMM_Contracts)
                .Map(m => m.ToTable("COMM_ContractsOrders").MapLeftKey("ContractID").MapRightKey("OrderID"));

            modelBuilder.Entity<COMM_ContractsHistory>()
                .Property(e => e.ContractCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ContractStatus>()
                .HasMany(e => e.COMM_Contracts)
                .WithRequired(e => e.COMM_ContractStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Currencies>()
                .HasMany(e => e.COMM_Payments)
                .WithRequired(e => e.COMM_Currencies)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Currencies>()
                .HasMany(e => e.COMM_PriceLists)
                .WithRequired(e => e.COMM_Currencies)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Currencies>()
                .HasMany(e => e.COMM_SignalledPayments)
                .WithRequired(e => e.COMM_Currencies)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_InternalProvisioningParameters>()
                .Property(e => e.ParameterName)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderBillingStatus>()
                .HasMany(e => e.COMM_Orders)
                .WithRequired(e => e.COMM_OrderBillingStatus)
                .HasForeignKey(e => e.BillingStatusID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_OrderCustomerIdentities>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderCustomerIdentities>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElementPrices>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElementPrices>()
                .Property(e => e.ModiefiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElementProvisioningParameters>()
                .Property(e => e.ParameterName)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElementProvisioningParameters>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElementProvisioningParameters>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElements>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElements>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_OrderElements>()
                .HasMany(e => e.COMM_OrderElementPrices)
                .WithRequired(e => e.COMM_OrderElements)
                .HasForeignKey(e => new { e.OrderID, e.OrderElementNumber })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_OrderElements>()
                .HasMany(e => e.COMM_OrderElementProvisioningParameters)
                .WithRequired(e => e.COMM_OrderElements)
                .HasForeignKey(e => new { e.OrderID, e.ElementNumber })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_OrderPaymentStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Orders>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Orders>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Orders>()
                .Property(e => e.OrderCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Orders>()
                .HasMany(e => e.COMM_OrderCustomerIdentities)
                .WithRequired(e => e.COMM_Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Orders>()
                .HasMany(e => e.COMM_OrderElements)
                .WithRequired(e => e.COMM_Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Orders>()
                .HasMany(e => e.COMM_PaymentOrders)
                .WithRequired(e => e.COMM_Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Orders>()
                .HasMany(e => e.COMM_SignalledPayments)
                .WithRequired(e => e.COMM_Orders)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_OrderStatus>()
                .HasMany(e => e.COMM_Orders)
                .WithRequired(e => e.COMM_OrderStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PaymentFile>()
                .Property(e => e.Filename)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFile>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFile>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFileStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFileStatus>()
                .HasMany(e => e.COMM_PaymentFile)
                .WithRequired(e => e.COMM_PaymentFileStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PaymentFileType>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFileType>()
                .Property(e => e.Extension)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFileType>()
                .Property(e => e.ImportPaymentProviderType)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentFileType>()
                .HasMany(e => e.COMM_PaymentFile)
                .WithRequired(e => e.COMM_PaymentFileType)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.InvoiceReference)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.ShopCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PayerName)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PayerEmail)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.BankTransactionCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PaymentReason)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.VCC)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PostOffice)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PostalSlipRef)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.PostalSlipCheck)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.TransactionID)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Payments>()
                .HasMany(e => e.COMM_PaymentOrders)
                .WithRequired(e => e.COMM_Payments)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PaymentStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentStatus>()
                .HasMany(e => e.COMM_Payments)
                .WithRequired(e => e.COMM_PaymentStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PaymentTypes>()
                .Property(e => e.PaymentTypeCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PaymentTypes>()
                .HasMany(e => e.COMM_CompanyPaymentTypes)
                .WithRequired(e => e.COMM_PaymentTypes)
                .HasForeignKey(e => e.PaymentTypeID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PaymentTypes>()
                .HasMany(e => e.COMM_CompanyPaymentTypes1)
                .WithRequired(e => e.COMM_PaymentTypes1)
                .HasForeignKey(e => e.PaymentTypeID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PeriodTypes>()
                .HasMany(e => e.COMM_PriceListElements)
                .WithRequired(e => e.COMM_PeriodTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PriceListElements>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceListElements>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceListElements>()
                .Property(e => e.ModifierCallback)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceListElements>()
                .HasMany(e => e.COMM_OrderElementPrices)
                .WithRequired(e => e.COMM_PriceListElements)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PriceListElementStatus>()
                .HasMany(e => e.COMM_PriceListElements)
                .WithRequired(e => e.COMM_PriceListElementStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PriceLists>()
                .Property(e => e.PriceListCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceLists>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceLists>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_PriceLists>()
                .HasMany(e => e.COMM_Brands)
                .WithOptional(e => e.COMM_PriceLists)
                .HasForeignKey(e => e.PriceListID);

            modelBuilder.Entity<COMM_PriceLists>()
                .HasMany(e => e.COMM_PriceListElements)
                .WithRequired(e => e.COMM_PriceLists)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PriceLists>()
                .HasMany(e => e.CUST_Subjects1)
                .WithOptional(e => e.COMM_PriceLists1)
                .HasForeignKey(e => e.PriceListID);

            modelBuilder.Entity<COMM_PricingTypes>()
                .HasMany(e => e.COMM_PriceListElements)
                .WithRequired(e => e.COMM_PricingTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_PricingTypes>()
                .HasMany(e => e.COMM_ProductBillingMapping)
                .WithRequired(e => e.COMM_PricingTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .Property(e => e.ProductCategoryCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_BaseConfigurations)
                .WithRequired(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.CategoryID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_CatalogRules)
                .WithOptional(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.ProductCategoryAID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_CatalogRules1)
                .WithOptional(e => e.COMM_ProductCategories1)
                .HasForeignKey(e => e.ProductCategoryBID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_Contracts)
                .WithRequired(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.MainCategoryID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_Orders)
                .WithOptional(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.MainCategoryID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_PriceModifierRules)
                .WithOptional(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.CategoryID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_PriceModifierRules1)
                .WithOptional(e => e.COMM_ProductCategories1)
                .HasForeignKey(e => e.ParentCategoryID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_ProductCategoryBrandOrderIndex)
                .WithRequired(e => e.COMM_ProductCategories)
                .HasForeignKey(e => e.ProductCategoryID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_ProductCategories1)
                .WithOptional(e => e.COMM_ProductCategories2)
                .HasForeignKey(e => e.ParentCategoryID);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_ProductCategoryBrandOrderIndex1)
                .WithRequired(e => e.COMM_ProductCategories1)
                .HasForeignKey(e => e.ProductCategoryID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_ProductFamilyCategory)
                .WithRequired(e => e.COMM_ProductCategories)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_Products)
                .WithRequired(e => e.COMM_ProductCategories)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductCategories>()
                .HasMany(e => e.COMM_ProductVariant)
                .WithRequired(e => e.COMM_ProductCategories)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductFamily>()
                .Property(e => e.ProductFamilyCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ProductFamily>()
                .HasOptional(e => e.COMM_BrandProductFamily)
                .WithRequired(e => e.COMM_ProductFamily);

            modelBuilder.Entity<COMM_ProductFamily>()
                .HasMany(e => e.COMM_ProductFamilyCategory)
                .WithRequired(e => e.COMM_ProductFamily)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductFeatures>()
                .Property(e => e.ProductFeatureCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Products>()
                .Property(e => e.ProductCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_BaseConfigurationsProducts)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_CatalogRules)
                .WithOptional(e => e.COMM_Products)
                .HasForeignKey(e => e.ProductAID);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_CatalogRules1)
                .WithOptional(e => e.COMM_Products1)
                .HasForeignKey(e => e.ProductBID);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ContractElements)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_InternalProvisioningParameters)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_OrderElements)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_PriceListElements)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_PriceModifierRules)
                .WithOptional(e => e.COMM_Products)
                .HasForeignKey(e => e.ProductID);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_PriceModifierRules1)
                .WithOptional(e => e.COMM_Products1)
                .HasForeignKey(e => e.ParentProductID);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductBrandOrderIndex)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductBillingMapping)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductsPrevisioningTypes)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductTechnorailBundleMappings)
                .WithRequired(e => e.COMM_Products)
                .HasForeignKey(e => e.BandwidthProductID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductTechnorailBundleMappings1)
                .WithRequired(e => e.COMM_Products1)
                .HasForeignKey(e => e.ServerTypeProductID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductTechnorailBundleMappings2)
                .WithRequired(e => e.COMM_Products2)
                .HasForeignKey(e => e.ServiceClassProductID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductTechnorailSingleMappings)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_Products>()
                .HasMany(e => e.COMM_ProductVariant)
                .WithRequired(e => e.COMM_Products)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductTechnorailSingleMappingTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ProductTechnorailSingleMappingTypes>()
                .HasMany(e => e.COMM_ProductTechnorailSingleMappings)
                .WithRequired(e => e.COMM_ProductTechnorailSingleMappingTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_ProductVariant>()
                .Property(e => e.ProductVariantCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ProductVariant>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.ShopCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.AuthorizationCode)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.PayerName)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.PayerEmail)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPayments>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPaymentStatus>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_SignalledPaymentStatus>()
                .HasMany(e => e.COMM_SignalledPayments)
                .WithRequired(e => e.COMM_SignalledPaymentStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_UnitsOfMeasurement>()
                .Property(e => e.Abbreviation)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_UnitsOfMeasurement>()
                .Property(e => e.EnglishName)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_UnitsOfMeasurement>()
                .HasMany(e => e.COMM_ProductFeatures)
                .WithRequired(e => e.COMM_UnitsOfMeasurement)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_VatRate>()
                .HasMany(e => e.COMM_OrderElementPrices)
                .WithRequired(e => e.COMM_VatRate)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<COMM_VatRate>()
                .HasMany(e => e.COMM_Products)
                .WithRequired(e => e.COMM_VatRate)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Cities>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Cities>()
                .Property(e => e.NameEnglish)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Cities>()
                .Property(e => e.AlternateCode)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Cities>()
                .HasMany(e => e.CUST_SubjectIdentities)
                .WithOptional(e => e.CUST_Cities)
                .HasForeignKey(e => e.BirthCityID);

            modelBuilder.Entity<CUST_Cities>()
                .HasMany(e => e.CUST_SubjectIdentities1)
                .WithOptional(e => e.CUST_Cities1)
                .HasForeignKey(e => e.CityID);

            modelBuilder.Entity<CUST_CompatibilityLevels>()
                .HasMany(e => e.CUST_SubjectsCompanyOptions)
                .WithRequired(e => e.CUST_CompatibilityLevels)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Countries>()
                .Property(e => e.IsoCode)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Countries>()
                .Property(e => e.PhonePrefix)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Countries>()
                .Property(e => e.NameEnglish)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Countries>()
                .Property(e => e.ITFCCode)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Countries>()
                .HasMany(e => e.CUST_Provinces)
                .WithRequired(e => e.CUST_Countries)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Countries>()
                .HasMany(e => e.CUST_SubjectIdentities)
                .WithOptional(e => e.CUST_Countries)
                .HasForeignKey(e => e.BirthCountryID);

            modelBuilder.Entity<CUST_Countries>()
                .HasMany(e => e.CUST_SubjectIdentities1)
                .WithOptional(e => e.CUST_Countries1)
                .HasForeignKey(e => e.CountryID);

            modelBuilder.Entity<CUST_CustomerNotes>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_CustomerNotes>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Preferences>()
                .Property(e => e.Key)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Provinces>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Provinces>()
                .Property(e => e.NameEnglish)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .Property(e => e.Gender)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .HasMany(e => e.COMM_OrderCustomerIdentities)
                .WithRequired(e => e.CUST_SubjectIdentities)
                .HasForeignKey(e => e.CustomerIdentityID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .HasOptional(e => e.CUST_SubjectIdentityExtensions)
                .WithRequired(e => e.CUST_SubjectIdentities);

            modelBuilder.Entity<CUST_SubjectIdentities>()
                .HasOptional(e => e.CUST_SubjectIdentities1)
                .WithRequired(e => e.CUST_SubjectIdentities2);

            modelBuilder.Entity<CUST_SubjectIdentityLegalTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectIdentityLegalTypes>()
                .HasMany(e => e.CUST_SubjectIdentities)
                .WithRequired(e => e.CUST_SubjectIdentityLegalTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_SubjectIdentityTypes>()
                .HasMany(e => e.CUST_SubjectIdentities)
                .WithRequired(e => e.CUST_SubjectIdentityTypes)
                .HasForeignKey(e => e.SubjectIdentityTypeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .Property(e => e.SubjectCode)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Subjects>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Subjects>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Brands)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.OwnerSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_CompanyPaymentConditions)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CompanyID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_CompanyPaymentTypes)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CompanyID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Contracts)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CustomerSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Contracts1)
                .WithRequired(e => e.CUST_Subjects1)
                .HasForeignKey(e => e.SupplierSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Orders)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.PurchaserSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Orders1)
                .WithRequired(e => e.CUST_Subjects1)
                .HasForeignKey(e => e.SellerSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_PriceLists)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CompanyID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_PriceModifierRules)
                .WithOptional(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CustomerID);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_ProductCategories)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.SellerSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_Products)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.SellerSubjectID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.CUST_CustomerNotes)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CustomerId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.CUST_SubjectIdentities)
                .WithRequired(e => e.CUST_Subjects)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.COMM_ProductBillingMapping)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CompanyID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.CUST_Subjects1)
                .WithOptional(e => e.CUST_Subjects2)
                .HasForeignKey(e => e.ParentSubjectId);

            modelBuilder.Entity<CUST_Subjects>()
                .HasOptional(e => e.CUST_SubjectsCompanyOptions)
                .WithRequired(e => e.CUST_Subjects);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.LEGL_Contracts)
                .WithRequired(e => e.CUST_Subjects)
                .HasForeignKey(e => e.CompanyID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_Subjects>()
                .HasMany(e => e.LEGL_ContractSignatures)
                .WithRequired(e => e.CUST_Subjects)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_SubjectsCompanyOptions>()
                .Property(e => e.BillingProviderType)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectsStatus>()
                .HasMany(e => e.CUST_Subjects)
                .WithRequired(e => e.CUST_SubjectsStatus)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CUST_SubjectTypes>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<CUST_SubjectTypes>()
                .HasMany(e => e.CUST_Subjects)
                .WithRequired(e => e.CUST_SubjectTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_ContractContents>()
                .Property(e => e.Language)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractContents>()
                .HasMany(e => e.LEGL_ContractSignatures)
                .WithRequired(e => e.LEGL_ContractContents)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_Contracts>()
                .Property(e => e.ContractCode)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_Contracts>()
                .HasMany(e => e.LEGL_ContractContents)
                .WithRequired(e => e.LEGL_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_Contracts>()
                .HasMany(e => e.LEGL_ContractSignatures)
                .WithRequired(e => e.LEGL_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_Contracts>()
                .HasMany(e => e.LEGL_ProductContracts)
                .WithRequired(e => e.LEGL_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_Contracts>()
                .HasMany(e => e.LEGL_OperationContracts)
                .WithRequired(e => e.LEGL_Contracts)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .Property(e => e.SignatureIPAddress)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .Property(e => e.SignatureName)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .Property(e => e.SignatureEmail)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_ContractSignatures>()
                .HasMany(e => e.LEGL_ContractSignatureRelations)
                .WithRequired(e => e.LEGL_ContractSignatures)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LEGL_OperationContracts>()
                .Property(e => e.ServiceName)
                .IsUnicode(false);

            modelBuilder.Entity<LEGL_OperationContracts>()
                .Property(e => e.OperationName)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_NumeratorComponents>()
                .Property(e => e.Code)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_NumeratorComponents>()
                .Property(e => e.Text)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_NumeratorComponents>()
                .Property(e => e.ResetSequenceBy)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_NumeratorComponents>()
                .Property(e => e.PaddingString)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_Numerators>()
                .Property(e => e.NumeratorCode)
                .IsUnicode(false);

            modelBuilder.Entity<SYST_Numerators>()
                .HasMany(e => e.SYST_NumeratorComponents)
                .WithRequired(e => e.SYST_Numerators)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SYST_Numerators>()
                .HasMany(e => e.SYST_NumeratorSequences)
                .WithRequired(e => e.SYST_Numerators)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SYST_NumeratorSequences>()
                .Property(e => e.Number)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Users>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ContractNotes>()
                .Property(e => e.Text)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ContractNotes>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ContractNotes>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<COMM_ProductBillingMapping>()
                .Property(e => e.ProductCode)
                .IsUnicode(false);
        }
    }
}
