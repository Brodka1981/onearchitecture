/*
set xact_abort on
begin tran

declare @bid int = (select BrandID from COMM_Brands where Name = 'WebSolutions')

-- Category sorting
-- CCTLD-DOM, GTLD-DOM, NEWGTLD-DOM, GEO-DOM

delete from COMM_ProductCategoryBrandOrderIndex where BrandID = @bid

insert into COMM_ProductCategoryBrandOrderIndex (ProductCategoryID, BrandID, [Index]) values (
(select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'CCTLD-DOM'),
@bid, 1)

insert into COMM_ProductCategoryBrandOrderIndex (ProductCategoryID, BrandID, [Index]) values (
(select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'GTLD-DOM'),
@bid, 2)

insert into COMM_ProductCategoryBrandOrderIndex (ProductCategoryID, BrandID, [Index]) values (
(select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'NEWGTLD-DOM'),
@bid, 3)

insert into COMM_ProductCategoryBrandOrderIndex (ProductCategoryID, BrandID, [Index]) values (
(select ProductCategoryID from COMM_ProductCategories where ProductCategoryCode = 'GEO-DOM'),
@bid, 4)

-- Product sorting
-- WS-REG-IT, WS-REG-COM, WS-REG-EU, WS-REG-NET, WS-REG-ORG, WS-REG-BIZ, WS-REG-INFO, cc, WS-REG-US, WS-REG-CO.UK, org.uk, es, de, WS-REG-NAME, tv, WS-REG-FM

delete from COMM_ProductBrandOrderIndex where BrandID = @bid

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-IT'),
@bid, 1)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-COM'),
@bid, 2)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-EU'),
@bid, 3)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-NET'),
@bid, 4)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-ORG'),
@bid, 5)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-BIZ'),
@bid, 6)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-INFO'),
@bid, 7)

/*insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-CC'),
@bid, 8)*/

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-US'),
@bid, 9)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-CO.UK'),
@bid, 10)

/*insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-ORG.UK'),
@bid, 11)*/

/*insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-ES'),
@bid, 12)*/

/*insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-DE'),
@bid, 13)*/

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-NAME'),
@bid, 14)

/*insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-TV'),
@bid, 15)*/

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-REG-FM'),
@bid, 16)

-- Hosting products

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-HOST-BASIC-WIN'),
@bid, 100)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-HOST-PRO-WIN'),
@bid, 101)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-HOST-BASIC-LNX'),
@bid, 102)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'WS-HOST-PRO-LNX'),
@bid, 103)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'DOM-DNS'),
@bid, 110)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'DOM-REDIRECT'),
@bid, 111)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'DOM-ALIAS'),
@bid, 112)

insert into COMM_ProductBrandOrderIndex (ProductID, BrandID, [Index]) values (
(select ProductID from COMM_Products where ProductCode = 'DOM-PARK'),
@bid, 133)

commit
*/