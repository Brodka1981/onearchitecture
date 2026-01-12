/****** Script for SelectTopNRows command from SSMS  ******/
  UPDATE [ArubaMessageBroker].[dbo].[Scheduler] SET MessageBrokerRequest = '
  {
            "IsAsync": false,
            "MessageId": null,
            "ParentMessageId": null,
            "WorkflowClassAssembly": null,
            "WorkflowClassName": null,
            "QueueConfigName": null,
			"WorkflowParameters": [
                {
                    "Name": "ProcessFiberDocumentUploadRemindersParameter",
                    "Value": {
                        "$type": "Aruba.Business.DTO.ProcessFiberDocumentUploadRemindersParameter, Aruba.Business.DTO",
                        "Reminders": [
                            {
                                "ReminderCode": "DocumentUpload_Pay+3",
                                "MinDaysAfterPayment": 3,
                                "MaxDaysAfterPayment": 5
                            },
                            {
                                "ReminderCode": "DocumentUpload_Pay+5",
                                "MinDaysAfterPayment": 5,
                                "MaxDaysAfterPayment": 10
                            },
                            {
                                "ReminderCode": "DocumentUpload_Pay+10",
                                "MinDaysAfterPayment": 10,
                                "MaxDaysAfterPayment": 65
                            },
							{
                                "ReminderCode": "DocumentUpload_Pay+65",
                                "MinDaysAfterPayment": 65,
                                "MaxDaysAfterPayment": null
                            }
                        ]
                    }
                }
            ],
            "ReferenceId": null,
            "ReferenceValue": null,
            "ClientIP": "127.0.0.1",
            "AppName": "Scheduler",
            "SessionID": null,
            "RequestID": null,
            "Controller": null,
            "Action": null,
            "Version": null,
            "UserContext": {
                "UserID": 2,
                "UserName": "admin-cart@aruba.it",
                "UserStatus": 1,
                "SubjectID": 1,
                "SubjectCode": "ARUBA",
                "SubjectTypeID": 2,
                "SubjectType": 2,
                "SubjectStatusID": 1,
                "CompanyID": 1,
                "CompanyCode": "ARUBA",
                "CompanyTypeID": 2,
                "CompanyType": 2,
                "CompanyStatusID": 1,
                "CompanyCompatibilityLevelId": 2,
                "CompanyCompatibilityLevel": 2,
                "CompanyCerberoCompanyId": 1,
                "ParentCompanyBrandID": 0,
                "ParentCompanyBrandCode": "PLATFORM",
                "IDAnagraficaTechnorail": null, 
                "IDLoginTechnorail": null,  
                "UseCache": false
            },
            "Login": "admin-cart@aruba.it",
            "CompanyID": 1
        }
  '
  WHERE [WorkflowClassAssembly] = 'Aruba.Workflow.Connectivity'
  AND [WorkflowClassName] = 'Aruba.Workflow.Connectivity.WFProcessFiberDocumentUploadReminders'
