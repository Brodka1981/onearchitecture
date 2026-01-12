using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;
using Aruba;
using System.Text.RegularExpressions;
using UnitTest.Common.EF.ArubaCommSys;
using System.Configuration;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel.Enums;

namespace UnitTest.Common
{
    public class MockupFactory
    {

        public static CustomerOrder GetFakeFrontEndCustomerOrder()
        {

            var customerOrder = new CustomerOrder();
            customerOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>();

            customerOrder.OrderCustomerIdentities.Add(new OrderCustomerIdentity()
            {
                ExistingCustomerIdentityID = 3909
            });
            customerOrder.OrderCustomerIdentities.Add(new OrderCustomerIdentity()
            {
                Contacts = GetFakeIndividualContactData()
            });

            customerOrder.OwnerData = GetFakeIndividualContactData();
            customerOrder.Order = GetFakeFrontEndWebSolOrder();

            var signatures = new List<LegalContractSignature>();
            signatures.Add(new LegalContractSignature()
            {
                ContractCode = "PEC-CON",
                IsSigned = true
            });

            customerOrder.Order.ContractSignatures = signatures;

            return customerOrder;
        }

        public static Order GetFakeFrontEndWebSolOrder()
        {

            var order = new Order();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolutions";
            order.CustomerCode = "SC-0000000001";

            order.OrderElements = new List<OrderElement>();

            order.OrderElements.Add(new OrderElement()
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 12,
                ProductCode = "WS-HOST-BASIC-WIN",
                Quantity = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElement()
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "CERTIFICATO-SSL",
                Quantity = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            return order;
        }

        public static SendMailForOrderInfo GetFakeMailForOrderInfo()
        {
            return new SendMailForOrderInfo()
            {
                ListOfProducts = GetFakeOrder().ListOfProducts,
                IDOrder = 93611417,//91827271, //34094325,
                PaymentID = null,
                CustomerID = 10847625,// 10850566, // 1020984,
                OrderVatValue = 22
            };
        }

        public static EncodedDedicatedServerOrder GetFakeEncodedOrder()
        {
            return new EncodedDedicatedServerOrder()
            {
                jsonSerialized = "Asee0/YLaN4HlC41x3/0VTtH04TLov/Yb1/50D2JSdarI0tQ9kpeK8GzdjCZHClOVcKNXMMi8ywy9EwpKbZGJKnY4pRjKJwnWD2Ev4F1pH/HfD+sxTOqmQR1MZ/aLrFoYIqzjY+gshaKt2nFxM3D+Ft584gfvLQHrjtgzU3Z9HHelLoqWua76aKWOJhvx0sYj+pfKbQsh/3eVxJNRXFDL/hjmWU/+9XcP3nirI8Tp7PpFTAexbzcWxN4OMTLq5IjPeFqztUIbMcXRxYMLSawn9Be+AI+GETYMTa0kzkrsKVygi4caPKrj/upxAea3XWRtMVezvYA++/hWvFJPQOv4zJuJJDFJJsSJoAHJ7qkzLI3mcqlDhzIRJb4hGk/85wOlkEoQXAHsRNb1ohPy7rHQjJ/ynRtFglj9pdwdq9F0wsfmJL/RdlP55cPVjKJri8mPv1/UjdThj3+7CX3Dez4kSiBw93HU2xjCJFW4obZ2pqOSZwKK5I+qD40bpmbz3qLiRboonBFwA9P1QP4wqniSRMYHweMy3Ew/OJ1cwLkRREPoZN947B78WxLjBmMU7WKtdln7wIxQsc2kUroD1ah+7Gqr1DuMCi0cLRnIFxbuQnQ5eZQ6yVacqc94QuN+VpmEotKEtjkeKRZM3VXjb8bQyq8NplHR9tL2ML7rXVlySmiO2DNCu+sO1JAF0CQgpD2TDmzdKUxeySolRY112ajWqQRSXuPEz9mvXmu46NZr2tqg2vLJaD7M7i8CFcD5bYPAamWzYuSTwuW97HDQ9fAb4eGG0/5QuQhN/+L67WmP3DFS84lAy9TezijsyLmZyQbsj7SvsftoejIX5lK9TJ6lwimA64+Mv9oKVCdUl4fidgbM1Fgc+F+dP64t1p1T1xZ6dF10+XeZxmYKc7nDRTm54DBR23b40UFkzxLlOjn2QxWxqxuGjLXHrGzX3Wb10TpgHiYy+G6qRNgj7DmYMLhDbzt7UDsLfm587hhMgMHutD8r3C6x7j35PXyzgmqv1Vi8lT7koOzFBvt4GIENi9dent+GjTXXCKpXKL6FmUi+/QSi6h0V3m0derIJd+yUMo1TsxcJexOArSwjtnj88vTbJ0fq2Fs7qNYyk+7q22ijo1ZdGM5sqKM/C5KCY9LOu3SPCFuPuE6L7lGcwpxn633h12wRbxoNm+YMvgenqp/EAWG3rOLbLn792HsX7LMMVv0aUlBGV6hWTXASlrAGjgwiaLAaklZzvf96Q/0OG71Y6Ael4Y6RMfelROeS6RdDSytDYdy7Mb8mBzLZH9btabZQuYP88ty41S+JQWda/29BXPHh7WCzgHvk9uvzXJV3fIFRf5+CLxapwYaZtT3JAan83d6QM8hS4Rmg8LuwGKx73OHVvvfopP2K2d9HyKrDejOxXTBa3Kjwk3KiEhN8Hc+wbOV5wFDHMyp8QE0SMoKVvxq9zwVtmIkD438j9XFXPrfkt1dFau43pJtRu9sFLwz3oCgfNcZYzbxs2JSOiNX5DRn8gYM4zq1TQTgMMnQKBfQm/aNfreEBso6y64KT5EJnnYLl6thpBwgae7dlEZC2G1xc/oeDx9f1wgFc/M8d9gXORBO5BCMniPPcNsf3sMtQBinXms9LYfSgkDBjHED7INOrXdWUhRxExFLJs7zEb40psughhBdPUUqktyI0MAyBrDZrsAyuN5DojR+MKcnBmV4kiVpT3bFy2gCBD2gxzmFi6xY3j2fT1GjfzHXW8eAcWWUEcQsJ9Dp+7PpvSZLEZID2OPNypgNZ9ZNCM1ju7FPHhvDk1Bz1sNyTdPsnXRja5lqa0KyPVHhlkJfB0juvPFZlw7PnCcN3snF8JzY02RLpo3k8buWDZt58V1LAPRYkyQW0A+XNYRSxfdkl7PuvxhyPylhj4CS2BwQ3sBe/I3Wa9gBCztZPj3H2CZoY9evUZTdDXRYaKZMn38Aigfbtjrizos/Ad+kCKchGQDkIYiqjsn7JXmIvkCm58BNzspcWPcxTprCopucYWM3csRT1vdT1aH1PFiT7YTEewpJeQaxgqamAG1IEMOo0oL9T7+VFbbSyFAduSq7pEF0JSnpu379RAV2Ps3r9XFpnMijeKoWlo8MiE/0p5M+Q69WvqfwvNMx1CHP6bLyOEb/gSOwilg+T9GB0e7JDmKOtWsSC25KlX1y0Zkq82qL93dU8agKxMB/SGURU9KbO/0tQgueYZhCWY/gz0ApBVZqHxecyKF0QvtjfLBCv1bdK1YtnzRo6gqlfIPqpTD4I8JkoBAQZLbOdGZYM7ePlHA9mooa0XswBHclTFs3ow221Nt8nZX3vZ/fEuQnD8gWwkAlXIHmEAL34KMnNqJAdA==",
                CustomerID = 1020984,
                Duration = 1,
                //PaymentID = null

            };
        }

        public static DedicatedServerOrder GetFakeOrder()
        {
            DedicatedServerOrder dedicatedServerOrder;

            /*Json Serilized Object fo Test Method
            * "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"
             * "{\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"SERVER\"},{\"Key\":\"Costo_Futuro\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"STANDARD 1.3 – Hardware MANAGED\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":41}],\"ProductID\":1799,\"Quantity\":1,\"RowOrderID\":1},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"MANAGED\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Servizio Managed\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":150}],\"ProductID\":1342,\"Quantity\":1,\"RowOrderID\":2},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"connettività flat 10 Mbit\\/s (garantiti 100%)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":1691,\"Quantity\":1,\"RowOrderID\":3},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Hard Disk SATA 3.5\\\" 500 GB 7200 rpm\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":9}],\"ProductID\":1962,\"Quantity\":2,\"RowOrderID\":4},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"},{\"Key\":\"Core_Number\",\"Value\":\"0\"},{\"Key\":\"Socket_Number\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Linux CentOS 32bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":272,\"Quantity\":1,\"RowOrderID\":5},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"PLESK\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Plesk Server Linux 10 Domini\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":10},{\"Type\":0,\"Value\":0}],\"ProductID\":2344,\"Quantity\":1,\"RowOrderID\":6},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"SERVER\"},{\"Key\":\"Costo_Futuro\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"STANDARD 1.3 – Hardware MANAGED\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":41}],\"ProductID\":1799,\"Quantity\":1,\"RowOrderID\":7},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"MANAGED\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Servizio Managed\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":150}],\"ProductID\":1342,\"Quantity\":1,\"RowOrderID\":8},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"connettività flat 10 Mbit\\/s (garantiti 100%)\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":1691,\"Quantity\":1,\"RowOrderID\":9},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Hard Disk SATA 3.5\\\" 500 GB 7200 rpm\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":9}],\"ProductID\":1962,\"Quantity\":2,\"RowOrderID\":10},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"},{\"Key\":\"Core_Number\",\"Value\":\"0\"},{\"Key\":\"Socket_Number\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Linux CentOS 32bit\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":272,\"Quantity\":1,\"RowOrderID\":11},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"PLESK\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Plesk Server Linux 10 Domini\",\"ParentRowID\":7,\"Prices\":[{\"Type\":1,\"Value\":10},{\"Type\":0,\"Value\":0}],\"ProductID\":2344,\"Quantity\":1,\"RowOrderID\":12}]},\"Attributes\":[{\"Key\":\"OrderType\",\"Value\":\"0\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"},{\"Key\":\"Bundle_Quantity\",\"Value\":\"2\"},{\"Key\":\"Bundle_PackageID\",\"Value\":\"149\"}],\"ParentProductDescription\":\"STANDARD 1.3 Managed - Flat\",\"ParentProductID\":1802}],\"LoginAttributes\":[{\"Key\":\"isAuthenticated\",\"Value\":\"False\"}],\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}]}"
             * "{\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"SERVER\"},{\"Key\":\"Costo_Futuro\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Basic 2.2 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":25}],\"ProductID\":1673,\"Quantity\":1,\"RowOrderID\":1},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Banda 100 Mbit\\/s FLAT\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":1679,\"Quantity\":1,\"RowOrderID\":2},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Upgrade a 1 disco 1 TB 3,5” SATA 7200 rpm\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":5}],\"ProductID\":1984,\"Quantity\":1,\"RowOrderID\":3},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"},{\"Key\":\"Core_Number\",\"Value\":\"0\"},{\"Key\":\"Socket_Number\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Linux CentOS 64bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":0}],\"ProductID\":1316,\"Quantity\":1,\"RowOrderID\":4}]},\"Attributes\":[{\"Key\":\"OrderType\",\"Value\":\"0\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"},{\"Key\":\"Bundle_Quantity\",\"Value\":\"1\"},{\"Key\":\"Bundle_PackageID\",\"Value\":\"116\"}],\"ParentProductDescription\":\"Basic 2.2\",\"ParentProductID\":1675}],\"LoginAttributes\":[{\"Key\":\"isAuthenticated\",\"Value\":\"False\"}],\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}]}"
             * housing "{\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"SERVER\"},{\"Key\":\"Costo_Futuro\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"Housing MidiTower\\/Rack 19\\\"\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":39}],\"ProductID\":1710,\"Quantity\":1,\"RowOrderID\":1},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"},{\"Key\":\"NServer\",\"Value\":\"1710\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"2° Indirizzo IP\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":5}],\"ProductID\":1273,\"Quantity\":1,\"RowOrderID\":2},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"NServer\",\"Value\":\"1\"},{\"Key\":\"Prog_Server\",\"Value\":\"1\"}],\"Description\":\"connettività flat 100 Mbit\\/s (garantiti 100%)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":150}],\"ProductID\":1692,\"Quantity\":1,\"RowOrderID\":3},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"SERVER\"},{\"Key\":\"Costo_Futuro\",\"Value\":\"0\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Housing MidiTower\\/Rack 19\\\"\",\"ParentRowID\":5,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":39}],\"ProductID\":1710,\"Quantity\":1,\"RowOrderID\":4},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"ACCESSORI\"},{\"Key\":\"NServer\",\"Value\":\"1710\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"Supplemento larghezza per server di tipo Tower\\/Miditower\",\"ParentRowID\":5,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":10}],\"ProductID\":1281,\"Quantity\":1,\"RowOrderID\":5},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"NServer\",\"Value\":\"2\"},{\"Key\":\"Prog_Server\",\"Value\":\"2\"}],\"Description\":\"connettività flat 1 Gbit\\/s (garantiti 100%)\",\"ParentRowID\":5,\"Prices\":[{\"Type\":1,\"Value\":0},{\"Type\":0,\"Value\":500}],\"ProductID\":1693,\"Quantity\":1,\"RowOrderID\":6}]},\"Attributes\":[{\"Key\":\"OrderType\",\"Value\":\"0\"},{\"Key\":\"Order_ProductID\",\"Value\":\"374\"},{\"Key\":\"Housing_Quantity\",\"Value\":\"2\"}],\"ParentProductDescription\":\"Housing MidiTower\\/Rack 19\\\"\",\"ParentProductID\":1710}],\"LoginAttributes\":[{\"Key\":\"isAuthenticated\",\"Value\":\"True\"},{\"Key\":\"Login\",\"Value\":\"24884@aruba.it\"},{\"Key\":\"Token\",\"Value\":\"e06a2871-09c7-4dbf-b63d-5d19e7ff9926\"}],\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}]}"
           */

            //string jsonObject = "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";

            //jsonObject = Aruba.DESCryptoExtensions.Decrypt(jsonObject, "123456Ab");

            //var jsonObject = "{\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"AV - I101 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":61.9000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5995,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"AVI101_22D\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Campus Arezzo\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":6251,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"LOC1\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Xclarity Enterprise\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5983,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"CR5_22D\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"OS\"}],\"Description\":\"Linux CentOS 7.9 64bit\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5897,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"OS1_22B\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"HDD SATA 4 TB\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":9.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5973,\"Quantity\":2,\"TotalQuantity\":2,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"DI43_22D\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"Banda: 1 Gb/s  Traffico: Illimitato\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5626,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"BF20\",\"ParentProductCode\":null,\"IsRenew\":true,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Upgrade RAM 64 GB (DDR4 - ECC)\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":17.5000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0},{\"Type\":2,\"Value\":17.5000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":2}],\"ProductID\":5962,\"Quantity\":1,\"TotalQuantity\":1,\"RowOrderID\":0,\"Duration\":1,\"FuturePrice\":null,\"ProductCode\":\"MR21_22D\",\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false}]},\"Attributes\":[{\"Key\":\"Bundle_PackageID\",\"Value\":\"865\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"}],\"ParentProductDescription\":null,\"ParentProductID\":5996,\"Selected\":false,\"Price\":105.9000,\"PriceFormatValue\":\"105\",\"PriceFormatDecimalValue\":\".90\",\"PaymentType\":\"Monthly\",\"Quantity\":0,\"OrderProductID\":35,\"BundlePackageID\":865}]}";
            var jsonObject = "{\"ListOfProducts\":[{\"Articles\":{\"ListOfArticles\":[{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"AV - A105 – Hardware\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":59.9000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":6357,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":12,\"FuturePrice\":null,\"ProductCode\":\"AVA105_22D\",\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"Proxmox VE 7\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":6397,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":12,\"FuturePrice\":null,\"ProductCode\":\"OS8_22D\",\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[],\"Description\":\"SSD NVMe 500 GB\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":6365,\"Quantity\":2,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":12,\"FuturePrice\":null,\"ProductCode\":\"DI54_22D\",\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false},{\"Attributes\":[{\"Key\":\"ElementType\",\"Value\":\"BANDA\"},{\"Key\":\"ElementType\",\"Value\":\"PACKAGE_ARTICLE\"}],\"Description\":\"Banda: 1 Gb/s  Traffico: Illimitato\",\"ParentRowID\":1,\"Prices\":[{\"Type\":0,\"Value\":0.0000,\"PriceForDuration\":null,\"PriceForQuantity\":null,\"PaymentType\":0}],\"ProductID\":5626,\"Quantity\":1,\"TotalQuantity\":0,\"RowOrderID\":0,\"Duration\":12,\"FuturePrice\":null,\"ProductCode\":\"BF20\",\"ParentProductCode\":null,\"IsRenew\":false,\"IsFree\":false}]},\"Attributes\":[{\"Key\":\"Bundle_PackageID\",\"Value\":\"993\"},{\"Key\":\"Order_ProductID\",\"Value\":\"35\"}],\"ParentProductDescription\":null,\"ParentProductID\":6358,\"Selected\":false,\"Price\":59.9000,\"PriceFormatValue\":\"59\",\"PriceFormatDecimalValue\":\".90\",\"PaymentType\":\"Monthly\",\"Quantity\":0,\"OrderProductID\":35,\"BundlePackageID\":993}],\"LoginAttributes\":null,\"OrderAttributes\":[{\"Key\":\"AliquotaIVA\",\"Value\":\"22\"}],\"Signatures\":null,\"AdditionalCost\":null,\"AdditionalCostDuration\":0,\"SendMail\":true,\"PriceListCode\":\"DCSERVICE_22D\",\"VoucherCode\":null,\"RootServerCategory\":\"ADVANCED\",\"LoginID\":null,\"CustomerInvoiceIdentity\":{\"InvoicePec\":null,\"SdiCode\":null,\"CustomerType\":1},\"IsActive1MonthOffer\":false,\"Notes\":null,\"RaidConfigurations\":[{\"HddArticleId\":6365,\"Quantity\":2,\"DescArticoloHdd\":null,\"RaidType\":2}],\"ExpirationDate\":null,\"AutoEvadeArticles\":[],\"FirewallModeSetting\":null,\"ServerPositionArticleId\":null,\"CryptedVDSPwd\":null,\"IsVDSServer\":false}";

            dedicatedServerOrder = JsonSerializer.StringToObject<DedicatedServerOrder>(jsonObject);
            dedicatedServerOrder.CustomerID = 10847625;// 10850566; // 1020984;
            dedicatedServerOrder.Duration = 1;
            //dedicatedServerOrder.PaymentID = null;
            //dedicatedServerOrder.VatValue = 22;
            //dedicatedServerOrder.Signatures = 

            return dedicatedServerOrder;

        }

        public static CustomerContactData GetFakeCompanyBusinessContactData()
        {
            var customerContactData = new CustomerContactData()
            {
                FirstName = "should_be_ignored",
                LastName = "should_be_ignored",
                BusinessName = "Paolo Rossi e hassan Company Business ",

                SubjectLegalTypeID = 3,
                BirthCountryCode = "IT",
                BirthCity = "Padova",
                BirthProvinceCode = "G224",
                BirthCityCode = "G224",
                BirthDate = new DateTime(1970, 1, 1),
                FiscalCode = null,

                CountryCode = "IT",
                City = "Padova",
                ProvinceCode = "G224",
                CityCode = "G224",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",

                VatNumber1 = DateTime.Now.ToString("MMddHHmmss2"),

                Email = "silvia.bonucci@stall.it",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            return customerContactData;
        }

        public static CustomerContactData GetFakeIndividualContactData()
        {
            var customerContactData = new CustomerContactData()
            {
                Email = "test@test.test",
                SecondaryEmail = "",
                Gender = null,
                StreetAddress = "strada fetoccefa, 295",
                StreetNumber = null,
                ZipCode = "11111",
                CityCode = "A970",
                City = "Altopascio",
                Province = "LU",
                ProvinceCode = "LU",
                CountryCode = "IT",
                IdentificationDocumentValidToDate = null,
                CertifiedEmail = "",
                IdentificationDocumentCertificationAuthority = "",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "",
                Skype = "",
                Facebook = "",
                Twitter = "",
                FirstName = "Durofa",
                LastName = "Dassusutu",
                FiscalCode = "DSSDRF99B43F225P",
                VatNumber1 = "",
                FaxNumber = new PhoneNumber() { Number = "", Prefix = "+39" },
                MobilePhoneNumber = new PhoneNumber() { Number = "111111111111", Prefix = "+39" },
                PhoneNumber = new PhoneNumber() { Number = "111111111111", Prefix = "+39" },
                SubjectLegalTypeID = 1,
                IdentificationDocumentValidFromDate = Convert.ToDateTime("1900-01-01T00:00:00"),
                BirthDate = new DateTime(1970, 1, 1)
            };

            return customerContactData;
        }

        public static CustomerContactData GetFakeFreelanceContactData()
        {
            var customerContactData = new CustomerContactData()
            {
                FirstName = "Paolo",
                LastName = "Rossi",
                BusinessName = "freelance",

                SubjectLegalTypeID = 2,
                BirthCountryCode = "IT",
                BirthCity = "Padova",
                BirthProvinceCode = "G224",
                BirthCityCode = "G224",
                BirthDate = new DateTime(1970, 1, 1),
                FiscalCode = "CSTSVT77M30G273Z",

                CountryCode = "IT",
                City = "Padova",
                ProvinceCode = "G224",
                CityCode = "G224",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",

                VatNumber1 = DateTime.Now.ToString("MMddHHmmss2"),

                Email = "silvia.bonucci@stall.it",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            return customerContactData;
        }

        public static CustomerContactData GetFakeIndividualBusinessContactData()
        {
            var customerContactData = new CustomerContactData()
            {
                FirstName = "Paolo",
                LastName = "Rossi",
                BusinessName = "Paolo Rossi Individual Business",

                SubjectLegalTypeID = 4,
                BirthCountryCode = "IT",
                BirthCity = "Padova",
                BirthProvinceCode = "G224",
                BirthCityCode = "G224",
                BirthDate = new DateTime(1970, 1, 1),
                FiscalCode = "CSTSVT77M30G273Z",

                CountryCode = "IT",
                City = "Padova",
                ProvinceCode = "G224",
                CityCode = "G224",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",

                VatNumber1 = DateTime.Now.ToString("MMddHHmmss2"),

                Email = "silvia.bonucci@stall.it",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            return customerContactData;
        }

        public static ModifiedCustomerContactData GetFakeModifiedCustomerContactData()
        {
            var customerContactData = new ModifiedCustomerContactData()
            {
                Email = "test@test.test",
                SecondaryEmail = "",
                Gender = null,
                StreetAddress = "viale muvvosu, 550",
                StreetNumber = null,
                ZipCode = "11111",
                CityCode = "A970",
                City = "Bonea",
                Province = "BN",
                ProvinceCode = "BN",
                FirstName = "Durofa",
                LastName = "Dassusutu",
                CountryCode = "IT",
                IdentificationDocumentValidToDate = null,
                IdentificationDocumentValidFromDate = Convert.ToDateTime("1900-01-01T00:00:00"),
                CertifiedEmail = "",
                IdentificationDocumentCertificationAuthority = "",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "",
                Skype = "",
                Facebook = "",
                Twitter = "",
                FiscalCode = "CDDVNS80H66C114N",
                VatNumber = "",
                MobilePhoneNumber = new PhoneNumber { Prefix = "+39", Number = "1111111111" },
                PhoneNumber = new PhoneNumber { Prefix = "+39", Number = "1111111111" },
                FaxNumber = new PhoneNumber { Prefix = "+39", Number = "1111111111" },

            };

            return customerContactData;
        }

        public static CustomerInternal GetFakeIndividualCustomerRandom()
        {
            var custContactData = new CustomerContactData()
            {
                FirstName = "Gopudda",
                LastName = "Dosi",
                BusinessName = "Paolo Rossi",

                BirthCountryCode = "",
                BirthCity = "",
                BirthProvinceCode = "",
                BirthCityCode = "",
                BirthDate = new DateTime(1970, 1, 1),
                FiscalCode = "DSOGDD76P60I530G",

                SubjectLegalTypeID = 1,

                CountryCode = "IT",
                City = "Santa Maria Di Rovagnate",
                ProvinceCode = "CO",
                Province = "Como",
                CityCode = "I241",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",

                VatNumber1 = "38165868936",

                Email = "a.a@a.a",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = null,
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            List<LegalContractSignature> sgns = new List<LegalContractSignature>
            {
                new LegalContractSignature{ContractCode="PRV-CONS", IsSigned=true},
                new LegalContractSignature{ContractCode="PRV-INFO", IsSigned=true},
            };

            CustomerSecretAnswer customerSecretAnswer = new CustomerSecretAnswer()
            {
                SecretQuestionID = 473,
                SecretAnswer = "Aieie Brazrov"
            };

            var cust = new CustomerInternal()
            {
                //CustomerTypeID = 1,
                SecretAnswer = customerSecretAnswer,
                ContactData = custContactData,
                LegaleRepresentative = null,
                GdprParameters = GetDefaultGdprParameters()
            };
            return cust;
        }

        public static ImportedCustomerInternal GetFakeIndividualImportedCustomerRandom()
        {
            string FirstName = "massimiliano";
            string LastName = "rossi";
            string Gender = "M";
            Random rand = new Random();
            int Year = 1914 + rand.Next(100);
            int Month = rand.Next(1, 12);
            int Day = rand.Next(1, 28);
            DateTime BirthDate = new DateTime(Year, Month, Day);
            string BirthCityCode = "G224";

            string FiscalCode = CalcCodiceFiscale(LastName, FirstName, Gender, BirthDate, BirthCityCode);

            var custContactData = GetFakeIndividualContactData();
            custContactData.BirthDate = BirthDate;
            custContactData.FirstName = FirstName;
            custContactData.LastName = LastName;
            custContactData.BirthCityCode = BirthCityCode;
            custContactData.FiscalCode = FiscalCode;
            custContactData.SubjectLegalTypeID = 1;

            var cust = new ImportedCustomerInternal()
            {
                ContactData = custContactData,
                LegaleRepresentative = null,
                BrandCode = "WebSolutions",
                FullFillmentAutomaticRenew = true,
                AutomaticRenew = true,
                PaymentTypeId = 1,
                ExternalUsername = "N12345"
            };
            return cust;
        }

        public static Customer GetFakeIndividualCustomerRandomEx()
        {
            string FirstName = "massimiliano";
            string LastName = "rossi";
            string Gender = "M";
            Random rand = new Random();
            int Year = 1914 + rand.Next(100);
            int Month = rand.Next(1, 12);
            int Day = rand.Next(1, 28);
            DateTime BirthDate = new DateTime(Year, Month, Day);
            string birthCountryCode = "IT";
            string itFcCode = "L028";

            string FiscalCode = CalcCodiceFiscale(LastName, FirstName, Gender, BirthDate, itFcCode);

            var custContactData = GetFakeIndividualContactData();
            custContactData.BirthDate = BirthDate;
            custContactData.FirstName = FirstName;
            custContactData.LastName = LastName;

            custContactData.BirthCountryCode = birthCountryCode;
            custContactData.BirthCityCode = itFcCode;
            custContactData.BirthCity = "Tagliolo-Belforte";
            custContactData.FiscalCode = FiscalCode;
            custContactData.SubjectLegalTypeID = 1;

            var cust = new Customer()
            {
                //CustomerTypeID = 1,
                ContactData = custContactData,
                LegaleRepresentative = null,
                BrandCode = "WebSolutions",
                FullFillmentAutomaticRenew = true,
                AutomaticRenew = true,
                PaymentTypeId = 1,
                GdprParameters = GetDefaultGdprParameters()
            };

            return cust;
        }

        public static GdprParameters GetDefaultGdprParameters()
        {
            return new GdprParameters()
            {
                GdprContractSignatures = new List<GdprContractSignature>()
                {
                    new GdprContractSignature()
                    {
                        ContractId = 1,
                        IsSigned = true
                    }
                },
                GdprContractsRequestParameters = new GdprContractsRequestParameters()
                {
                    LanguageIsoCode = "it-IT",
                    ServiceCode = "CL",
                    SubjectLegalType = Aruba.Business.DTO.Enums.SubjectLegalType.Individual
                }
            };
        }

        public static List<GdprContractSignature> GetDefaultGdprContractSignatures()
        {
            var signatures = new List<GdprContractSignature>();
            signatures.Add(new GdprContractSignature()
            {
                ContractId = 1,
                IsSigned = true
            });
            return signatures;
        }

        public static List<LegalContractSignature> GetDefaultContractSignatures()
        {
            var signatures = new List<LegalContractSignature>();
            signatures.Add(new LegalContractSignature()
            {
                ContractCode = "PRV-CONS",
                IsSigned = true
            });
            return signatures;
        }

        public static ImportedCustomer GetFakeIndividualImportedCustomerRandomEx()
        {
            string FirstName = "massimiliano";
            string LastName = "rossi";
            string Gender = "M";
            Random rand = new Random();
            int Year = 1914 + rand.Next(100);
            int Month = rand.Next(1, 12);
            int Day = rand.Next(1, 28);
            DateTime BirthDate = new DateTime(Year, Month, Day);
            string birthCountryCode = "IT";
            string itFcCode = "L028";

            string FiscalCode = CalcCodiceFiscale(LastName, FirstName, Gender, BirthDate, itFcCode);

            var custContactData = GetFakeIndividualContactData();
            custContactData.BirthDate = BirthDate;
            custContactData.FirstName = FirstName;
            custContactData.LastName = LastName;

            custContactData.BirthCountryCode = birthCountryCode;
            custContactData.BirthCityCode = itFcCode;
            custContactData.BirthCity = "Tagliolo-Belforte";
            custContactData.FiscalCode = FiscalCode;
            custContactData.SubjectLegalTypeID = 1;

            var cust = new ImportedCustomer()
            {
                //CustomerTypeID = 1,
                ContactData = custContactData,
                LegaleRepresentative = null,
                BrandCode = "WebSolutions",
                FullFillmentAutomaticRenew = true,
                AutomaticRenew = true,
                PaymentTypeId = 1,
                ExternalUsername = "N12345"
            };
            return cust;
        }

        public static CustomerInternal GetFakeIndividualCustomerInternal(string customerCode = null)
        {
            var cust = new CustomerInternal()
            {
                CustomerCode = customerCode == null ? "10852101" : customerCode,
                CompanyCode = "Aruba",
                ContactData = GetFakeIndividualContactData(),
                LegaleRepresentative = null,
                GdprParameters = new GdprParameters()
                {
                    GdprContractsRequestParameters = new GdprContractsRequestParameters()
                    {
                        ServiceCode = "CLOUD",
                        LanguageIsoCode = "it-IT",
                        SubjectLegalType = Aruba.Business.DTO.Enums.SubjectLegalType.Individual,
                    }
                },
                CommLanguage = "it"
            };
            return cust;
        }



        public static CustomerInternal GetFakeIndividualBusinessCustomerInternal()
        {
            var cust = new CustomerInternal()
            {
                //CustomerTypeID = 4,
                ContactData = GetFakeIndividualBusinessContactData(),
                LegaleRepresentative = null
            };
            return cust;
        }

        public static CustomerInternal GetFakeCompanyBusinessCustomerInternal()
        {
            var cust = new CustomerInternal()
            {
                //CustomerTypeID = 3,
                ContactData = GetFakeCompanyBusinessContactData(),
                LegaleRepresentative = null
            };
            return cust;
        }

        public static CustomerInternal GetFakeFreelanceCustomerInternal()
        {
            var cust = new CustomerInternal()
            {
                //CustomerTypeID = 2,
                ContactData = GetFakeFreelanceContactData(),
                LegaleRepresentative = null
            };
            return cust;
        }

        public static ModifiedCustomer GetFakeModifiedCustomer()
        {
            return new ModifiedCustomer()
            {
                CustomerCode = "10852101",
                CompanyCode = "Aruba",
                ContactData = GetFakeModifiedCustomerContactData()
            };
        }

        public static ModifiedCustomer GetFakeModifiedCustomerArea()
        {
            return  new ModifiedCustomer
            {
                CustomerCode = "10859928",
                CompanyCode = "Aruba",
                ContactData = new ModifiedCustomerContactData
                {
                    Email = "h.hassan@fastcode.it",
                    SecondaryEmail = "",
                    Gender = null,
                    LegalTypeID = 5,
                    StreetAddress = "casa mia",
                    StreetNumber = null,
                    ZipCode = "20100",
                    CityCode = "F205",
                    City = "Milano",
                    PhoneNumber = new PhoneNumber
                    {
                        Prefix = "+39",
                        Number = "3274311377"
                    },
                    MobilePhoneNumber = new PhoneNumber
                    {
                        Prefix = "+39",
                        Number = "3274311377"
                    },
                    FaxNumber = new PhoneNumber
                    {
                        Prefix = "+39",
                        Number = ""
                    },
                    Province = null,
                    ProvinceCode = "MI",
                    CountryCode = "IT",
                    IdentificationDocumentValidToDate = null,
                    IdentificationDocumentValidFromDate = DateTime.Parse("1800-01-01T00:00:00"),
                    CertifiedEmail = "",
                    IdentificationDocumentCertificationAuthority = "",
                    DocumentTypeID = 0,
                    IdentificationDocumentNumber = "",
                    Skype = "",
                    Facebook = "",
                    Twitter = "",
                    FiscalCode = "28499862572",
                    VatNumber = "88716148544",
                    FirstName = null,
                    LastName = null,
                    BusinessName = "Tezzeri s.n.c."
                },
                LegaleRepresentative = null,
                GdprParameters = null,
                CommLanguage = null,
                RequestDevice = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:125.0) Gecko/20100101 Firefox/125.0",
                IsChkLegalEntity = false
            };
        }

        public static List<ResponseChangeDataNoAuthOnline> GetFakeDossierMockData()
        {
            List<ResponseChangeDataNoAuthOnline> DossierList = new List<ResponseChangeDataNoAuthOnline>();
            DossierList.Add(new ResponseChangeDataNoAuthOnline
            {
                DossierGuid = Guid.Parse("7d1528d6-4f59-4e97-b3d1-23a89c84fe5f"),
                DossierType = RequestChangeDataNoAuthOnlineDossierType.REM.ToString(),
                Email = "test@example.com",
                MobilePhone = "1234567890",
                NewEmail = "new@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0987654321",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "pec@example.com",
                PecHolderIdentified = true,
                SalesChannel = RequestChangeDataNoAuthOnlineSalesChannel.Pannello_Partner.ToString().Replace("_"," "),
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "Business",
                    FirstName = "Andrea",
                    FiscalCode = "ABC123",
                    LastName = "Caselli",
                    SubjectType = RequestChangeDataNoAuthOnlineSubjectTypes.DI.ToString(),
                    VatCode = "VAT123"
                },
            });
            DossierList.Add(new ResponseChangeDataNoAuthOnline
            {
                DossierGuid = Guid.Parse("a1b4e11f-9f92-4a68-a4fd-6b7e98a3c7a7"),
                DossierType = RequestChangeDataNoAuthOnlineDossierType.REM.ToString(),
                Email = "test@example.com",
                MobilePhone = "1234567890",
                NewEmail = "new@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0987654321",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "pec@example.com",
                PecHolderIdentified = true,
                SalesChannel = RequestChangeDataNoAuthOnlineSalesChannel.Pannello_Partner.ToString().Replace("_", " "),
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "Business",
                    FirstName = "Paolo",
                    FiscalCode = "XYZ789",
                    LastName = "Borelli",
                    SubjectType = RequestChangeDataNoAuthOnlineSubjectTypes.DI.ToString(),
                    VatCode = "VAT789"
                },
            });

            return DossierList;
        }
        public static RequestChangeDataNoAuthOnline GetFakeDossier()
        {
            return new ResponseChangeDataNoAuthOnline
            {
                DossierGuid = Guid.Parse("5da79a38-ad92-4361-a13d-50b19074992a"),
                DossierType = RequestChangeDataNoAuthOnlineDossierType.REM.ToString(),
                Email = "OldMail_new_CreatedDossier@example.com",
                MobilePhone = "1234567890",
                NewEmail = "new mail new dossierw@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0987654321",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "pec new dossier@example.com",
                PecHolderIdentified = true,
                SalesChannel = RequestChangeDataNoAuthOnlineSalesChannel.Pannello_Partner.ToString().Replace("_", " "),
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "new dossier business name",
                    FirstName = "Paolo",
                    FiscalCode = "XYZ789",
                    LastName = "Borelli",
                    SubjectType = RequestChangeDataNoAuthOnlineSubjectTypes.DI.ToString(),
                    VatCode = "VAT789"
                },
            };
        }

        public static RequestChangeDataNoAuthOnline GetFakeDossierToUpdate()
        {
            return new ResponseChangeDataNoAuthOnline
            {
                DossierGuid = Guid.Parse("5da79a38-ad92-4361-a13d-50b19074992a"),
                DossierType = RequestChangeDataNoAuthOnlineDossierType.REM.ToString(),
                Email = "OldMail_new_UpdaDossier@example.com",
                MobilePhone = "1234567890",
                NewEmail = "updated new mail new dossierw@example.com",
                NewEmailValidationUtcDate = DateTime.UtcNow.AddDays(1),
                NewMobilePhone = "0123456789",
                NewMobilePhoneValidationUtcDate = DateTime.UtcNow.AddDays(2),
                Pec = "pec new dossier@example.com",
                PecHolderIdentified = true,
                SalesChannel = RequestChangeDataNoAuthOnlineSalesChannel.Pannello_Partner.ToString().Replace("_", " "),
                Subject = new RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = "new dossier business name",
                    FirstName = "Paolo",
                    FiscalCode = "XYZ789",
                    LastName = "Borelli",
                    SubjectType = RequestChangeDataNoAuthOnlineSubjectTypes.DI.ToString(),
                    VatCode = "VAT789"
                },
            };
        }



        public static Customer GetFakeCustomer(int? brandID = null)
        {
            var cust = new Customer()
            {
                //CustomerTypeID = 3,
                ContactData = GetFakeCustomerContactData(),
                LegaleRepresentative = null
            };
            cust.ContactData.SubjectLegalTypeID = 3;
            cust.ContactData.FiscalCode = cust.ContactData.VatNumber1;
            return cust;
        }


        public static SimpleCustomer GetFakeSimpleCustomer(int? brandID = null)
        {
            var cust = new SimpleCustomer()
            {
                Email = "test@fastcode.it",
                MobilePhoneNumber = "+123123121234567892131230",
                Password = "Test12345!"
            };

            return cust;
        }

        public static ModifiedCustomer GetExistingCustomer()
        {
            var cust = new ModifiedCustomer()
            {
                CustomerCode = "SC-0000000024",
                //CustomerID = 2694330,
                ContactData = GetModifiedCustomerContactData(),
                LegaleRepresentative = null
            };

            return cust;
        }

        public static CustomerInternal GetExistingCustomerInternal()
        {
            var cust = new CustomerInternal()
            {
                CustomerCode = "SC-0000000024",
                //CustomerID = 2694330,
                ContactData = GetFakeCustomerContactData(),
                LegaleRepresentative = null
            };

            return cust;
        }

        public static ModifiedCustomerContactData GetModifiedCustomerContactData()
        {
            var customerContactData = new ModifiedCustomerContactData()
            {

                City = null,
                ProvinceCode = "AN",
                CityCode = "D007",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",


                Email = "pippo.pasticcio@stall.it",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = 'M',
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            return customerContactData;
        }

        public static CustomerContactData GetFakeCustomerContactData()
        {
            var customerContactData = new CustomerContactData()
            {
                FirstName = "Damoga",
                LastName = "Fumideggo",
                BusinessName = "Paolo Rossi",

                BirthCountryCode = "",
                BirthCity = "",
                BirthProvinceCode = "",
                BirthCityCode = "",
                BirthDate = new DateTime(1970, 1, 1),
                FiscalCode = "FMDDMG44T58E727U",

                SubjectLegalTypeID = 1,

                CountryCode = "IT",
                City = "Lugnacco",
                ProvinceCode = "TO",
                Province = "Torino",
                CityCode = "E727",
                StreetNumber = "12",
                StreetAddress = "VIA TONNARA 85",

                VatNumber1 = "19221189434",

                Email = "a.a@a.a",
                SecondaryEmail = null,

                FaxNumber = new PhoneNumber() { Number = "425422994", Prefix = "+48" },
                Gender = null,
                MobilePhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" },
                PhoneNumber = new PhoneNumber() { Number = "0575/1939531", Prefix = "+48" }, //FIX
                ZipCode = "45100",

                IdentificationDocumentValidFromDate = DateTime.Now.AddYears(-2),
                CertifiedEmail = "test@test.pl",
                IdentificationDocumentCertificationAuthority = "authority",
                DocumentTypeID = 1,
                IdentificationDocumentNumber = "IDnumber",

                Skype = "skype_login",
                Facebook = "http://facebook.com/fb.login",
                Twitter = "twitter_login"
            };

            return customerContactData;
        }

        public static LegalContractSignatureInternal GetFakeContractSignature()
        {
            return new LegalContractSignatureInternal()
            {
                ContractCode = "PRV-INFO",
                SignatureName = "test",
                IsSigned = true,
            };
        }

        public static string GetFakeRandomVATNumber()
        {
            return "1" +
                DateTime.Now.Day.ToString().PadLeft(2, '0') +
                DateTime.Now.Hour.ToString().PadLeft(2, '0') +
                DateTime.Now.Minute.ToString().PadLeft(2, '0') +
                DateTime.Now.Second.ToString().PadLeft(2, '0') +
                DateTime.Now.Millisecond.ToString().PadLeft(2, '0').Substring(0, 2);
        }

        //public static string GetFiscalCode(string firstName, string lastName, DateTime birthDate, string gender, string birthCityCode)
        //{
        //    string result = "";
        //    const string vocals = "AEIOU";
        //    const string monthPositions="ABCDEHLMPRST";

        //    //FistName
        //    var fistNameCoded = firstName.ToUpper().RemoveCharInString(vocals);
        //    if (fistNameCoded.Length >= 3)
        //    {
        //        fistNameCoded = fistNameCoded.Substring(0, 3);
        //    }            

        //    //LastName
        //    var lastNameCoded = lastName.ToUpper().RemoveCharInString(vocals);
        //    if (lastNameCoded.Length >= 3)
        //    {
        //        lastNameCoded = lastNameCoded.Substring(0, 3);
        //    }

        //    //Year
        //    var yearCoded = birthDate.Year.ToString().Substring(2, 2);

        //    //Month
        //    var monthCoded = monthPositions.Substring(birthDate.Month - 1, 1);

        //    //Day
        //    var dayCodedTmp = birthDate.Day;
        //    if (gender == "F")
        //    {
        //        dayCodedTmp += 40;
        //    }
        //    var dayCoded = dayCodedTmp.ToString().PadLeft(2, '0');

        //    //Assembly of the string
        //    result = lastNameCoded + fistNameCoded  + yearCoded + monthCoded + dayCoded + birthCityCode;            

        //    //CheckCode
        //    int count = 1;
        //    int totCheck = 0;
        //    var dictPair = GetDictForFiscalCodePair();
        //    var dictUnPair = GetDictForFiscalCodeUnPair();
        //    var dictRest = GetDictForRest();
        //    foreach (var currentChar in result.ToArray())
        //    {
        //        int tmpvalue = -1;

        //        if (count % 2 == 0)
        //        {                    
        //            dictPair.TryGetValue(currentChar.ToString(), out tmpvalue);                    
        //        }
        //        else
        //        {
        //            dictUnPair.TryGetValue(currentChar.ToString(), out tmpvalue);                    
        //        }

        //        if (tmpvalue >= 0)
        //        {
        //            totCheck += tmpvalue;
        //        }
        //        count++;
        //    }

        //    totCheck %= 26;
        //    var checkDigit = "";
        //    dictRest.TryGetValue(totCheck, out checkDigit);

        //    //Compose final string
        //    result += checkDigit;

        //    return result;
        //}

        //private static Dictionary<string, int> GetDictForFiscalCodePair()
        //{
        //    return new Dictionary<string, int>()
        //    {
        //        {"0", 0} , {"9", 9} , {"I", 8} ,  {"R", 17},
        //        {"1", 1} , {"A", 0} , {"J", 9} ,  {"S", 18},
        //        {"2", 2} , {"B", 1} , {"K", 10} , {"T", 19},
        //        {"3", 3} , {"C", 2} , {"L", 11} , {"U", 20},
        //        {"4", 4} , {"D", 3} , {"M", 12} , {"V", 21},
        //        {"5", 5} , {"E", 4} , {"N", 13} , {"W", 22},
        //        {"6", 6} , {"F", 5} , {"O", 14} , {"X", 23},
        //        {"7", 7} , {"G", 6} , {"P", 15} , {"Y", 24},
        //        {"8", 8} , {"H", 7} , {"Q", 16} , {"Z", 25}
        //    };           
        //}

        //private static Dictionary<string, int> GetDictForFiscalCodeUnPair()
        //{
        //    return new Dictionary<string, int>()
        //    {
        //        {"0", 1} ,  {"9", 21} , {"I", 19} , {"R", 8},
        //        {"1", 0} ,  {"A", 1} ,  {"J", 21} , {"S", 12},
        //        {"2", 5} ,  {"B", 0} ,  {"K", 2} ,  {"T", 14},
        //        {"3", 7} ,  {"C", 5} ,  {"L", 4} ,  {"U", 16},
        //        {"4", 9} ,  {"D", 7} ,  {"M", 18} , {"V", 10},
        //        {"5", 13} , {"E", 9} ,  {"N", 20} , {"W", 22},
        //        {"6", 15} , {"F", 13} , {"O", 11} , {"X", 25},
        //        {"7", 17} , {"G", 15} , {"P", 3} ,  {"Y", 24},
        //        {"8", 19} , {"H", 17} , {"Q", 6} ,  {"Z", 23}
        //    };           
        //}

        //private static Dictionary<int, string> GetDictForRest()
        //{
        //    return new Dictionary<int, string>()
        //    {
        //        {0, "A"} , {7, "H"} ,  {14, "O"} , {21, "V"},
        //        {1, "B"} , {8, "I"} ,  {15, "P"} , {22, "W"},
        //        {2, "C"} , {9, "J"} ,  {16, "Q"} , {23, "X"},
        //        {3, "D"} , {10, "K"} , {17, "R"} , {24, "Y"},
        //        {4, "E"} , {11, "L"} , {18, "S"} , {25, "Z"},
        //        {5, "F"} , {12, "M"} , {19, "T"} , 
        //        {6, "G"} , {13, "N"} , {20, "U"} 
        //    };
        //}


        /// <summary>
        /// Calcolo del codice fiscale
        /// </summary>
        /// <param name="cognome">Cognome</param>
        /// <param name="nome">Nome</param>
        /// <param name="sesso">Sesso (M o F)</param>
        /// <param name="dataNascita">Data di nascita</param>
        /// <param name="comuneNascita">Comune di nascita (codice)</param>
        /// <returns></returns>
        private static string CalcCodiceFiscale(string cognome, string nome, string sesso, DateTime dataNascita, string comuneNascita)
        {
            string strVocali = "";
            string strConsonanti = "";
            string strCodFis = "";

            string strMeseNasc = dataNascita.Month.ToString();
            string strGiornoNasc = dataNascita.Day.ToString();
            string strAnnoNasc = dataNascita.Year.ToString();

            if (strGiornoNasc.Length == 1)
                strGiornoNasc = "0" + strGiornoNasc;


            // RICAVO IL COGNOME (123)
            foreach (char c in cognome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length < 3)
            {
                if (strVocali.Length < 3)
                {
                    while (strVocali.Length < 3)
                    { strVocali += "X"; }
                }
                strConsonanti += strVocali.Substring(0, 3 - strConsonanti.Length);
            }

            if (strConsonanti.Length < 3)
                strConsonanti += ("XXX").Substring(0, 3 - strConsonanti.Length);


            strCodFis = strConsonanti.Substring(0, 3);

            //
            // RICAVO IL NOME (456)
            //
            strVocali = "";
            strConsonanti = "";
            foreach (char c in nome.ToUpper().ToCharArray())
            {
                if (("AEIOU").IndexOf(c) != -1)
                    strVocali += c.ToString();
                else if (("BCDFGHJKLMNPQRSTVWXYZ").IndexOf(c) != -1)
                    strConsonanti += c.ToString();
            }

            if (strConsonanti.Length >= 4)
                strConsonanti = strConsonanti.Substring(0, 1) + strConsonanti.Substring(2, 2);
            else if (strConsonanti.Length == 3)
            {
                //strConsonanti = strConsonanti;
            }
            else if (strConsonanti.Length < 3)
            {
                //                                 ""     +    IO
                //strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                //if (strConsonanti.Length < 3)
                //    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);

                strConsonanti = ((string)(strConsonanti + strVocali));
                if (strConsonanti.Length < 3)
                {
                    strConsonanti = ((string)(strConsonanti + "XXX")).Substring(0, 3);
                }
                else
                {
                    strConsonanti = ((string)(strConsonanti + strVocali)).Substring(0, 3);
                }
            }

            strCodFis += strConsonanti.Substring(0, 3);

            //
            //Anno di nascita (78)
            //

            strCodFis += strAnnoNasc.Substring(strAnnoNasc.Length - 2, 2);

            //
            //Mese di nascita(9)
            //

            strCodFis += ("ABCDEHLMPRST").Substring(Int32.Parse(strMeseNasc) - 1, 1);

            //
            //Giorno di nascita(0A)
            //
            if (sesso.ToUpper() == "F")
                strCodFis += (Int32.Parse(strGiornoNasc) + 40);
            else
                strCodFis += strGiornoNasc;

            //
            //Località di nascita (BCDE)
            //
            strCodFis += comuneNascita;

            //
            //Ultima lettera (F)
            //

            int tempNum = 0;
            int i = 0;
            int appo = 0;

            while (true)
            {
                char c = strCodFis[i];
                //I DISPARI
                appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
                if (i >= 15 || i > strCodFis.Length)
                    break;

                c = strCodFis[i];

                //I PARI
                appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                tempNum += ((appo - 1) & 0x7FFE) / 2;

                i++;
            }

            tempNum %= 26;
            strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);

            return strCodFis;
        }

        /// <summary>
        /// Converte il CodiceFiscale se Onocodico nel codice fiscale 'Originale' 
        /// </summary>
        /// <param name="codiceFiscale">Se il CF è [xxxyyy99z00a123z] sono la sottostringa "99,00,123"</param>
        /// <returns>restituisce il vero CodiceFiscale</returns>
        private static string ConvertAllCodiceFiscaleXOmocodia(string codiceFiscale)
        {

            if (!Regex.IsMatch(codiceFiscale, "^[A-Za-z]{6}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{2}[A-Za-z]{1}[0-9LMNPQRSTUV]{3}[A -Za-z]{1}$", RegexOptions.IgnoreCase))
                return codiceFiscale;     //NON è Omocodiaco
            else
            {
                //PUO ESSERE OMOCODIACO:

                //Per prima cosa controllo se l'ultima cifra e corretta rispetto alle altre
                string strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                int tempNum = 0;
                int i = 0;
                int appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                if (strCodFis != codiceFiscale)
                    return codiceFiscale;

                //Le cifre sono sostituite da caratteri (a partire da quello più a destra) secondo la Tabella B
                //Ci sono arrivati codici fiscale da parte dei clienti per cui non era l'ultima lettera quella piu a destra quella cambiata 
                Dictionary<string, string> tabellaB = new Dictionary<string, string>();
                #region inizializza Tabella B
                tabellaB.Add("L", "0");
                tabellaB.Add("M", "1");
                tabellaB.Add("N", "2");
                tabellaB.Add("P", "3");
                tabellaB.Add("Q", "4");
                tabellaB.Add("R", "5");
                tabellaB.Add("S", "6");
                tabellaB.Add("T", "7");
                tabellaB.Add("U", "8");
                tabellaB.Add("V", "9");
                #endregion

                //Devo prendere i caratteri in posizione 6, 7, 9, 10, 12, 13 e 14
                List<int> Posomocodici = new List<int>();
                #region inizializza Tabella Pos omocodici
                Posomocodici.Add(6);
                Posomocodici.Add(7);
                Posomocodici.Add(9);
                Posomocodici.Add(10);
                Posomocodici.Add(12);
                Posomocodici.Add(13);
                Posomocodici.Add(14);
                #endregion

                foreach (int Pos in Posomocodici)
                {
                    string carattere = codiceFiscale.Substring(Pos, 1);
                    if (tabellaB.ContainsKey(carattere))
                        codiceFiscale = codiceFiscale.Substring(0, Pos) + tabellaB[carattere] + codiceFiscale.Substring(Pos + 1);
                }
                strCodFis = codiceFiscale.Substring(0, 15);

                #region Mi calcolo l'ultima cifra in base al codice fiscale ricreato
                tempNum = 0;
                i = 0;
                appo = 0;

                while (true)
                {
                    char c = strCodFis[i];
                    //I DISPARI
                    appo = ("B1A0KKPPLLC2QQD3RRE4VVOOSSF5TTG6UUH7MMI8NNJ9WWZZYYXX").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                    if (i >= 15 || i > strCodFis.Length)
                        break;

                    c = strCodFis[i];

                    //I PARI
                    appo = ("A0B1C2D3E4F5G6H7I8J9KKLLMMNNOOPPQQRRSSTTUUVVWWXXYYZZ").IndexOf(c) + 1;
                    tempNum += ((appo - 1) & 0x7FFE) / 2;

                    i++;
                }

                tempNum %= 26;
                strCodFis += ("ABCDEFGHIJKLMNOPQRSTUVWXYZ").Substring(tempNum, 1);
                #endregion

                return strCodFis;
            }
        }
        public static CustomerOrderInternal GetFakeWebSolOrder()
        {

            var custOrder = new CustomerOrderInternal();

            var order = new OrderInternal();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolutions";
            //order.BillingStatusID = Aruba.Business.DTO.Enums.OrderBillingStatus.Billed;
            order.CurrencyCode = "EUR";
            order.CustomerCode = "SC-0000000001";
            //order.CustomerID = 2694330;
            order.CustomerIdentityIDs = null;
            //order.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Inserted;
            //order.PriceListCode = "1";
            order.TotalPriceBeforeVat = 100;
            order.TotalPriceWithVat = 122;

            order.OrderElements = new List<OrderElementInternal>();

            order.OrderElements.Add(new OrderElementInternal()
            {
                ContractElementID = 1,
                ContractID = 1,
                ParentElementNumber = 0,
                Periods = 1,
                //PriceListElementID = 6,
                ProductCode = "10-DR",
                Quantity = 2,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElementInternal()
            {
                ContractElementID = 2,
                ContractID = 1,
                ParentElementNumber = 1,
                Periods = 1,
                //PriceListElementID = 6,
                ProductCode = "10-DR",
                Quantity = 2,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            custOrder.Order = order;
            var custContactData = GetFakeCustomerContactData();
            custContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;

            custOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>() {
                new OrderCustomerIdentity() {
                    Contacts= custContactData,
                    ExistingCustomerIdentityID=null
                }
            };

            return custOrder;
        }

        public static CustomerOrderInternal GetFakeWebSolOrderPassValidation()
        {

            var custOrder = new CustomerOrderInternal();

            var order = new OrderInternal();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolutions";
            //order.BillingStatusID = Aruba.Business.DTO.Enums.OrderBillingStatus.Billed;
            order.CurrencyCode = "EUR";
            order.CustomerCode = "SC-0000000001";
            //order.CustomerID = 2694330;
            order.CustomerIdentityIDs = null;
            //order.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Inserted;
            //order.PriceListCode = "Default";
            order.TotalPriceBeforeVat = 100;
            order.TotalPriceWithVat = 122;

            var signatures = new List<LegalContractSignature>();
            signatures.Add(new LegalContractSignature()
            {
                ContractCode = "PEC-CON",
                IsSigned = true
            });

            order.ContractSignatures = signatures;

            order.OrderElements = new List<OrderElementInternal>();

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ContractElementID = null,
                ContractID = null,
                ParentElementNumber = null,
                Periods = 12,
                //PriceListElementID = 96,
                ProductCode = "WS-HOST-BASIC-WIN",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,                
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="DomainName",
                            ParameterValue="TestDomainName.it",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 2,
                ContractElementID = null,
                ContractID = null,
                ParentElementNumber = 1,
                Periods = 12,
                //PriceListElementID = 96,
                ProductCode = "CERTIFICATO-SSL",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 3,
                ContractElementID = null,
                ContractID = null,
                ParentElementNumber = null,
                Periods = 12,
                //PriceListElementID = 96,
                ProductCode = "DOM-DNS",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="AuthoritativeDNS",
                            ParameterValue="192.168.1.3;dns1.aruba.it",
                            ProvisioningTypeID=1
                        }
                    }
            });
            /*
            order.OrderElements.Add(new OrderElement()
            {
                ElementNumber = 4,
                ContractElementID = 2,
                ContractID = 1,
                ParentElementNumber = null,
                Periods = 12,
                PriceListElementID = 96,
                ProductCode = "PECCERTDOM",
                Quantity = 1,
                TotalPriceBeforeVat = 100,
                TotalPriceWithVat = 122,
                VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="DomainName",
                            ParameterValue="helloworld.com",
                            ProvisioningTypeID=1
                        }
                    }
            });            
            */
            custOrder.Order = order;
            var custContactData = GetFakeCustomerContactData();
            custContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;

            var custOwnerData = GetFakeCustomerContactData();
            custOwnerData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.OwnerData;

            custOwnerData.DataExtension = new CustomerContactDataExtension()
            {
                EmailTransferProc = "EmailTransferProc@aruba.it",
                PreferenceLanguage = "IT",
                OwnerTypeID = Aruba.Business.DTO.Enums.OwnerType.Company_Business
            };

            custOrder.OwnerData = custOwnerData;

            var custOwnerDataLR = GetFakeCustomerContactData();
            custOwnerDataLR.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.OwnerDataLegalRepresentative;

            custOrder.OwnerDataLegalRepresentative = custOwnerDataLR;

            custOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>() {
                new OrderCustomerIdentity() {
                    Contacts= custContactData,
                    ExistingCustomerIdentityID=null
                }
            };

            return custOrder;
        }

        public static CustomerOrderInternal GetFakeWebSolOrderFailQuantityValidation()
        {

            var custOrder = new CustomerOrderInternal();

            var order = new OrderInternal();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolution";
            //order.BillingStatusID = Aruba.Business.DTO.Enums.OrderBillingStatus.Billed;
            order.CurrencyCode = "EUR";
            order.CustomerCode = "SC-0000000001";
            //order.CustomerID = 2694330;
            order.CustomerIdentityIDs = null;
            //order.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Inserted;
            //order.PriceListCode = "1";
            order.TotalPriceBeforeVat = 100;
            order.TotalPriceWithVat = 122;

            order.OrderElements = new List<OrderElementInternal>();

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ContractElementID = 1,
                ContractID = 1,
                ParentElementNumber = null,
                Periods = 21,
                //PriceListElementID = 6,
                ProductCode = "WS-HOST-BASIC-WIN",
                Quantity = 2,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 2,
                ContractElementID = 2,
                ContractID = 1,
                ParentElementNumber = 1,
                Periods = 56,
                //PriceListElementID = 6,
                ProductCode = "CERTIFICATO-SSL",
                Quantity = 3,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            custOrder.Order = order;
            var custContactData = GetFakeCustomerContactData();
            custContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;

            custOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>() {
                new OrderCustomerIdentity() {
                    Contacts= custContactData,
                    ExistingCustomerIdentityID=null
                }
            };

            return custOrder;

        }

        public static CustomerOrderInternal GetFakeWebSolOrderFailAddOnDependencyValidation()
        {

            var custOrder = new CustomerOrderInternal();

            var order = new OrderInternal();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolution";
            //order.BillingStatusID = Aruba.Business.DTO.Enums.OrderBillingStatus.Billed;
            order.CurrencyCode = "EUR";
            order.CustomerCode = "SC-0000000001";
            //order.CustomerID = 2694330;
            order.CustomerIdentityIDs = null;
            //order.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Inserted;
            //order.PriceListCode = "1";
            order.TotalPriceBeforeVat = 100;
            order.TotalPriceWithVat = 122;

            order.OrderElements = new List<OrderElementInternal>();

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ContractElementID = 1,
                ContractID = 1,
                ParentElementNumber = null,
                Periods = 1,
                //PriceListElementID = 6,
                ProductCode = "WS-HOST-BASIC-WIN",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 2,
                ContractElementID = 2,
                ContractID = 1,
                ParentElementNumber = 1,
                Periods = 1,
                //PriceListElementID = 6,
                ProductCode = "DOM-REDIRECT",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            custOrder.Order = order;
            var custContactData = GetFakeCustomerContactData();
            custContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;

            custOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>() {
                new OrderCustomerIdentity() {
                    Contacts= custContactData,
                    ExistingCustomerIdentityID=null
                }
            };

            return custOrder;
        }

        public static CustomerOrderInternal GetFakeWebSolOrderFailNotRootValidation()
        {

            var custOrder = new CustomerOrderInternal();

            var order = new OrderInternal();
            order.CompanyCode = "9NET";
            order.BrandCode = "WebSolution";
            //order.BillingStatusID = Aruba.Business.DTO.Enums.OrderBillingStatus.Billed;
            order.CurrencyCode = "EUR";
            order.CustomerCode = "SC-0000000001";
            //order.CustomerID = 2694330;
            order.CustomerIdentityIDs = null;
            //order.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Inserted;
            //order.PriceListCode = "1";
            order.TotalPriceBeforeVat = 100;
            order.TotalPriceWithVat = 122;

            order.OrderElements = new List<OrderElementInternal>();

            order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ContractElementID = 1,
                ContractID = 1,
                ParentElementNumber = null,
                Periods = 12,
                //PriceListElementID = 96,
                ProductCode = "DB1",
                Quantity = 1,
                //TotalPriceBeforeVat = 100,
                //TotalPriceWithVat = 122,
                //VatRateID = 1,
                ProvisioningParameters =
                    new List<OrderElementProvisioningParameter>(){
                        new OrderElementProvisioningParameter(){
                            ParameterName="First Par",
                            ParameterValue="First Value",
                            ProvisioningTypeID=1
                        }
                    }
            });

            //order.OrderElements.Add(new OrderElement()
            //{
            //    ElementNumber = 2,
            //    ContractElementID = 2,
            //    ContractID = 1,
            //    ParentElementNumber = 1,
            //    Periods = 1,
            //    PriceListElementID = 6,
            //    ProductCode = "DOM-REDIRECT",
            //    Quantity = 1,
            //    TotalPriceBeforeVat = 100,
            //    TotalPriceWithVat = 122,
            //    VatRateID = 1,
            //    ProvisioningParameters =
            //        new List<OrderElementProvisioningParameter>(){
            //            new OrderElementProvisioningParameter(){
            //                ParameterName="First Par",
            //                ParameterValue="First Value",
            //                ProvisioningTypeID=1
            //            }
            //        }
            //});

            custOrder.Order = order;
            var custContactData = GetFakeCustomerContactData();
            custContactData.IdentityType = Aruba.Business.DTO.Enums.CustomerIdentityType.ShippingData;

            custOrder.OrderCustomerIdentities = new List<OrderCustomerIdentity>() {
                new OrderCustomerIdentity() {
                    Contacts= custContactData,
                    ExistingCustomerIdentityID=null
                }
            };

            return custOrder;
        }

        public static ModifiedOrderStatus GetFakeModifiedWebSolOrder()
        {
            var modifiedOrder = new ModifiedOrderStatus();
            modifiedOrder.OrderCode = "01/2014/00001";
            modifiedOrder.OrderStatusID = Aruba.Business.DTO.Enums.OrderStatus.Cancelled;
            return modifiedOrder;
        }

        public static PriceList GetExistingPriceList()
        {
            var commSysDbContext = new ArubaCommSys_DbContext();
            var priceList = commSysDbContext.COMM_PriceLists.FirstOrDefault();
            var priceListInternal = new PriceList();
            /*
            var priceListInternal = new PriceList
            {
                BrandCode = priceList.BrandID,
                CompanyCode = priceList.CompanyID,
                CurrencyID = priceList.CurrencyID,
                Name = priceList.Name,
                PriceListCode = priceList.PriceListCode,
                //PriceListID = priceList.PriceListID
            };
            */
            return priceListInternal;
        }

        public static CancelUnpaidOrder GetFakeCancelUnpaidOrder()
        {
            var cancelUnpaidOrder = new CancelUnpaidOrder();
            cancelUnpaidOrder.BrandID = 1;
            cancelUnpaidOrder.UnpaidDays = int.Parse(ConfigurationManager.AppSettings["UnpaidDays_SentFromClient"]);
            return cancelUnpaidOrder;

        }

        public static CustomerOrder GetFakeDedicatedServerOrder()
        {
            var orderElements = new List<OrderElement>();

            orderElements.Add(new OrderElement
            {
                ElementNumber = 1,
                ParentElementNumber = null,
                Periods = 12,
                ProductCode = "STD2_3",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 2,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "TS1",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });
            orderElements.Add(new OrderElement
            {
                ElementNumber = 3,
                ParentElementNumber = 1,
                Periods = 12,
                ProductCode = "BC11",
                ProvisioningParameters = new List<OrderElementProvisioningParameter>(),
                Quantity = 1
            });

            var order = new Order
            {
                CustomerCode = "SC-0000000040",
                OrderElements = orderElements,
                ContractSignatures = new List<LegalContractSignature>()
            };

            return new CustomerOrder
            {
                Order = order
            };
        }

        public static CustomerOrderInternal GetFakeDedicatedServerOrderInternal()
        {
            return new CustomerOrderInternal(GetFakeDedicatedServerOrder());
        }

        public static ImportOffersInput GetFakeOffers()
        {
            return new ImportOffersInput();
        }

        public static PostNotificationEvent GetFakeNotificationEvent()
        {
            var deliveryData = new List<PostDeliveryData>();
            deliveryData.Add(new PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                Recipient = "toMailAddress1@test.test",
            });
            deliveryData.Add(new PostDeliveryData
            {
                ID = Guid.NewGuid(),
                ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Mail,
                Recipient = "toMailAddress2@test.test",
            });

            var notificationEvent = new PostNotificationEvent();
            notificationEvent.DeliveryData = deliveryData;
            notificationEvent.CompanyCode = "ARUBA";
            notificationEvent.BrandCode = "Aruba";
            notificationEvent.NotificationTypeID = 18;

            notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
            {
                new PostNotificationEventParameter() {Name = "FIRSTNAME", Value = "" },
                new PostNotificationEventParameter() {Name = "LASTNAME", Value = ""},
                new PostNotificationEventParameter() {Name = "FISCALCODE", Value =  ""},
                new PostNotificationEventParameter() {Name = "VATNUMBER", Value =  ""},
                new PostNotificationEventParameter() {Name = "ADDRESS", Value =  ""},
                new PostNotificationEventParameter() {Name = "CITY", Value =  ""},
                new PostNotificationEventParameter() {Name = "PROVINCE", Value =  ""},
                new PostNotificationEventParameter() {Name = "ZIPCODE", Value =  ""},
                new PostNotificationEventParameter() {Name = "PHONE", Value =  ""},
                new PostNotificationEventParameter() {Name = "FAX", Value =  ""},
                new PostNotificationEventParameter() {Name = "EMAIL", Value =  ""},
                new PostNotificationEventParameter() {Name = "ORDERDETAILS", Value = ""},
                new PostNotificationEventParameter() {Name = "PARTIALTOT", Value = ""},
                new PostNotificationEventParameter() {Name = "MONTHS", Value = ""},
                new PostNotificationEventParameter() {Name = "TOTMONTHS", Value = ""},
                new PostNotificationEventParameter() {Name = "ACTIVATION", Value = ""},
                new PostNotificationEventParameter() {Name = "ORDERID", Value = ""},
                new PostNotificationEventParameter() {Name = "DATE", Value = ""},
                new PostNotificationEventParameter() {Name = "TOTAL", Value = ""},
                new PostNotificationEventParameter() {Name = "TOTALWITHVAT", Value = ""},
                new PostNotificationEventParameter() {Name = "SERVERTYPE", Value = ""},
                new PostNotificationEventParameter() {Name = "ACTIVATIONUPGACC", Value = ""},
                new PostNotificationEventParameter() {Name = "MAILSUBJECT", Value = ""}
            };

            notificationEvent.Username = "3641450@aruba.it"; // login
            notificationEvent.LanguageID = 1;
            notificationEvent.OrderID = 123456;
            notificationEvent.UserID = 2828948; // IDAnagrafica
            notificationEvent.ServiceID = 123456; // serverID

            return notificationEvent;
        }

        public static PaymentReminderSetUp GetFakePaymentReminderSPIDSetUp()
        {
            return new PaymentReminderSetUp()
            {
                ProductCategoryCode = "SPID",
                ReminderType = OrderType.FirstOrder,
                SendIntervals = new List<int>() { 7, 21 },
                PaymentReminders = null
            };
        }

        public static PaymentReminderSetUp GetFakePaymentReminderSubConservationSetUp()
        {
            return new PaymentReminderSetUp()
            {
                ProductCategoryCode = "SUB-CONSERVATION",
                ReminderType = OrderType.FirstOrder,
                SendIntervals = new List<int>() { 7, 21 },
                PaymentReminders = null
            };
        }

        public static UsernameRequest GetFakeUsernameRequest()
        {
            return new UsernameRequest()
            {
                //Username = "docfly_13346683"
                Username = "docfly_13343879"
            };
        }
    }
}