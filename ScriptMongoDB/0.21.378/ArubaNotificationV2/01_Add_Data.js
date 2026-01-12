
db.DeliveryData.update({ "LanguageIsoCode": { "$exists": false } }, { $set: { "LanguageIsoCode": "IT" } }, { multi: true, writeConcern: { w: "majority", j: true } });
db.NotificationEvents.update({ "LanguageIsoCode": { "$exists": false } }, { $set: { "LanguageIsoCode": "IT" } }, { multi: true, writeConcern: { w: "majority", j: true } });
