USE [ArubaDelivery]
GO

-- clear vat number for persona fisica(1)
UPDATE FiberServices
SET VatNumber = NULL
WHERE SubjectType = 1

-- clear business name for persona fisica(1) and libero professionista(2)
UPDATE FiberServices
SET BusinessName = NULL
WHERE SubjectType IN (1, 2)

-- clear first name and last name for types other than persona fisica(1), libero professionista(2) and ditta individuale(4)
UPDATE FiberServices
SET FirstName = NULL, LastName = NULL
WHERE SubjectType NOT IN (1, 2, 4)
