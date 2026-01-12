namespace Aruba.Business.ReadModel.Enums
{
    public enum CancelPaymentOrderSDDErrorType
    {
        Succes = 0,
        Creditor_Not_Found = 100102,
        Fabrick_Cancel_Failed_Invalid_Status = 100300,
        Fabrick_Cancel_Failed = 100400,
        VerifySDDPaidQueue_Cancel_Failed = 100106,
        PagamentiSDD_Alignment_Failed = 100107,
        PendingPayment_By_BankTransactionId_Not_Found = 100108,
        TransactionItems_By_Transaction_Not_Found = 100110,
        Transaction_By_Order_Not_Found = 100109,
    }
}