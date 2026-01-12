using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.ServiceWrapper;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate.Operations
{
    public class SSLRobot
    {
        private Aruba.SSLRobot.DAL.DAL dal;

        public SSLRobot()
        {
            dal = new Aruba.SSLRobot.DAL.DAL();
        }

        public async Task<CSR> GenerateCSR_Async(string domainName)
        {
            try
            {
                var domain = await dal.GetDomainAsync(domainName, 0); // 
                if (domain == null)
                {
                    var regexExpr = new System.Text.RegularExpressions.Regex(@"^[\.\w\d_-]+$");
                    if (!regexExpr.IsMatch(domainName))
                        throw new ApplicationException($"SSLRobot ---> GenerateCSR_Async() Parameter domainName:{domainName} not valid");
                }
                var csr = new Aruba.SSLRobot.DAL.Entities.CSR()
                {
                    domain_domain_name = domainName,
                    password = password_generator(domainName.GetHashCode()),
                    // Fixed CN taken from domain_domain_name insted of limited cn field
                    cn = string.IsNullOrEmpty(domain?.CSR?.cn?.Replace(" ", "") ?? null) ? "*." + domainName : domain.CSR.cn, 
                    c = "IT",
                    st = "AR",
                    l = "Arezzo",
                    o = "Aruba S.p.a.",
                    ou = "Hosting Department",
                    request_date = DateTime.Now,
                };

                var opensslCsr = await new OpenSsl().GetCSRAsync(csr.st, csr.l, csr.o, csr.ou, csr.cn, csr.password);

                csr.private_encrypted_key = opensslCsr.private_encrypted_key;
                csr.csr = opensslCsr.csr;

                await dal.Insert_CSR(csr);

                return new CSR()
                {
                    id = csr.id,
                    password = csr.password,
                    private_encrypted_key = csr.private_encrypted_key,
                    csr = csr.csr,
                    cn = csr.cn,
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CSR_CREATE_DOMAIN_FAILED
                    .AddPar($"SSLRobot ---> GenerateCSR_Async() Error:{ex.Message} Domain:{domainName}"), ex);
            }
        }

        public async Task StorePEM_Async(string domainName, int csrID, string pem)
        {
            if (string.IsNullOrWhiteSpace(pem))
                throw new ArgumentNullException("pem", "SSLRobot ---> StorePEM_Async() Parameter pem is null or empty");

            var requestContent = JsonConvert.SerializeObject(new { pem = pem.Replace("\r", string.Empty) });

            try
            {
                var domain = await dal.GetDomainAsync(domainName, csrID);
                if (domain == null)
                    throw new ApplicationException("SSLRobot ---> StorePEM_Async() Domain not found");
                if (domain.CSR == null)
                    throw new ApplicationException("SSLRobot ---> StorePEM_Async() CSR not found");
                var crt = domain.CSR.crt;
                if (crt != null)
                    throw new ApplicationException("SSLRobot ---> StorePEM_Async() CRT already exists");

                crt = new Aruba.SSLRobot.DAL.Entities.CRT()
                {
                    csr_id = domain.CSR.id,
                    pem = pem,
                    pfx_export_password = password_generator(domainName.GetHashCode())
                };

                var opensslPfx = await new OpenSsl().ConvertPEM2PKCS12Async(pem, domain.CSR.private_encrypted_key, domain.CSR.password, crt.pfx_export_password);
                crt.pfx = opensslPfx;

                await dal.Insert_CRT(crt);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CSR_STORE_CERTIFICATE_FAILED
                    .AddPar($"SSLRobot ---> StorePEM_Async()  Domain:{domainName} Error:{(ex?.Message ?? "")} CsrID:{csrID} RequestContent:{requestContent}"), ex);
            }
        }

        public async Task<CSR> GetCSR_Async(string domainName, int csrID)
        {
            try
            {
                var domain = await dal.GetDomainAsync(domainName, csrID);
                if (domain == null)
                    throw new ArgumentNullException("domain", $"SSLRobot ---> GetCSR_Async() Domain not found domainName:{domainName} csrID:{csrID}");

                if (domain.CSR != null)
                {
                    return new CSR()
                    {
                        id = domain.CSR.id,
                        password = domain.CSR.password,
                        private_encrypted_key = domain.CSR.private_encrypted_key,
                        csr = domain.CSR.csr,
                        cn = domain.CSR.cn,
                    };
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CSR_GET_FAILED
                    .AddPar($"SSLRobot ---> GetCSR_Async() Domain:{domainName} CsrID:{csrID}", ex));
            }
        }

        public async Task<CRT> GetPEMStored_Async(string domainName, int csrID)
        {
            try
            {
                var domain = await dal.GetDomainAsync(domainName, csrID);

                if (domain == null)
                    throw (new ArgumentNullException("domain", "SSLRobot ---> GetPEMStored_Async() Domain not found"));
                if (domain.CSR == null)
                    throw new ArgumentNullException("domain.CSR", "SSLRobot ---> GetPEMStored_Async() CSR not found");
                if (domain.CSR.crt == null)
                    throw new ArgumentNullException("domain.CSR.crt", "SSLRobot ---> GetPEMStored_Async() CRT not found");

                return new CRT()
                {
                    pem = domain.CSR.crt.pem,
                    pfx_export_password = domain.CSR.crt.pfx_export_password,
                    pfx = domain.CSR.crt.pfx
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSslCertificate.ERR_CSR_GET_STORED_CERTIFICATE_FAILED
                    .AddPar($"SSLRobot ---> GetPEMStored_Async() Domain:{domainName} CsrID:{csrID}"), ex);
            }
        }

        private string password_generator(int seed)
        {
            int length = 12;
            string valid = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random(seed + Environment.TickCount);
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }

        public class CSR
        {
            public int id { get; set; }
            public string password { get; set; }
            public string private_encrypted_key { get; set; }
            public string csr { get; set; }
            public string cn { get; set; }
        }

        public class CRT
        {
            public string pem { get; set; }
            public string pfx_export_password { get; set; }
            public string pfx { get; set; }
        }
    }
}